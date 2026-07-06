
using GamesClubShared;
using GamesClubClient.Properties;

namespace GamesClubClient
{
    public partial class ctrl8Pool : ctrlBaseGame
    {
        // ══════════════════════════════════════
        // #region Constructor
        // ══════════════════════════════════════
        public ctrl8Pool()
        {
            InitializeComponent();
            pictureBox2.Image = Resources.pngwing_com__6_;
            btnStartStop.Image = Resources.start_B_32;            
        }

        // تحديد نوع اللعبة
        public override string GameType => "بلياردو";

        // تجاوز الخصائص لربطها بالـ UI
        public override string TableTitle
        {
            get => _tableTitle;
            set {_tableTitle = value; lblStationName.Text = value; Invalidate();}
        }

        public override string TablePlayer
        {
            get => _tablePlayer;
            set { _tablePlayer = value; lblPlayerName.Text = value; Invalidate(); }
        }

        // تنفيذ StopTimer وStartTimer
        protected override void StopTimer() => timer1.Stop();
        protected override void StartTimer() => timer1.Start();
               
        // ══════════════════════════════════════
        // #region Button Events
        // ══════════════════════════════════════
        private void btnStartStop_Click(object sender, EventArgs e)
        {
            if (!_isRunning)
            {
                // 0 أول مرة فقط اطلب البيانات (لما العداد على)
                if (_seconds == 0)
                {
                    using var dlg = new frmRentDialog(_tablePlayer, _hourlyRate);
                    if (dlg.ShowDialog() != DialogResult.OK) return;
                    TablePlayer = dlg.PlayerName;
                    HourlyRate = dlg.HourlyRate;
                    _sessionDate = DateTime.Now;
                }
                _isRunning = true;
                btnStartStop.BackColor = Color.FromArgb(0, 74, 28);
                btnStartStop.Image = Resources.stop1_32;
                btnStartStop.ForeColor = Color.White;
                btnStartStop.Text = "إيقاف";
                timer1.Start();
                lblStationName.Text = GameType;
            }
            else
            {
                if (_seconds == 0) return;
                timer1.Stop();
                _isRunning = false;

                decimal fees = CalculateFees(); // من الكلاس الأساسي
                ShowSessionSummary(SecondsToText(_seconds), fees);

                // إطلاق الحدث — مع GameType
                RaiseOnSessionComplete(new SessionCompletedEventArgs(
                    SecondsToText(_seconds), _seconds,
                    _hourlyRate, fees,
                    _tablePlayer, _tableTitle,
                    GameType,
                    _sessionDate));

                ResetStation();
            }
            UpdateStationColor();
        }
        protected override void ResetStation()
        {
            _seconds = 0;
            _isRunning = false;
            lblTime.Text = "00:00:00";
            //lblName.Text = _tablePlayer;
            //gb8Pool.Text = _tableTitle;
            btnStartStop.BackColor = SystemColors.ControlDark;
            btnStartStop.ForeColor = Color.FromArgb(0, 74, 28);
            btnStartStop.Image = Resources.start_B_32;
            btnStartStop.Text = "تشغيل";
            UpdateStationColor();
        }
        protected override void UpdateStationColor()
        {
            // Pool أخضر
            this.BackColor = _isRunning ? Color.FromArgb(20, 22, 120, 22) : SystemColors.Control;

            lblStationName.ForeColor = _isRunning ? Color.FromArgb(0, 74, 28) : SystemColors.ControlDark;

            lblPlayerName.ForeColor = _isRunning ? Color.FromArgb(0, 74, 28) : SystemColors.ControlDark;

            pictureBox2.Image = _isRunning ? Resources.pngwing_com__16_ : Resources.pngwing_com__6_;
        }

        // ══════════════════════════════════════
        // #region Timer
        // ══════════════════════════════════════
        private void timer1_Tick(object sender, EventArgs e)
        {
            OnTimerTick(); // استدعاء المنطق المشترك
            lblTime.Text = SecondsToText(_seconds);
        }

        protected override void UpdateTimeDisplay()
        {
            lblTime.Text = SecondsToText(_seconds);
        }

              
        // ✅ ForceStop — abstract في الأب
        public override void ForceStop()
        {
            if (_seconds == 0) return;
            //base.ForceStop();
            // نفس منطق btnStop_Click
            btnStartStop_Click(this, EventArgs.Empty);
        }


        // ══════════════════════════════════════
        // #region Print
        // ══════════════════════════════════════
        // 
        // ════════════════════════════════════════
        // GamesClubClient → ctrl8Pool.cs
        // ✅ لا يطبع — جهاز اللعبة
        // ════════════════════════════════════════

        // ✅ الخيار 1: لا تكتب شيئاً
        // OnPrintRequested الفارغة في ctrlBaseGame ستُنفَّذ تلقائياً
        // لا تحتاج override هنا

        // ✅ الخيار 2: override صريح للوضوح
        protected override void OnPrintRequested(string timeText, decimal fees)
        {
            // عمداً فارغة — Client لا يطبع
            // الطباعة تتم عند المسؤول
        }
    }
}