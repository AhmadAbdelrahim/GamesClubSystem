using GamesClub.Services;
using GamesClub_BeL.Core;
using GamesClubShared;
using Sunny.UI;
using Timer = System.Windows.Forms.Timer;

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
        private bool? _lastImageOnline;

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
            Disposed += (_, _) => _timer.Dispose();
            lblRoomName.Text = $"غرفة اللعب — {_roomId}";
            lblYou.Text = "صاحب الجلسة";
            lblYou.Visible = false;
            lblPName.Text = "لا يوجد لاعب";
            lblDot.ForeColor = Color.Gray;
            lblPlayerName.Text = "—";
            uiLabel9.ForeColor = Color.Gray;
            lblTopTimer.Text = "00:00:00";
            lblTopTimer.ForeColor = Color.Gray;

            uiButton1.Enabled = false;
            uiButton2.Enabled = false;
            uiButton3.Enabled = false;

            btnSitting.Visible = false;
            btnSound.Visible = false;
            btnFullScreen.Visible = false;
            txtbMessage.Enabled = false;
            txtbMessage.Dock = DockStyle.Fill;

            //الأزرار مخفية، فأعمدتها تتصفر وخانة الرسالة تاخد العرض كله. ولما نشغلهم نرجع كل عمود لـ40
            uiTableLayoutPanel6.ColumnStyles[1].Width = 0;
            uiTableLayoutPanel6.ColumnStyles[2].Width = 0;
            uiTableLayoutPanel6.ColumnStyles[3].Width = 0;

            pictureBox1.Image = _roomId.StartsWith("PS")? Properties.Resources.PlayStation1 : Properties.Resources.Pool1;

            _setRoomImage(false);

            uiButton1.Click += btnStop_Click;
            uiButton2.Click += btnSend_Click;
            uiButton3.Click += btnLock_Click;
            uiButton4.Click += btnUnlock_Click;
            _timer.Tick += (_, _) => UpdateDisplay();
            _timer.Start();
        }

        private void _setRoomImage(bool online)
        {
            if (_lastImageOnline == online) return;
            _lastImageOnline = online;

            string game = lblGameType.Text;

            pictureBox1.Image =
                game.Contains("شطرنج") ? (online ? Properties.Resources.Chess1 : Properties.Resources.Chess1_Gray) :
                game.Contains("تنس") ? (online ? Properties.Resources.TableTennis1 : Properties.Resources.TableTennis1_Gray) :
                game.Contains("طاولة") ? (online ? Properties.Resources.Backgammon1 : Properties.Resources.Backgammon1_Gray) :
                _roomId.StartsWith("PS") ? (online ? Properties.Resources.PlayStation1 : Properties.Resources.PlayStation1_Gray) :
                (online ? Properties.Resources.Pool1 : Properties.Resources.Pool1_Gray);
        }

        // ─── دالة تحديث من الـ Repository (للاستدعاء من frmDashboard) ───
        public void UpdateLiveState(RoomState room)
        {
            if (room.StationId != _roomId) return;

            lblTopTimer.Text = TimeSpan.FromSeconds(room.Seconds).ToString(@"hh\:mm\:ss");
            lblPlayerName.Text = room.PlayerName;
            lblGameType.Text = room.GameType;
            lblPName.Text = room.PlayerName;
            lblDot.ForeColor = room.IsOnline ? Color.FromArgb(63, 185, 80) : Color.OrangeRed;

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
            //البطاقة تعرض اللاعب الحقيقي وحالة اتصاله، وتتحدث كل ثانية مع المؤقت
            UiHelpers.SetText(lblTopTimer, TimeSpan.FromSeconds(room.Seconds).ToString(@"hh\:mm\:ss"));
            UiHelpers.SetText(lblPlayerName, room.PlayerName);
            UiHelpers.SetText(lblGameType, room.GameType);
            UiHelpers.SetText(lblPName, room.PlayerName);
            lblDot.ForeColor = room.IsOnline ? Color.FromArgb(63, 185, 80) : Color.OrangeRed;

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
            uiButton1.Enabled = true;
            uiButton2.Enabled = true;
            uiButton3.Enabled = true;
            txtbMessage.Enabled = true;

            _setRoomImage(true);
        }

        private void SetOffline()
        {
            lblStatus.Text = "🔴 غير متصل";
            lblStatus.ForeColor = Color.OrangeRed;
            BackColor = Color.FromArgb(50, 50, 50);
            uiButton1.Enabled = false;
            uiButton2.Enabled = false;
            uiButton3.Enabled = false;
            txtbMessage.Enabled = false;

            _setRoomImage(false);
        }

        private void SetSessionEnded()
        {
            lblStatus.Text = "✅ منته";
            lblStatus.ForeColor = Color.FromArgb(192, 221, 122);
            BackColor = Color.FromArgb(22, 34, 56);
            uiButton1.Enabled = false;
            uiButton2.Enabled = true;
            uiButton3.Enabled = true;
            txtbMessage.Enabled = true;

            _setRoomImage(false);
        }

        // ─── أحداث الأزرار ───
        private void btnBack_Click(object? sender, EventArgs e)
            => OnBackRequested?.Invoke();

        private void btnStop_Click(object? sender, EventArgs e)
            => OnStopRoom?.Invoke(_roomId);

        private void btnLock_Click(object? sender, EventArgs e)
            => OnLockRoom?.Invoke(_roomId);

        // ★ زر "منح الغرفة" (Unlock)
        private void btnUnlock_Click(object? sender, EventArgs e)
            => OnUnlockRoom?.Invoke(_roomId);

        private void btnSend_Click(object? sender, EventArgs e)
        {
            string msg = txtbMessage.Text.Trim();
            if (!string.IsNullOrWhiteSpace(msg))
                OnSendMessage?.Invoke(_roomId, msg);
        }
    }
}