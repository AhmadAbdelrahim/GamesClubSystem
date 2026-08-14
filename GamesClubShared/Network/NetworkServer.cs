using AntdUI;
using GamesClubShared.Configuration;
using GamesClubShared.Enums;
using GamesClubShared.Logging;
using Sunny.UI;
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
            var clientId = Guid.NewGuid().ToString().Substring(0, 8); // معرف فريد للعميل
            var lastHeartbeat = DateTime.UtcNow;

            Logger.Log($"📍 New client connection attempt: {clientId}");

            try
            {
                // ✅ فحص عدد العملاء المتصلين
                lock (_stationsLock)
                {
                    if (_stations.Count >= _maxClients)
                    {
                        Logger.Log($"⚠️ Max clients reached ({_maxClients}). Rejecting client: {clientId}");
                        client.Close();
                        return;
                    }
                }

                // ✅ إعداد القراءة مع Timeout
                client.ReceiveTimeout = 1000 * (_heartbeatInterval + 5000); // 5 ثواني إضافية
                using var reader = new StreamReader(client.GetStream(), Encoding.UTF8);

                while (client.Connected && _running)
                {
                    try
                    {
                        // ✅ قراءة الرسالة مع Timeout
                        string? line = null;

                        if (client.Available > 0 || (DateTime.UtcNow - lastHeartbeat).TotalMilliseconds < _heartbeatInterval)
                        {
                            // استخدم ReadLineAsync مع CancellationToken للـ Timeout
                            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(30));
                            line = await reader.ReadLineAsync(cts.Token);
                        }

                        if (line == null)
                        {
                            // ✅ تحقق من انقطاع الاتصال
                            if (!client.Connected)
                            {
                                Logger.Log($"🔌 Client disconnected: {stationId ?? clientId}");
                                break;
                            }
                            continue;
                        }

                        // ✅ تحليل الرسالة
                        var msg = NetworkMessage.FromJson(line);
                        if (msg == null)
                        {
                            Logger.Log($"⚠️ Invalid message from client: {clientId}");
                            continue;
                        }

                        // ✅ تسجيل الجهاز عند أول اتصال
                        if (msg.Command == NetCmd.Connect || !_stations.ContainsKey(msg.StationId))
                        {
                            stationId = msg.StationId;

                            // ✅ التحقق من عدم وجود تكراد
                            lock (_stationsLock)
                            {
                                if (_stations.ContainsKey(stationId))
                                {
                                    Logger.Log($"⚠️ Duplicate station detected: {stationId}. Closing old connection.");
                                    // أغلق الاتصال القديم
                                    var oldClient = _stations[stationId];
                                    oldClient?.Close();
                                }

                                _stations[stationId] = client;  // ثم أضف الجديد
                            }

                            Logger.Log($"✅ Station registered: {stationId} (Client: {clientId})");
                            
                            //OnStationConnected?.Invoke(stationId);
                            OnStationConnected?.Invoke(this, new StationEventArgs(stationId,((IPEndPoint?)client.Client.RemoteEndPoint)?.Address.ToString()));
                        }

                        // ✅ حدّث آخر حالة
                        if (msg.Command == NetCmd.Status || msg.Command == NetCmd.Heartbeat)
                        {
                            lock (_stationsLock)
                            {
                                _lastStatus[msg.StationId] = msg;
                            }
                            lastHeartbeat = DateTime.UtcNow;

                            if (msg.Command == NetCmd.Heartbeat)
                            {
                                Logger.Log($"💓 Heartbeat from: {msg.StationId}");
                            }
                        }

                        // ✅ أطلق الحدث
                        //OnMessageReceived?.Invoke(msg);
                        OnMessageReceived?.Invoke(this, new MessageEventArgs(msg));

                        // ✅ معلومات التصحيح
                        Logger.Log($"📩 Message received - Station: {msg.StationId}, Command: {msg.Command}");
                    }
                    catch (OperationCanceledException)
                    {
                        Logger.Log($"⏱️ Read timeout for client: {stationId ?? clientId}");
                        break;
                    }
                    catch (Exception ex)
                    {
                        Logger.Log($"❌ Error reading message: {ex.Message}");
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ Critical error in HandleClientAsync: {ex.Message}");
            }
            finally
            {
                // ✅ تنظيف آمن عند قطع الاتصال
                try
                {
                    if (stationId != null)
                    {
                        lock (_stationsLock)
                        {
                            _stations.Remove(stationId);
                            _lastStatus.Remove(stationId);
                        }

                        Logger.Log($"🔴 Station disconnected: {stationId}");
                        OnStationDisconnected?.Invoke(this, new StationEventArgs(stationId, ((IPEndPoint?)client.Client.RemoteEndPoint)?.Address.ToString()));
                    }
                    else
                    {
                        Logger.Log($"🔴 Client disconnected before registration: {clientId}");
                    }
                }
                catch (Exception ex)
                {
                    Logger.Log($"❌ Error during cleanup: {ex.Message}");
                }
                finally
                {
                    client?.Close();
                    client?.Dispose();
                }
            }
        }
        // ══════════════════════════════════════
        // إرسال أمر لجهاز محدد
        // ══════════════════════════════════════
        public async Task<bool> SendAsync(string stationId, NetworkMessage msg)
        {
            //TcpClient? client;

            //lock (_stationsLock)
            //{
            //    if (!_stations.TryGetValue(stationId, out client))
            //        return false;
            //}
                
            //try
            //{
            //    //var writer = new StreamWriter(client.GetStream())  // ❌ لا يتم التخلص منها!

            //    using var writer = new StreamWriter(client!.GetStream(), leaveOpen: true)
            //    { AutoFlush = true };

            //    await writer.WriteLineAsync(msg.ToJson());
            //    return true;
            //}
            //catch (Exception ex)
            //{
            //    lock (_stationsLock)
            //    {
            //        _stations.Remove(stationId);
            //        _lastStatus.Remove(stationId);
            //    }

            //    OnStationDisconnected?.Invoke(this, new StationEventArgs(stationId, ((IPEndPoint?)client.Client.RemoteEndPoint)?.Address.ToString()));

            //    return false;
            //}


            if (!TryGetClient(stationId, out var client))
            {
                Logger.Log($"❌ Cannot send to '{stationId}' because it is offline.", enLogLevel.Warning);

                return false;
            }

            try
            {
                using var writer = new StreamWriter(client!.GetStream(), leaveOpen: true) {AutoFlush = true};

                await writer.WriteLineAsync(msg.ToJson());

                Logger.Log($"📤 Sent [{msg.Command}] to {stationId}");

                return true;
            }
            catch (Exception ex)
            {
                Logger.Log(
                    $"❌ Send failed to {stationId}: {ex.Message}", enLogLevel.Error);

                lock (_stationsLock)
                {
                    _stations.Remove(stationId);
                    _lastStatus.Remove(stationId);
                }

                //OnStationDisconnected?.Invoke(stationId);
                OnStationDisconnected?.Invoke(this, new StationEventArgs(stationId, ((IPEndPoint?)client.Client.RemoteEndPoint)?.Address.ToString()));
                return false;
            }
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