using GamesClubShared;
using Timer = System.Windows.Forms.Timer;
using GamesClub_BeL.Core;

namespace GamesClub
{
    public partial class ucPlayRoom : UserControl
    {
        // ─── Events (مرة واحدة فقط) ───
        public event Action OnBackRequested;
        public event Action<string> OnStopRoom;
        public event Action<string> OnLockRoom;
        public event Action<string> OnUnlockRoom;   // ← مطابق لـ "منح الغرفة"
        public event Action<string, string> OnSendMessage;

        // ─── Fields ───
        private readonly string _roomId;
        private readonly RoomRepository _repository;
        private readonly Timer _timer = new() { Interval = 1000 };

        // ─── Properties ───
        public string RoomId => _roomId; // ★ إضافة خاصية RoomId

        // ─── Constructor ───
        public ucPlayRoom(string roomId, RoomRepository repository)
        {
            InitializeComponent();
            _roomId = roomId;
            _repository = repository;
            LoadRoom();
        }

        private void LoadRoom()
        {
            lblRoomName.Text = $"غرفة اللعب — {_roomId}";
            _timer.Tick += (_, _) => UpdateDisplay();
            _timer.Start();
        }

        // ─── دالة تحديث من الـ Repository (للاستدعاء من frmDashboard) ───
        public void UpdateLiveState(RoomState room)
        {
            if (room.StationId != _roomId) return;

            lblTopTimer.Text = TimeSpan.FromSeconds(room.Seconds).ToString(@"hh\:mm\:ss");
            lblPlayerName.Text = room.PlayerName;
            lblGameType.Text = room.GameType;

            if (room.IsOnline && room.IsRunning)
                SetOnline();
            else if (room.IsOnline && !room.IsRunning)
                SetSessionEnded();
            else
                SetOffline();
        }

        private void UpdateDisplay()
        {
            if (!_repository.TryGet(_roomId, out var room)) return;

            // 1. تحديث المؤقت واسم اللاعب ونوع اللعبة
            lblTopTimer.Text = TimeSpan.FromSeconds(room.Seconds).ToString(@"hh\:mm\:ss");
            lblPlayerName.Text = room.PlayerName;
            lblGameType.Text = room.GameType;

            // 2. تحديث الحالة
            if (room.IsOnline && room.IsRunning)
                SetOnline();
            else if (room.IsOnline && !room.IsRunning)
                SetSessionEnded();
            else
                SetOffline();

            // 3. (اختياري) تحديث قائمة اللاعبين إن وجدت
            // إذا كان لديك ListBox أو Panel يعرض اللاعبين، يمكنك تحديثه هنا
        }

        // ─── تحديث واجهة الحالة ───
        private void SetOnline()
        {
            lblStatus.Text = "🟢 نشط";
            lblStatus.ForeColor = Color.LimeGreen;
            BackColor = Color.FromArgb(22, 34, 56);
        }

        private void SetOffline()
        {
            lblStatus.Text = "🔴 غير متصل";
            lblStatus.ForeColor = Color.OrangeRed;
            BackColor = Color.FromArgb(50, 50, 50);
        }

        private void SetSessionEnded()
        {
            lblStatus.Text = "✅ منته";
            lblStatus.ForeColor = Color.FromArgb(192, 221, 122);
            BackColor = Color.FromArgb(22, 34, 56);
        }

        // ─── أحداث الأزرار ───
        private void btnBack_Click(object sender, EventArgs e)
            => OnBackRequested?.Invoke();

        private void btnStop_Click(object sender, EventArgs e)
            => OnStopRoom?.Invoke(_roomId);

        private void btnLock_Click(object sender, EventArgs e)
            => OnLockRoom?.Invoke(_roomId);

        // ★ زر "منح الغرفة" (Unlock)
        private void btnUnlock_Click(object sender, EventArgs e)
            => OnUnlockRoom?.Invoke(_roomId);

        private void btnSend_Click(object sender, EventArgs e)
        {
            string msg = txtbMessage.Text.Trim();
            if (!string.IsNullOrWhiteSpace(msg))
                OnSendMessage?.Invoke(_roomId, msg);
        }
    }
}