
namespace GamesClub
{
    public partial class frmLockScreen : Form
    {
        public frmLockScreen(string message = "")
        {
            InitializeComponent();
            _userScreenSettings(message);            
        }

        private void _userScreenSettings(string message)
        {
            // ✅ تغطي الشاشة بالكامل
            this.FormBorderStyle = FormBorderStyle.None;
            this.WindowState = FormWindowState.Maximized;
            this.TopMost = true;
            this.BackColor = Color.FromArgb(10, 20, 40);

            lblMessage.Text = string.IsNullOrEmpty(message) ? "⏰ انتهت الجلسة\n\nPlease pay at the counter" : message;

            // ✅ اعرض التوقيت الحالي
            var timer = new System.Windows.Forms.Timer { Interval = 1000 };
            timer.Tick += (s, e) => lblTime.Text = DateTime.Now.ToString("hh:mm:ss tt");
            timer.Start();


            this.Bounds = Screen.PrimaryScreen.Bounds;
            this.ShowInTaskbar = false;
            this.Resize += (s, e) =>
            {
                if (this.WindowState == FormWindowState.Minimized)
                    this.WindowState = FormWindowState.Maximized;
            };
        }

        // ✅ منع الإغلاق بـ Alt+F4
        public bool AllowClose { get; set; }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (!AllowClose && e.CloseReason == CloseReason.UserClosing)
                e.Cancel = true;
            base.OnFormClosing(e);
        }
        // ✅ الإغلاق فقط بأمر من المسؤول
    }
    
}
