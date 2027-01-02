using GamesClub.Services;
using GamesClub_BeL.Core;
using GamesClubShared.Enums;
using GamesClubShared.Interfaces.Repositories;
using GamesClubShared.Interfaces.Services;
using GamesClubShared.Network;
using GamesClubShared.Session;
using Timer = System.Windows.Forms.Timer;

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

        private readonly ISessionRepository _sessions;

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
                                Func<string, string, Task> sendCommand, ISessionRepository sessions)
        {
            _server = server;
            _repository = repository;
            _sessionManager = sessionManager;
            _lblConnected = lblConnected;
            _currentScreen = currentScreen;
            _sendCommand = sendCommand;
            _sessions = sessions;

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
                if (room.IsRunning && room.Seconds > 0 &&
                    _sessions.GetTableByStation(e.StationId) is { } table)
                {
                    string externalId = Guid.NewGuid().ToString("N");
                    string player = string.IsNullOrWhiteSpace(room.PlayerName) ? "زائر" : room.PlayerName;
                    if (_sessionManager.SaveSession(e.StationId, room.Seconds, table.HourlyRate,
                                                    player, room.GameType, externalId))
                    {
                        room.IsRunning = false;
                        room.ResetSeconds();
                        if (_lblConnected.IsHandleCreated)
                            _lblConnected.BeginInvoke(() => AskToCollect(externalId));
                    }
                }
                _repository.NotifyChanged(room);
            }
            UpdateConnectedCount();
        }

        // الشبكة على خيط آخر، فننقل المعالجة لخيط الواجهة
        private void Server_OnMessageReceived(object? sender, MessageEventArgs e)
        {
            if (_lblConnected.IsHandleCreated)
                _lblConnected.BeginInvoke(() => Handle(e.Message));
        }

        private void Handle(NetworkMessage msg)
        {
            var room = _repository.GetOrCreate(msg.StationId);
            room.LastHeartbeat = DateTime.Now;

            if (msg.Command is NetCmd.Status or NetCmd.Heartbeat)
            {
                room.PlayerName = msg.PlayerName ?? "";
                room.GameType = msg.GameType ?? "";
                room.IsRunning = msg.IsRunning;          // كانت دائمًا true
                room.SetSeconds(msg.Seconds);
                _repository.NotifyChanged(room);
            }
            else if (msg.Command == NetCmd.SessionEnd)
            {
                SaveStationSession(msg, room);
            }
        }

        private async void SaveStationSession(NetworkMessage msg, RoomState room)
        {
            try
            {
                // لا نثق في أرقام المحطة: حدود للمدة، والسعر من قاعدتنا
                if (string.IsNullOrEmpty(msg.MessageId) || msg.Seconds <= 0 || msg.Seconds > 86_400) return;

                if (_sessions.ExistsByExternalId(msg.MessageId))
                {
                    await ConfirmAsync(msg);             // محفوظة من قبل
                    return;
                }

                if (_sessions.GetTableByStation(msg.StationId) is not { } table) return;

                string player = string.IsNullOrWhiteSpace(msg.PlayerName) ? "زائر" : msg.PlayerName;
                bool saved = _sessionManager.SaveSession(msg.StationId, msg.Seconds, table.HourlyRate,
                                                         player, msg.GameType ?? "", msg.MessageId);
                if (!saved) return;                      // بدون تأكيد، فالمحطة تعيد الإرسال

                await ConfirmAsync(msg);
                room.IsRunning = false;
                room.ResetSeconds();
                _repository.NotifyChanged(room);
                AskToCollect(msg.MessageId);
            }
            catch (Exception ex)
            {
                GamesClubShared.Logging.Logger.Log(ex, "SaveStationSession");
            }
        }

        private Task ConfirmAsync(NetworkMessage msg) =>
            _server.SendAsync(msg.StationId, new NetworkMessage
            {
                Command = NetCmd.SessionSaved,
                StationId = msg.StationId,
                MessageId = msg.MessageId
            });

        private void AskToCollect(string externalId)
        {
            if (_lblConnected.InvokeRequired)
            {
                _lblConnected.BeginInvoke(new Action(() => AskToCollect(externalId)));
                return;
            }
            var user = UserSession.CurrentUser;
            int id = _sessions.GetPendingSessionId(externalId);
            if (user == null || id <= 0) return;

            if (MessageBox.Show("هل تم تحصيل المبلغ؟", "تحصيل",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            if (!_sessions.PayPendingSession(id, user.UserId, "Cash"))
                MessageBox.Show("تعذر تسجيل الدفع. الجلسة محفوظة كغير مدفوعة.");
            else Audit.Write("Payment", "Session", id, "Station");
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

     
    }
}