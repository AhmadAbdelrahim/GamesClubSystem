using GamesClubShared.Enums;
using GamesClubShared.Logging;
using System.Diagnostics;
using System.Net.Sockets;
using System.Text.Json;



namespace GamesClubShared.Network
{
    // ══════════════════════════════════════
    // clsNetworkClient.cs — جانب الجهاز الطرفي
    // ══════════════════════════════════════
    public class NetworkClient : IDisposable
    {
        private TcpClient _client;
        private StreamWriter _writer;
        private readonly string _serverIp;
        private readonly int _port;
        private readonly string _stationId;
        private readonly string _gameType;
        private bool _disposed;


        // ✅ إصلاح Heartbeat — يرسل الحالة الفعلية
        private bool _currentIsRunning;
        private int _currentSeconds;
        private string _currentPlayer = string.Empty;





        // ✅ يُستدعى من frmStationClient لتحديث الحالة
        public void UpdateCurrentStatus(bool isRunning, int seconds, string player)
        {
            _currentIsRunning = isRunning;
            _currentSeconds = seconds;
            _currentPlayer = player;
        }



        // ✅ Timer Heartbeat — يُعلم المسؤول أن الجهاز حي
        // ✅ Timer لإرسال Heartbeat كل 5 ثوانٍ
        private readonly System.Windows.Forms.Timer _heartbeatTimer;

        public event Action<NetworkMessage>? OnCommandReceived;
        public bool IsConnected => _client?.Connected ?? false;

        public NetworkClient(string serverIp, string stationId, string gameType, int port = 5555)
        {
            _serverIp = serverIp;
            _port = port;
            _stationId = stationId;
            _gameType = gameType;

            _heartbeatTimer = new System.Windows.Forms.Timer { Interval = 5000 };
            _heartbeatTimer.Tick += async (s, e) => await SendHeartbeatAsync();
        }

        // ══════════════════════════════════════
        // الاتصال بالمدير
        // ══════════════════════════════════════
        public async Task<bool> ConnectAsync()
        {
            try
            {
                _client = new TcpClient();
                await _client.ConnectAsync(_serverIp, _port);
                _writer = new StreamWriter(_client.GetStream())
                { AutoFlush = true };

                // ✅ ابدأ الاستماع للأوامر
                _ = Task.Run(ListenAsync);

                // ✅ أرسل إشعار الاتصال
                await SendAsync(new NetworkMessage
                {
                    Command = NetCmd.Connect,
                    StationId = _stationId,
                    GameType = _gameType
                });

                // ✅ ابدأ Heartbeat
                _heartbeatTimer.Start();
                return true;
            }
            catch { return false; }
        }

        //private async Task ListenAsync()
        //{
        //    if (_client == null) return;
        //    using var reader = new StreamReader(_client.GetStream());

        //    while (IsConnected)
        //    {
        //        try
        //        {
        //            string? line = await reader.ReadLineAsync();
        //            if (line == null) break;

        //            var msg = NetworkMessage.FromJson(line);
        //            if (msg != null)
        //                OnCommandReceived?.Invoke(msg);
        //        }
        //        catch { break; }
        //    }
        //}
        private async Task ListenAsync()
        {
            if (_client == null) return;
            using var reader = new StreamReader(_client.GetStream());

            while (IsConnected)
            {              
                try
                {
                    string? line = await reader.ReadLineAsync();
                    if (line == null) break;

                    if (!TryParseMessage(line, out var msg))
                    {
                        Logger.Log($"❌ Invalid JSON received: {line}");
                        continue;
                    }
                }
                catch (JsonException ex)
                {
                    Logger.Log($"❌ JSON parse error: {ex.Message}");
                }
                catch (IOException ex)
                {
                    Logger.Log($"❌ Network error: {ex.Message}");
                    break;
                }
            }
        }
        private bool TryParseMessage(string json, out NetworkMessage? msg)
        {
            try
            {
                msg = JsonSerializer.Deserialize<NetworkMessage>(json);
                return msg != null;
            }
            catch
            {
                msg = null;
                return false;
            }
        }
        // ══════════════════════════════════════
        // إرسال رسائل للمدير
        // ══════════════════════════════════════
        public async Task SendAsync(NetworkMessage msg)
        {
            try
            {
                if (_writer == null) return;
                await _writer.WriteLineAsync(msg.ToJson());
            }
            catch { /* فشل الإرسال */ }
        }

        // ✅ إرسال حالة الجلسة الحالية
        public async Task SendStatusAsync(bool isRunning, int seconds, string playerName = "")
        {
            await SendAsync(new NetworkMessage
            {
                Command = NetCmd.Status,
                StationId = _stationId,
                GameType = _gameType,
                IsRunning = isRunning,
                Seconds = seconds,
                PlayerName = playerName
            });
        }

        private async Task SendHeartbeatAsync()
        {
            // ✅ يرسل الحالة الفعلية — ليس false دائماً
            await SendAsync(new NetworkMessage
            {
                Command = NetCmd.Heartbeat,
                StationId = _stationId,
                GameType = _gameType,
                IsRunning = _currentIsRunning,  // ← إصلاح
                Seconds = _currentSeconds,     // ← إصلاح
                PlayerName = _currentPlayer       // ← إصلاح
            });
        }

        // ✅ إرسال نهاية الجلسة
        public async Task SendSessionEndAsync(decimal totalFees, int seconds, decimal hourlyRate, string playerName = "")
        {
            await SendAsync(new NetworkMessage
            {
                Command = NetCmd.SessionEnd,
                StationId = _stationId,
                GameType = _gameType,
                PlayerName = playerName,
                Seconds = seconds,
                HourlyRate = hourlyRate,     // ← إضافة
                Data = totalFees.ToString("F2")
            });
        }

        public void Dispose()
        {
            if (_disposed) return;
            _heartbeatTimer.Stop();
            _heartbeatTimer.Dispose();
            _writer?.Dispose();
            _client?.Close();
            _disposed = true;
        }
    }
}