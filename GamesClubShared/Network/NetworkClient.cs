using System.Net.Sockets;
using System.Text;
using GamesClubShared.Enums;
using GamesClubShared.Logging;

namespace GamesClubShared.Network
{
    /// <summary>جانب المحطة: يعيد الاتصال تلقائيًا ولا يضيّع نهاية أي جلسة.</summary>
    public class NetworkClient : IDisposable
    {
        private readonly string _serverIp, _stationId, _gameType, _token, _outboxPath;
        private readonly int _port;
        private readonly SemaphoreSlim _sendLock = new(1, 1);
        private readonly object _outboxLock = new();
        private readonly CancellationTokenSource _cts = new();
        private readonly System.Threading.Timer _heartbeat;

        private TcpClient? _client;
        private StreamWriter? _writer;
        private bool _isRunning;
        private int _seconds;
        private string _player = string.Empty;

        public event Action<NetworkMessage>? OnCommandReceived;
        public event Action<bool>? ConnectionChanged;
        public bool IsConnected => _client?.Connected ?? false;

        public NetworkClient(string serverIp, string stationId, string gameType, string token, int port = 5555)
        {
            _serverIp = serverIp;
            _stationId = stationId;
            _gameType = gameType;
            _token = token;
            _port = port;

            string folder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "GamesClub");
            Directory.CreateDirectory(folder);
            _outboxPath = Path.Combine(folder, $"outbox-{stationId}.jsonl");

            _heartbeat = new System.Threading.Timer(
                _ => _ = SendHeartbeatAsync(), null, TimeSpan.FromSeconds(5), TimeSpan.FromSeconds(5));
        }

        public async Task<bool> ConnectAsync()
        {
            bool connected = await TryConnectAsync();
            _ = Task.Run(KeepConnectedAsync);
            return connected;
        }

        private async Task<bool> TryConnectAsync()
        {
            try
            {
                _client?.Dispose();
                _client = new TcpClient();
                await _client.ConnectAsync(_serverIp, _port, _cts.Token);
                _writer = new StreamWriter(_client.GetStream()) { AutoFlush = true };

                await SendAsync(NewMessage(NetCmd.Connect));
                await FlushOutboxAsync();
                ConnectionChanged?.Invoke(true);
                return true;
            }
            catch (Exception ex) when (ex is SocketException or IOException or OperationCanceledException)
            {
                _client?.Close();
                return false;
            }
        }

        private async Task KeepConnectedAsync()
        {
            while (!_cts.IsCancellationRequested)
            {
                if (IsConnected)
                {
                    await ListenAsync();
                    ConnectionChanged?.Invoke(false);
                }

                try { await Task.Delay(3000, _cts.Token); }
                catch (OperationCanceledException) { break; }

                await TryConnectAsync();
            }
        }

        private async Task ListenAsync()
        {
            try
            {
                using var reader = new StreamReader(_client!.GetStream(), Encoding.UTF8);

                while (!_cts.IsCancellationRequested)
                {
                    string? line = await reader.ReadLineAsync(_cts.Token);
                    if (line == null) break;                  // المدير قفل الاتصال

                    var msg = NetworkMessage.FromJson(line);
                    if (msg == null) continue;

                    if (msg.Command == NetCmd.SessionSaved)
                        RemoveFromOutbox(msg.MessageId);      // وصلت واتحفظت
                    else
                        OnCommandReceived?.Invoke(msg);       // كان ده السطر الناقص
                }
            }
            catch (Exception ex) when (ex is IOException or ObjectDisposedException or OperationCanceledException)
            {
                Logger.Log($"Connection lost: {ex.Message}");
            }
            finally
            {
                _client?.Close();
            }
        }

        public async Task<bool> SendAsync(NetworkMessage msg)
        {
            msg.Token = _token;
            await _sendLock.WaitAsync();
            try
            {
                if (_writer == null || !IsConnected) return false;
                await _writer.WriteLineAsync(msg.ToJson());
                return true;
            }
            catch (Exception ex) when (ex is IOException or ObjectDisposedException)
            {
                Logger.Log($"Send failed: {ex.Message}");
                return false;
            }
            finally { _sendLock.Release(); }
        }

        private NetworkMessage NewMessage(string command) => new()
        {
            Command = command,
            StationId = _stationId,
            GameType = _gameType,
            IsRunning = _isRunning,
            Seconds = _seconds,
            PlayerName = _player
        };

        public void UpdateCurrentStatus(bool isRunning, int seconds, string player)
        {
            _isRunning = isRunning;
            _seconds = seconds;
            _player = player;
        }

        public Task SendStatusAsync(bool isRunning, int seconds, string playerName = "")
        {
            UpdateCurrentStatus(isRunning, seconds, playerName);
            return SendAsync(NewMessage(NetCmd.Status));
        }

        private async Task SendHeartbeatAsync()
        {
            if (!IsConnected) return;
            await SendAsync(NewMessage(NetCmd.Heartbeat));
            await FlushOutboxAsync();
        }

        // ── نهاية الجلسة: تتكتب في ملف أولًا، وتتمسح لما المدير يؤكد ──
        public Task SendSessionEndAsync(int seconds, string playerName = "")
        {
            var msg = NewMessage(NetCmd.SessionEnd);
            msg.MessageId = Guid.NewGuid().ToString("N");
            msg.Seconds = seconds;
            msg.PlayerName = playerName;
            _isRunning = false;
            _seconds = 0;

            lock (_outboxLock) File.AppendAllLines(_outboxPath, new[] { msg.ToJson() });
            return FlushOutboxAsync();
        }

        private async Task FlushOutboxAsync()
        {
            string[] lines;
            lock (_outboxLock)
                lines = File.Exists(_outboxPath) ? File.ReadAllLines(_outboxPath) : Array.Empty<string>();

            foreach (var line in lines)
            {
                var msg = NetworkMessage.FromJson(line);
                if (msg != null) await SendAsync(msg);
            }
        }

        private void RemoveFromOutbox(string? messageId)
        {
            if (string.IsNullOrEmpty(messageId)) return;
            lock (_outboxLock)
            {
                if (!File.Exists(_outboxPath)) return;
                var rest = File.ReadAllLines(_outboxPath)
                    .Where(l => NetworkMessage.FromJson(l)?.MessageId != messageId).ToArray();
                File.WriteAllLines(_outboxPath, rest);
            }
        }

        public void Dispose()
        {
            if (_cts.IsCancellationRequested) return;
            _cts.Cancel();
            _heartbeat.Dispose();
            _client?.Close();
        }
    }
}