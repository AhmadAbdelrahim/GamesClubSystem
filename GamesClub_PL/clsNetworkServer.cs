using GamesClubShared;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Text;


namespace GamesClub_PL
{
    // ══════════════════════════════════════
    // clsNetworkServer.cs — جانب المدير
    // ══════════════════════════════════════
    internal class clsNetworkServer : IDisposable
    {
        private readonly int _port;
        private readonly int _heartbeatInterval;
        private readonly int _maxClients;

        public clsNetworkServer()
        {
            clsConfigurationManager config = clsConfigurationManager.Instance;
            _port = config.ServerPort;
            _heartbeatInterval = config.HeartbeatInterval;
            _maxClients = config.MaxClients;

            Debug.WriteLine($"🌐 Network Server initialized:");
            Debug.WriteLine($"   Port: {_port}");
            Debug.WriteLine($"   Heartbeat: {_heartbeatInterval}ms");
            Debug.WriteLine($"   Max Clients: {_maxClients}");
        }

        public clsNetworkServer(int port = 0) : this()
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
        public event Action<NetworkMessage>? OnMessageReceived;
        public event Action<string>? OnStationConnected;
        public event Action<string>? OnStationDisconnected;

        public IReadOnlyDictionary<string, NetworkMessage>LastStatus => _lastStatus;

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
                    Debug.WriteLine($"❌ Error accepting client: {ex.Message}");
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

            clsLogger.Log($"📍 New client connection attempt: {clientId}");

            try
            {
                // ✅ فحص عدد العملاء المتصلين
                lock (_stationsLock)
                {
                    if (_stations.Count >= _maxClients)
                    {
                        clsLogger.Log($"⚠️ Max clients reached ({_maxClients}). Rejecting client: {clientId}");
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
                                clsLogger.Log($"🔌 Client disconnected: {stationId ?? clientId}");
                                break;
                            }
                            continue;
                        }

                        // ✅ تحليل الرسالة
                        var msg = NetworkMessage.FromJson(line);
                        if (msg == null)
                        {
                            clsLogger.Log($"⚠️ Invalid message from client: {clientId}");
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
                                    clsLogger.Log($"⚠️ Duplicate station detected: {stationId}. Closing old connection.");
                                    // أغلق الاتصال القديم
                                    var oldClient = _stations[stationId];
                                    oldClient?.Close();
                                }

                                _stations[stationId] = client;  // ثم أضف الجديد
                            }

                            clsLogger.Log($"✅ Station registered: {stationId} (Client: {clientId})");
                            OnStationConnected?.Invoke(stationId);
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
                                clsLogger.Log($"💓 Heartbeat from: {msg.StationId}");
                            }
                        }

                        // ✅ أطلق الحدث
                        OnMessageReceived?.Invoke(msg);

                        // ✅ معلومات التصحيح
                        clsLogger.Log($"📩 Message received - Station: {msg.StationId}, Command: {msg.Command}");
                    }
                    catch (OperationCanceledException)
                    {
                        clsLogger.Log($"⏱️ Read timeout for client: {stationId ?? clientId}");
                        break;
                    }
                    catch (Exception ex)
                    {
                        clsLogger.Log($"❌ Error reading message: {ex.Message}");
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                clsLogger.Log($"❌ Critical error in HandleClientAsync: {ex.Message}");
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

                        clsLogger.Log($"🔴 Station disconnected: {stationId}");
                        OnStationDisconnected?.Invoke(stationId);
                    }
                    else
                    {
                        clsLogger.Log($"🔴 Client disconnected before registration: {clientId}");
                    }
                }
                catch (Exception ex)
                {
                    clsLogger.Log($"❌ Error during cleanup: {ex.Message}");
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
            TcpClient? client;

            lock (_stationsLock)
            {
                if (!_stations.TryGetValue(stationId, out client))
                    return false;
            }
                
            try
            {
                //var writer = new StreamWriter(client.GetStream())  // ❌ لا يتم التخلص منها!

                using var writer = new StreamWriter(client!.GetStream(), leaveOpen: true)
                { AutoFlush = true };

                await writer.WriteLineAsync(msg.ToJson());
                return true;
            }
            catch
            {
                lock (_stationsLock)
                    _stations.Remove(stationId);
                return false;
            }
        }

        // ✅ إرسال لكل الأجهزة
        public async Task BroadcastAsync(NetworkMessage msg)
        {
            foreach (var id in _stations.Keys.ToList())
                await SendAsync(id, msg);
        }

        // ✅ قائمة الأجهزة المتصلة
        public List<string> GetConnectedStations() => _stations.Keys.ToList();

        public void Dispose()
        {
            if (_disposed) return;
            _running = false;
            _listener?.Stop();
            foreach (var c in _stations.Values)
                try { c.Close(); } catch { }
            _disposed = true;
        }
    }
}
