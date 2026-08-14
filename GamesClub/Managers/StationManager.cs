using Timer = System.Windows.Forms.Timer;
using GamesClubShared.Enums;
using GamesClubShared.Interfaces.Services;
using GamesClubShared.Network;
using GamesClubShared.Session;
using GamesClub_BeL.Core;

namespace GamesClub
{
    /// <summary>
    /// يتحكم في تحديث عناصر الـ UI (Label)
    /// ويستقبل أحداث الشبكة
    /// لكن وجوده في الـ UI صحيح لأنه جسر بين الشبكة والعرض،
    /// وهو نمط Presenter أو Controller داخل الـ UI
    /// </summary>
    public sealed class StationManager : IDisposable
    {
        private readonly NetworkServer _server;
        private readonly RoomRepository _repository;

        private readonly ISessionManager _sessionManager; // إضافة مدير الجلسات

        private readonly Control _lblConnected;     // الـ Label الخاص بالعداد

        private readonly Func<UserControl?> _currentScreen; // للحصول على الشاشة الحالية
        
        private readonly Func<string, string, Task> _sendCommand;   // إرسال أمر

        private bool _disposed = false;
        
        // Constructor محدث لاستقبال RoomRepository الجديد
        public StationManager(NetworkServer server,
                                RoomRepository repository,                      // تغيير النوع هنا
                                ISessionManager sessionManager,
                                Control lblConnected,
                                Func<UserControl?> currentScreen,
                                Func<string, string, Task> sendCommand)
        {
            _server = server;
            _repository = repository;
            _sessionManager = sessionManager;
            _lblConnected = lblConnected;
            _currentScreen = currentScreen;
            _sendCommand = sendCommand;

            // الاشتراك في أحداث الشبكة
            _server.OnStationConnected += Server_OnStationConnected;
            _server.OnStationDisconnected += Server_OnStationDisconnected;
            _server.OnMessageReceived += Server_OnMessageReceived;

            // الاشتراك في حدث التحديث الدوري الصادر من الـ Repository (خيط Timer)
            _repository.RoomChanged += Repository_OnRoomChanged;

            // تحديث العداد أول مرة
            UpdateConnectedCount();
        }
        // ═══════════════════════════════════════════════════════
        //  معالجة أحداث الشبكة (تُستدعى من خيط الشبكة)
        // ═══════════════════════════════════════════════════════
        private void Server_OnStationConnected(object? sender, StationEventArgs e)
        {
            // GetOrCreate آمن للخيوط بفضل ConcurrentDictionary
            var room = _repository.GetOrCreate(e.StationId);
            room.IsOnline = true;
            _repository.NotifyChanged(room);
            // تحديث العداد (يجب أن يتم بخيط الـ UI)
            UpdateConnectedCount();
        }
        private void Server_OnStationDisconnected(object? sender, StationEventArgs e)
        {
            if (_repository.TryGet(e.StationId, out var room))
            {
                room.IsOnline = false;
                _repository.NotifyChanged(room);
            }
            // تحديث العداد (يجب أن يتم بخيط الـ UI)
            UpdateConnectedCount();
        }
        private void Server_OnMessageReceived(object? sender, MessageEventArgs e)
        {
            var msg = e.Message;
            var room = _repository.GetOrCreate(msg.StationId);

            // تحديث بيانات المحطة بناءً على الرسالة الواردة - حتى لو كانت أمر Stop
            room.PlayerName = msg.PlayerName;
            room.GameType = msg.GameType;
            room.HourlyRate = msg.HourlyRate;
            room.LastHeartbeat = msg.Timestamp;


            // منطق جديد: إذا كان الأمر هو STOP
            if (msg.Command == NetCmd.Stop)
            {
                // 1. إيقاف الجلسة وأخذ لقطة (Snapshot) للبيانات قبل إعادة التعيين
                var snapshot = _repository.StopAndResetStation(msg.StationId);

                // 2. حفظ الجلسة باستخدام بيانات اللقطة - وليس room
                if (snapshot != null)
                {
                    _sessionManager.SaveSession(
                        snapshot.StationId,
                        snapshot.Seconds,
                        snapshot.HourlyRate,
                        snapshot.PlayerName,
                        snapshot.GameType);
                }
            }
            else if (msg.Command == NetCmd.Status || msg.Command == NetCmd.Heartbeat)
            {
                // تحديث حالة التشغيل
                room.IsRunning = true;

                // إعلام الـ UI بتحديث حالة المحطة (كل ثانية عند الـ Heartbeat)
                _repository.NotifyChanged(room);
            }
            else if (msg.Command == NetCmd.Lock)
            {
                room.IsLocked = true;
                _repository.NotifyChanged(room);
            }
            else if (msg.Command == NetCmd.Unlock)
            {
                room.IsLocked = false;
                _repository.NotifyChanged(room);
            }
            else
            {
                // أي أمر آخر (مثل رسالة عادية) - نُعلم الـ UI بالتحديث
                _repository.NotifyChanged(room);
            }
        }
        // ═══════════════════════════════════════════════════════
        //  معالجة حدث التحديث الدوري من الـ Repository (خيط الـ Timer)
        // ═══════════════════════════════════════════════════════
        private void Repository_OnRoomChanged(object? sender, RoomState room)
        {
            // الأمان الكامل: يتم استدعاؤه من خيط الـ Timer، لذا يجب نقله لخيط الـ UI
            // نستخدم BeginInvoke لتحديث الـ UI بشكل غير متزامن دون انتظار الرد
            if (_lblConnected.InvokeRequired)
            {
                _lblConnected.BeginInvoke(new Action(() => UpdateUIBasedOnRoom(room)));
            }
            else
            {
                UpdateUIBasedOnRoom(room);
            }
        }
        // ═══════════════════════════════════════════════════════
        //  دوال تحديث واجهة المستخدم (تعمل فقط على خيط الـ UI)
        // ═══════════════════════════════════════════════════════
        /// <summary>
        /// تحديث عداد المحطات المتصلة - يتم استدعاؤها من أحداث الشبكة أو من أي مكان
        /// </summary>
        public void UpdateConnectedCount()
        {
            int count = _server.GetConnectedStations().Count;

            // تحديث الـ Label يجب أن يكون على خيط الـ UI
            if (_lblConnected.InvokeRequired)
            {
                _lblConnected.BeginInvoke(new Action(() =>
                {
                    _lblConnected.Text = $"متصل : {count}";
                }));
            }
            else
            {
                _lblConnected.Text = $"متصل : {count}";
            }
        }

