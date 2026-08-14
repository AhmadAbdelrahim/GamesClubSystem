
using GamesClub.Properties;
using GamesClub.UserControls.Base;
using GamesClubShared.Session;
using GamesClubShared.Utilities;
using System.ComponentModel;
using System.Data;

namespace GamesClub
{
    // ════════════════════════════════════════════════════════
    // GamesClub → ctrl8Pool.cs
    //
    // يرث من ctrlBaseGame:
    //   ✅ كل الـ Fields (_seconds, _isRunning...)
    //   ✅ كل الـ Properties (TableTitle, HourlyRate...)
    //   ✅ كل الدوال (OnTimerTick, CalculateFees...)
    //   ✅ الحدث OnSessionComplete
    //
    // يُضيف هنا فقط:
    //   🎨 UI خاص بالبلياردو في Designer
    //   ⚙️ تنفيذ الدوال abstract
    //   🎮 منطق الأزرار
    // ════════════════════════════════════════════════════════

    [ToolboxItem(true)]
    //[DesignerCategory("UserControl")]
    public partial class uc8Pool : ucBaseDesign
    {
        // ══════════════════════════════════════
        // #region Constructor
        // ══════════════════════════════════════
        public uc8Pool()
        {
            InitializeComponent();

            if (!DesignMode)  // يتجنب التنفيذ أثناء التصميم
            {
                pictureBox2.Image = Resources.pngwing_com__6_;
                btnStartStop.Image = Resources.start_B_32;
            }
        }

        // ✅ تحديد نوع اللعبة — abstract في الأب
        public override string GameType => "بلياردو";

        // ✅ Override لربط الخاصية بـ Label خاص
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

                decimal fees = CalculateFees(); // ← من ctrlBaseGame
                ShowSessionSummary(SecondsToText(_seconds), fees); // ← من ctrlBaseGame

                // ✅ إنشاء الـ EventArgs وإطلاق الحدث
                RaiseOnSessionComplete(new SessionCompletedEventArgs(_tableTitle, _tablePlayer, GameType, _seconds, SecondsToText(_seconds), _hourlyRate, fees, _sessionDate));           // ← من ctrlBaseGame


                // ✅ أعد التهيئة قبل Print
                string savedTime = SecondsToText(_seconds);
                decimal savedFees = fees;

                ResetStation();

                OnPrintRequested(savedTime, savedFees);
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
            // طريقة اولى
            //if (_isRunning)
            //{
            //    gb8Pool.ForeColor = Color.LimeGreen;
            //    lblName.ForeColor = Color.LimeGreen;
            //    lblTime.ForeColor = Color.LimeGreen;
            //    this.BackColor    = Color.FromArgb(20, 0, 100, 0);
            //    pictureBox1.Image = Resources.pngwing_com__16_;
            //}
            //else
            //{
            //    gb8Pool.ForeColor = SystemColors.ControlDark;
            //    lblName.ForeColor = SystemColors.ControlDark;
            //    lblTime.ForeColor = SystemColors.ControlDark;
            //    this.BackColor    = SystemColors.Control;
            //    pictureBox1.Image = Resources.pngwing_com__16____Gray;
            //}


            // طريقة ثانية — أقل تكرار
            // Pool أخضر
            this.BackColor = _isRunning ? Color.FromArgb(20, 22, 120, 22) : SystemColors.Control;
            lblStationName.ForeColor = _isRunning ? Color.FromArgb(0, 74, 28) : SystemColors.ControlDark;
            lblPlayerName.ForeColor = _isRunning ? Color.FromArgb(0, 74, 28) : SystemColors.ControlDark;
            pictureBox2.Image = _isRunning ? Resources.pngwing_com__16_ : Resources.pngwing_com__6_;
        }

        // ══════════════════════════════════════
        // #region Timer
        // ══════════════════════════════════════
        // ✅ Timer يستدعي OnTimerTick المشتركة
        private void timer1_Tick(object sender, EventArgs e)
        {
            OnTimerTick(); //← استدعاء المنطق المشترك من ctrlBaseGame
            lblTime.Text = SecondsToText(_seconds);
        }

        //protected override void UpdateTimeDisplay()
        //{
        //    lblTime.Text = SecondsToText(_seconds);
        //}

        // ✅ ForceStop — abstract في الأب
        public override void ForceStop()
        {
            if (_seconds == 0) return;

            // base.ForceStop() يتولى كل شيء
            base.ForceStop();
            // UpdateStationColor بعد الإيقاف
            UpdateStationColor();

        }

        // ══════════════════════════════════════
        // #region Print
        // ══════════════════════════════════════             
        protected override void OnPrintRequested(string timeText, decimal fees)
        {
            string icon = GetGameIcon();

            var result = MessageBox.Show("Would you like to print a receipt?","Print Receipt", MessageBoxButtons.YesNo,MessageBoxIcon.Question);

            if (result != DialogResult.Yes) return;

            // ✅ clsGenericPrinter متاح هنا
            var dt = new DataTable();
            dt.Columns.Add("Game"); dt.Columns.Add("Table");
            dt.Columns.Add("Player"); dt.Columns.Add("Duration");
            dt.Columns.Add("Rate"); dt.Columns.Add("Total");
            dt.Columns.Add("Date");

            dt.Rows.Add(GameType, _tableTitle, _tablePlayer, timeText, $"{_hourlyRate:F2} EGP", $"{fees:F2} EGP", _sessionDate.ToString("dd/MM/yyyy HH:mm"));

            using var printer = new GenericPrinter(dt, $"{icon} {GameType} - {_tableTitle}")
            {
                HeaderBackColor = Color.DarkGreen,
                ShowPageNumbers = false,
                Footer = "Thanks for playing! See you again"
            };
            printer.PrintWithPreview();
        }
    }
}