
using GamesClubShared;

namespace GamesClub_PL
{
    public partial class frmGamesClub : Form
    {
        // Singleton — instance واحدة فقط
        private readonly clsDatabaseHelper _db = clsDatabaseHelper.Instance;

        public frmGamesClub()
        {
            InitializeComponent();

            // اعرض اسم المستخدم الحالي
            lblCurrentUser.Text = $"👤 {clsUserModel.Current?.Username} ({clsUserModel.Current?.Role})";

            // أخفِ أزرار الإدارة للـ Cashier
            btnUsers.Enabled = clsUserModel.Current?.IsAdmin ?? false;


            // اشترك في حدث كل الكنترولز — Pool
            SubscribeToControl(ctrl8Pool1);

            // اشترك في حدث كنترولز PS
            SubscribeToControl(ctrlPlayStation1);
            SubscribeToControl(ctrlPlayStation2);
            SubscribeToControl(ctrlPlayStation3);

        }

        // دالة واحدة للاشتراك في أي كنترول
        private void SubscribeToControl(ctrlBaseGame ctrl)
        {
            ctrl.OnSessionComplete += OnAnySessionComplete;
        }

        // حدث واحد يستقبل كل الألعاب
        private void OnAnySessionComplete(object sender, SessionCompletedEventArgs e)
        {
            bool saved = _db.SaveSession(e);
            if (!saved)
                MessageBox.Show($"Session data could not be saved!\n" +
                    $"Game: {e.GameType} — {e.TableTitle}", "Warning",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
        }

        //  عرض التقارير
        private void btnReport_Click(object sender, EventArgs e)
        {
            using frmReports frm = new frmReports();
            frm.ShowDialog();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _db.Dispose(); // تنظيف عند إغلاق التطبيق
            base.OnFormClosed(e);
        }

        private void btnViewDB_Click(object sender, EventArgs e)
        {
            using frmViewDB frmViewDB = new frmViewDB();
            frmViewDB.ShowDialog();
        }

        private void btnQueue_Click(object sender, EventArgs e)
        {
            using frmWaitingQueue frm = new frmWaitingQueue();
            frm.ShowDialog();
        }

        private void btnUsers_Click(object sender, EventArgs e)
        {
            using frmUsers frm = new frmUsers();
            frm.ShowDialog();
        }

        private void btnBackup_Click(object sender, EventArgs e)
             => clsBackupManager.BackupNow();

        private void btnLogout_Click(object sender, EventArgs e)
        {
            var confirm = MessageBox.Show("Log out and return to login screen?", "Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            clsUserModel.Logout();
            var login = new frmLogin();
            login.Show();
            this.Close();
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            lblCurrentTime.Text = DateTime.Now.ToString("hh:mm:ss tt");
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            // ✅ فتح Dashboard كـ نافذة منفصلة غير Modal
            var dashboard = new frmDashboard();
            dashboard.Show(); // مش ShowDialog — تبقى مفتوحة مع الفورم الرئيسي
        }
    }
}