        /// <summary>
        /// تحديث واجهة المستخدم بناءً على بيانات الغرفة المحدثة
        /// </summary>
        private void UpdateUIBasedOnRoom(RoomState room)
        {
            // هنا ستضع المنطق الذي يحدث الـ UserControl الخاص بالمحطة (مثل ctrl8Pool أو ucStationCard)
            // مثلاً: البحث عن الـ Control الخاص بهذه المحطة وتحديث عداد الثواني أو حالة التشغيل

            // مثال توضيحي (عندما نضيف الـ Controls لاحقاً):
            // var control = FindStationControl(room.StationId);
            // if (control != null)
            // {
            //     control.UpdateState(room);
            // }

            // حالياً، يمكننا فقط طباعة الحالة في الـ Console للتأكد من أن الحدث يعمل
            System.Diagnostics.Debug.WriteLine($"🔄 تحديث المحطة {room.StationId}: {room.Seconds} ثانية، الحالة: {(room.IsRunning ? "شغالة" : "متوقفة")}");
        }

        // ═══════════════════════════════════════════════════════
        //  تحرير الموارد (Dispose)
        // ═══════════════════════════════════════════════════════
        public void Dispose()
        {
            if (_disposed) return;

            // فك الاشتراك من جميع الأحداث لمنع تسرب الذاكرة
            if (_server != null)
            {
                _server.OnStationConnected -= Server_OnStationConnected;
                _server.OnStationDisconnected -= Server_OnStationDisconnected;
                _server.OnMessageReceived -= Server_OnMessageReceived;
            }

            if (_repository != null)
            {
                _repository.RoomChanged -= Repository_OnRoomChanged;
            }

            _disposed = true;
        }

        // ══════════════════════════════
        // Session Save حفظ جلسة Client في الداتابيز
        // ══════════════════════════════
        private static SessionCompletedEventArgs BuildSession(NetworkMessage msg)
        {
            // بناء EventArgs من بيانات الشبكة
            if (!decimal.TryParse(msg.Data, out decimal fees))
                fees = 0;

            return new SessionCompletedEventArgs(
                timeText: TimeSpan.FromSeconds(msg.Seconds).ToString(@"hh\:mm\:ss"),
                timeInSecond: msg.Seconds,
                ratePerHour: msg.HourlyRate,
                totalFees: fees,
                tablePlayer: msg.PlayerName,
                tableTitle: msg.StationId,
                gameType: msg.GameType,
                sessionDate: msg.Timestamp);
        }
    }
}