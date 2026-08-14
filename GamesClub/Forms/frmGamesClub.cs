using GamesClub.UserControls.Base;
using GamesClub_BeL.Entities;
using GamesClub_DataAL.Repositories;
using GamesClubShared.Interfaces.Repositories;
using GamesClubShared.Session;
using GamesClubShared.Utilities;

namespace GamesClub
{
    public partial class frmGamesClub : Form
    {
        private readonly SESSIONS_BL _sessionsBL;

        public frmGamesClub()
        {            
            InitializeComponent();

            // ★ إنشاء التبعيات (Composition Root)
            ISessionRepository sessionRepo = new SESSIONS_DA();
            _sessionsBL = new SESSIONS_BL(sessionRepo);

            // ★ استخدم UserSession بدلاً من UserModel.Current
            var currentUser = UserSession.CurrentUser;
            // اعرض اسم المستخدم الحالي
            lblCurrentUser.Text = $"👤{currentUser?.Username} ({currentUser?.Role})";

            // أخفِ أزرار الإدارة للـ Cashier
            btnUsers.Enabled = currentUser?.IsAdmin ?? false;

            // اشترك في حدث كل الكنترولز — Pool
            SubscribeToControl(uc8Pool1);

            // اشترك في حدث كنترولز PS
            SubscribeToControl(ucPlayStation1);
            SubscribeToControl(ucPlayStation2);
            SubscribeToControl(ucPlayStation3);

        }

        // دالة واحدة للاشتراك في أي كنترول
        private void SubscribeToControl(ucBaseGame ctrl)
        {
            ctrl.OnSessionComplete += OnAnySessionComplete;
        }

        // حدث واحد يستقبل كل الألعاب
        private void OnAnySessionComplete(object sender, SessionCompletedEventArgs e)
        {
            bool saved = _sessionsBL.SaveSession(e);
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
            // ★ إنشاء التبعيات لـ frmUsers (Composition Root)
            IUsersRepository userRepo = new USERS_DA();
            USERS_BL usersBL = new USERS_BL(userRepo);

            using frmUsers frm = new frmUsers(usersBL);
            frm.ShowDialog();
        }

        private void btnBackup_Click(object sender, EventArgs e)
             => BackupManager.BackupNow();

        private void btnLogout_Click(object sender, EventArgs e)
        {
            var confirm = MessageBox.Show("Log out and return to login screen?", "Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            UserSession.Logout();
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