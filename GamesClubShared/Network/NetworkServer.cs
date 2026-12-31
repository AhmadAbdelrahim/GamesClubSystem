using GamesClubShared.Configuration;
using GamesClubShared.Enums;
using GamesClubShared.Logging;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace GamesClubShared.Network
{
    // ══════════════════════════════════════
    // clsNetworkServer.cs — جانب المدير
    // ══════════════════════════════════════
    public class NetworkServer : IDisposable
    {
        private readonly int _port;
        private readonly int _heartbeatInterval;
        private readonly int _maxClients;
        private readonly System.Runtime.CompilerServices.ConditionalWeakTable<TcpClient, SemaphoreSlim> _sendLocks = new();


        public NetworkServer()
        {
            ConfigurationManager config = ConfigurationManager.Instance;
            _port = config.ServerPort;
            _heartbeatInterval = config.HeartbeatInterval;
            _maxClients = config.MaxClients;

            Debug.WriteLine($"🌐 Network Server initialized:");
            Debug.WriteLine($"   Port: {_port}");
            Debug.WriteLine($"   Heartbeat: {_heartbeatInterval}ms");
            Debug.WriteLine($"   Max Clients: {_maxClients}");
        }
        public NetworkServer(int port = 0) : this()
        {
            if (port > 0 && port != _port)
            {
                Debug.WriteLine($"⚠️ Custom port provided: {port} (Configuration port: {_port})");
                // يمكن السماح بالمنفذ المخصص أو تجاهله
            }
        }

        private readonly object _stationsLock = new();
        private TcpListener? _listener;
        private bool _running;
        private bool _disposed;

        // قاموس الأجهزة المتصلة: StationId → Client
        private readonly Dictionary<string, TcpClient> _stations = new();
        // آخر حالة لكل جهاز
        private readonly Dictionary<string, NetworkMessage> _lastStatus = new();
        // حدث عند استقبال رسالة من جهاز       
        // ✅ أحداث للـ UI
        //public event Action<NetworkMessage>? OnMessageReceived;
        public event EventHandler<MessageEventArgs>? OnMessageReceived;
        public event EventHandler<StationEventArgs>? OnStationConnected;
        public event EventHandler<StationEventArgs>? OnStationDisconnected;



        //public event Action<string>? OnStationConnected;
        //public event Action<string>? OnStationDisconnected;

        public IReadOnlyDictionary<string, NetworkMessage> LastStatus
        {
            get
            {
                lock (_stationsLock)
                {
                    return new Dictionary<string, NetworkMessage>(_lastStatus);
                }
            }
        }

        public bool IsRunning => _running;
        public int Port => _port;

        // ══════════════════════════════════════
        // بدء الـ Server
        // ══════════════════════════════════════
        public void Start()
        {
            _listener = new TcpListener(IPAddress.Any, _port);
            _listener.Start();
            _running = true;

            Debug.WriteLine($"✅ Server started on port {_port}");
            // Accept connections بشكل غير متزامن
            Task.Run(AcceptClientsAsync);
        }
        private async Task AcceptClientsAsync()
        {
            while (_running && _listener != null)
            {
                try
                {
                    var client = await _listener.AcceptTcpClientAsync();
                    _ = Task.Run(() => HandleClientAsync(client));
                }
                catch (Exception ex)
                {
                    if (_running)
                        Logger.Log($"❌ Error accepting client: {ex.Message}");
                    break;
                }
            }
        }

        /// <summary>
        /// معالج العميل المتقدم
        /// ✅ استخدام Configuration Manager
        /// ✅ معالجة Heartbeat
        /// ✅ حماية من Race Conditions
        /// ✅ تسجيل تفصيلي للأخطاء
        /// </summary>

        private async Task HandleClientAsync(TcpClient client)
        {
            string? stationId = null;
            string? address = (client.Client.RemoteEndPoint as IPEndPoint)?.Address.ToString();

            try
            {
                using var reader = new StreamReader(client.GetStream(), Encoding.UTF8);

                while (_running)
                {
                    // المحطة بتبعت نبضة كل 5 ثوانٍ، فسكوت 20 ثانية معناه إنها وقعت
                    using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(20));
                    string? line = await reader.ReadLineAsync(cts.Token);
                    if (line == null) break;               // الطرف الآخر قفل الاتصال
                    if (line.Length > 4096) break;         // رسالة غير طبيعية

                    var msg = NetworkMessage.FromJson(line);
                    if (msg == null || string.IsNullOrWhiteSpace(msg.StationId)) continue;

                    if (!IsAuthorized(msg))
                    {
                        Logger.Log($"Rejected station '{msg.StationId}' from {address}");
                        break;
                    }

                    if (stationId == null)
                    {
                        if (!TryRegister(msg.StationId, client)) break;
                        stationId = msg.StationId;
                        OnStationConnected?.Invoke(this, new StationEventArgs(stationId, address));
                    }
                    else if (msg.StationId != stationId) break;   // اتصال واحد = محطة واحدة

                    if (msg.Command is NetCmd.Status or NetCmd.Heartbeat)
                        lock (_stationsLock) _lastStatus[stationId] = msg;

                    OnMessageReceived?.Invoke(this, new MessageEventArgs(msg));
                }
            }
            catch (OperationCanceledException) { Logger.Log($"Station timeout: {stationId}"); }
            catch (Exception ex) { Logger.Log($"Client error ({stationId}): {ex.Message}"); }
            finally
            {
                bool removed = false;
                lock (_stationsLock)
                {
                    // نحذف فقط لو الاتصال المسجل هو نفس الاتصال ده
                    if (stationId != null && _stations.TryGetValue(stationId, out var current) && current == client)
                    {
                        _stations.Remove(stationId);
                        _lastStatus.Remove(stationId);
                        removed = true;
                    }
                }
                client.Dispose();
                if (removed)
                    OnStationDisconnected?.Invoke(this, new StationEventArgs(stationId!, address));
            }
        }

        private bool TryRegister(string stationId, TcpClient client)
        {
            lock (_stationsLock)
            {
                if (_stations.TryGetValue(stationId, out var old)) old.Close();   // إعادة اتصال بنفس السر
                else if (_stations.Count >= _maxClients) return false;

                _stations[stationId] = client;
                return true;
            }
        }

        private static bool IsAuthorized(NetworkMessage msg)
        {
            string? expected = ConfigurationManager.Instance.Get($"Stations:{msg.StationId}");
            if (string.IsNullOrEmpty(expected) || string.IsNullOrEmpty(msg.Token)) return false;

            return System.Security.Cryptography.CryptographicOperations.FixedTimeEquals(
                Encoding.UTF8.GetBytes(expected), Encoding.UTF8.GetBytes(msg.Token));
        }

        public async Task<bool> SendAsync(string stationId, NetworkMessage msg)
        {
            if (!TryGetClient(stationId, out var client)) return false;

            var gate = _sendLocks.GetValue(client!, _ => new SemaphoreSlim(1, 1));
            await gate.WaitAsync();
            try
            {
                using var writer = new StreamWriter(client!.GetStream(), leaveOpen: true) { AutoFlush = true };
                await writer.WriteLineAsync(msg.ToJson());
                return true;
            }
            catch (Exception ex) when (ex is IOException or ObjectDisposedException or InvalidOperationException)
            {
                Logger.Log($"Send failed to {stationId}: {ex.Message}", enLogLevel.Error);
                client!.Close();      // حلقة القراءة هتنظف التسجيل وتبلغ بالانقطاع
                return false;
            }
            finally { gate.Release(); }
        }
       
        // ✅ إرسال لكل الأجهزة
        public async Task BroadcastAsync(NetworkMessage msg)
        {          
            List<string> stations;
            lock (_stationsLock)
            {
                stations = _stations.Keys.ToList();
            }
            foreach (var id in stations)
            {
                await SendAsync(id, msg);
            }
            Logger.Log($"📢 Broadcast [{msg.Command}] sent to {stations.Count} station(s).");
        }

        // ✅ قائمة الأجهزة المتصلة
        public List<string> GetConnectedStations()
        {
            lock (_stationsLock)
            {
                return _stations.Keys.ToList();
            }
        }
        /// <summary>
        /// التحقق من أن الجهاز ما زال متصلاً فعلاً.
        /// لا يكفي وجوده داخل Dictionary.
        /// </summary>
        public bool IsConnected(string stationId)
        {
            lock (_stationsLock)
            {
                if (!TryGetClient(stationId, out var client))
                    return false;

                return client.Connected;
            }
        }
        /// <summary>
        /// إرجاع العميل إذا كان موجوداً ومتصلًا.
        /// </summary>
        private bool TryGetClient(string stationId, out TcpClient? client)
        {
            lock (_stationsLock)
            {
                if (_stations.TryGetValue(stationId, out client))
                {
                    if (client != null && client.Connected)
                        return true;
                }
                client = null;
                return false;
            }
        }
        public void Dispose()
        {
            if (_disposed) return;
            _running = false;
            _listener?.Stop();
            foreach (var c in _stations.Values)
                try { c.Close(); c.Dispose(); } catch { }
            _disposed = true;
            _stations.Clear();
            _lastStatus.Clear();
        }
    }
}