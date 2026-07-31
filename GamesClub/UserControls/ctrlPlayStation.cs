// الجزء الأول من الملف - إضافة ToolboxBitmap
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using GamesClubShared;
using GamesClub_PL.Properties;
using GamesClub_PL;


namespace GamesClub
{
    [ToolboxItem(true)]
    public partial class ctrlPlayStation : ctrlBaseDesign
    {
        // ══════════════════════════════════════
        // #region Constructor
        // ══════════════════════════════════════
        public ctrlPlayStation()
        {
            InitializeComponent();

            // تأكد من تهيئة الـ Controls قبل الوصول إليها
            if (pictureBox2 != null)
                pictureBox2.Image = Resources.PlayStation1_Gray;
            if (btnStartStop != null)
                btnStartStop.Image = Resources.start_B_32;

            //pictureBox2.Image = Resources.PlayStation1_Gray;
            //btnStartStop.Image = Resources.start_B_32;            
        }

        // تحديد نوع اللعبة
        public override string GameType => "بلاي ستيشن";

        // تجاوز الخصائص لربطها بالـ UI
        public override string TableTitle
        {
            get => _tableTitle;
            set {_tableTitle = value; lblStationName.Text = value; Invalidate();}
        }

        public override string TablePlayer
        {
            get => _tablePlayer;
            set { _tablePlayer = value; lblPlayerName.Text = value; Invalidate();}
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
                if (_seconds == 0)
                {
                    using var dlg = new frmRentDialog(_tablePlayer, _hourlyRate);
                    if (dlg.ShowDialog() != DialogResult.OK) return;
                    TablePlayer = dlg.PlayerName;
                    HourlyRate = dlg.HourlyRate;
                    _sessionDate = DateTime.Now;
                }
                _isRunning = true;
                btnStartStop.BackColor = Color.FromArgb(0, 120, 212);
                btnStartStop.ForeColor = Color.White;
                btnStartStop.Image = Resources.stop1_32;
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
            btnStartStop.BackColor = SystemColors.ControlDark;
            btnStartStop.ForeColor = Color.FromArgb(0, 20, 212);
            btnStartStop.Image = Resources.start_B_32;
            btnStartStop.Text = "تشغيل";
            UpdateStationColor();
        }
        protected override void UpdateStationColor()
        {
            // PlayStation أزرق
            this.BackColor = _isRunning ? Color.FromArgb(20, 0, 70, 173) : SystemColors.Control;
            
            lblStationName.ForeColor = _isRunning ? Color.FromArgb(0, 120, 212) : SystemColors.ControlDark;

            lblPlayerName.ForeColor = _isRunning ? Color.FromArgb(0, 120, 212) : SystemColors.ControlDark;

            pictureBox2.Image = _isRunning ? Resources.PlayStation1 : Resources.PlayStation1_Gray;
        }

        // ══════════════════════════════════════
        // #region Timer
        // ══════════════════════════════════════
        private void timer1_Tick(object sender, EventArgs e)
        {
            OnTimerTick();  // نفس المنطق المشترك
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

            var result = MessageBox.Show("Would you like to print a receipt?", "Print Receipt", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result != DialogResult.Yes) return;

            // ✅ clsGenericPrinter متاح هنا
            var dt = new DataTable();
            dt.Columns.Add("Game"); dt.Columns.Add("Table");
            dt.Columns.Add("Player"); dt.Columns.Add("Duration");
            dt.Columns.Add("Rate"); dt.Columns.Add("Total");
            dt.Columns.Add("Date");

            dt.Rows.Add(GameType, _tableTitle, _tablePlayer, timeText, $"{_hourlyRate:F2} EGP", $"{fees:F2} EGP", _sessionDate.ToString("dd/MM/yyyy HH:mm"));

            using var printer = new clsGenericPrinter(dt, $"{icon} {GameType} - {_tableTitle}")
            {
                HeaderBackColor = Color.DarkGreen,
                ShowPageNumbers = false,
                Footer = "Thanks for playing! See you again"
            };
            printer.PrintWithPreview();
        }
    }
}