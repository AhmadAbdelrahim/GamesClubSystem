
namespace GamesClub_PL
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

        public ucStationCard()
        {
            InitializeComponent();            
        }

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
        public void UpdateStatus(bool isRunning, int seconds, string player, string gameType)
        {
            _isRunning = isRunning;
            _localSeconds = seconds;

            lblGameType.Text = gameType;
            lblPlayer.Text = string.IsNullOrEmpty(player) ? "—" : player;
            lblTime.Text = TimeSpan.FromSeconds(seconds).ToString(@"hh\:mm\:ss");

            if (isRunning)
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
    }
}
