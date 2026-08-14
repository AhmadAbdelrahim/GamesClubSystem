using GamesClub_BeL.Core;
using GamesClubShared.Network;

namespace GamesClub
{
    public partial class ucStationCard : UserControl
    {
        // ══════════════════════════════
        // Events للـ Dashboard
        // ══════════════════════════════
        public event Func<string, Task>? OnStopClicked;
        public event Func<string, Task>? OnLockClicked;
        public event Func<string, Task>? OnUnlockClicked;
        public event Func<string, Task>? OnMessageClicked;

        // ══════════════════════════════
        // Fields
        // ══════════════════════════════
        private readonly string _stationId;
        private bool _isRunning;
        private int _localSeconds; // عداد محلي

        // ══════════════════════════════
        // Properties
        // ══════════════════════════════
        // خاصية للقراءة فقط تعكس حالة التشغيل
        public bool IsRunning => _isRunning;

        // ══════════════════════════════
        // Constructor
        // ══════════════════════════════
        public ucStationCard()
        {
            InitializeComponent();            
        }

        // ══════════════════════════════
        // default constructor with parameter
        // ══════════════════════════════
        public ucStationCard(string stationId)
        {
            InitializeComponent();
            _stationId = stationId;
            lblStationId.Text = stationId;
            SetOffline();
        }

        // ══════════════════════════════
        // تحديث الحالة من الشبكة
        // ══════════════════════════════
        public void UpdateStatus(NetworkMessage msg)
        {
            _isRunning = msg.IsRunning;
            _localSeconds = msg.Seconds;

            lblGameType.Text = msg.GameType;
            lblPlayer.Text = string.IsNullOrEmpty(msg.PlayerName) ? "—" : msg.PlayerName;
            lblTime.Text = TimeSpan.FromSeconds(msg.Seconds).ToString(@"hh\:mm\:ss");

            if (msg.IsRunning)
            {
                lblStatus.Text = "🟢 تشغيل";
                lblStatus.ForeColor = Color.LimeGreen;
                this.BackColor = Color.FromArgb(20, 0, 80, 0);
            }
            else
            {
                lblStatus.Text = "⚪ خامل";
                lblStatus.ForeColor = Color.Gray;
                this.BackColor = Color.FromArgb(22, 34, 56);
            }
        }       

        // ✅ يُستدعى من Timer Dashboard كل ثانية
        public void TickIfRunning()
        {
            if (!_isRunning) return;
            _localSeconds++;
            lblTime.Text = TimeSpan.FromSeconds(_localSeconds).ToString(@"hh\:mm\:ss");
        }

        public void SetOnline()
        {
            lblStatus.Text = "⚪ خامل";
            lblStatus.ForeColor = Color.Gray;
            this.BackColor = Color.FromArgb(22, 34, 56);
        }

        public void SetOffline()
        {
            _isRunning = false;
            lblStatus.Text = "🔴 غير متصل";
            lblStatus.ForeColor = Color.OrangeRed;
            lblTime.Text = "00:00:00";
            lblPlayer.Text = "—";
            this.BackColor = Color.FromArgb(50, 50, 50);
        }

        public void SetSessionEnded()
        {
            _isRunning = false;
            _localSeconds = 0;
            lblStatus.Text = "✅ منته";
            lblStatus.ForeColor = Color.FromArgb(192, 221, 122);
            lblTime.Text = "00:00:00";
            lblPlayer.Text = "—";
            this.BackColor = Color.FromArgb(22, 34, 56);
        }

        public void SetGameType(string gameType) => lblGameType.Text = gameType;

        // ══════════════════════════════
        // Button Events
        // ══════════════════════════════
        private async void btnStop_Click(object sender, EventArgs e)
        {
            await (OnStopClicked?.Invoke(_stationId) ?? Task.CompletedTask);
        }            

        private async void btnLock_Click(object sender, EventArgs e)
        {
            await (OnLockClicked?.Invoke(_stationId) ?? Task.CompletedTask);
            btnUnlock.Visible = true;  // ✅ أظهر Unlock
            btnLock.Visible = false;
        }

        private async void btnUnlock_Click(object sender, EventArgs e)
        {
            await (OnUnlockClicked?.Invoke(_stationId) ?? Task.CompletedTask);
            btnUnlock.Visible = false; // ✅ أخفِ Unlock
            btnLock.Visible = true;
        }

        private async void btnMessage_Click(object sender, EventArgs e)
            => await(OnMessageClicked?.Invoke(_stationId) ?? Task.CompletedTask);


        public void UpdateRoomState(RoomState room)
        {
            // تحديث واجهة البطاقة بناءً على حالة الغرفة
            //lblPlayerName.Text = room.PlayerName;
            lblGameType.Text = room.GameType;
            //lblTimer.Text = TimeSpan.FromSeconds(room.Seconds).ToString(@"hh\:mm\:ss");

            if (room.IsOnline && room.IsRunning)
                SetOnline();
            else if (room.IsOnline && !room.IsRunning)
                SetSessionEnded();
            else
                SetOffline();
        }
        
    }
}
