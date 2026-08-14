using GamesClub_DataAL.Repositories;
using GamesClubShared.Session;
using GamesClubShared.Utilities;

namespace GamesClub
{
    public partial class frmLogin : Form
    {
        private readonly USERS_DA _usersDa = new USERS_DA();

        private int _attempts = 0;

        public frmLogin()
        {
            InitializeComponent();

            // تهيئة الجداول (إذا لزم الأمر) - يمكن نقلها إلى نقطة بدء التشغيل الرئيسية
            _usersDa.InitUsersDatabase();

            // نسخ احتياطي تلقائي عند فتح البرنامج
            BackupManager.AutoBackupIfNeeded();
 
            // أول تشغيل؟ — افتح Setup أولاً
            CheckFirstRun();

            btnLogin.Enabled = false;
            chkShowPassword.Enabled = false;
            lnkForgotPassword.Enabled = false;

            _showHidePassword();
        }

        // ══════════════════════════════
        // First Run Check
        // ══════════════════════════════
        private void CheckFirstRun()
        {
            if (_usersDa.HasAnyUser()) return; // مستخدمين موجودين = عادي

            // أول تشغيل — افتح Setup
            using var setup = new frmFirstSetup();
            setup.ShowDialog();

            // لو أغلق بدون إنشاء حساب → Application.Exit في OnFormClosing
        }

        // ══════════════════════════════
        // Forgot Password
        // ══════════════════════════════
        private void lnkForgotPassword_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            using var frm = new frmResetPassword();
            frm.ShowDialog();
        }

        // ══════════════════════════════
        // Buttons
        // ══════════════════════════════
        private async void btnLogin_Click(object sender, EventArgs e)
        {
            AttemptLogin();
        }

        private void AttemptLogin()
        {           
            string username = txtbUsername.Text.Trim();
            string password = txtbPassword.Text;

            // 1. التحقق من الحقول الفارغة
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                lblError.Text = "⚠️ يرجى إدخال اسم المستخدم وكلمة المرور.";
                lblError.ForeColor = Color.Red;

                btnLogin.Enabled = false;
                chkShowPassword.Enabled = false;
                lnkForgotPassword.Enabled = false;

                return;
            }            

            // 2. محاولة تسجيل الدخول عبر USERS_DA
            var user = _usersDa.Login(username, password);

            if (user == null)
            {
                _attempts++;
                lblError.Text = $"⚠️ اسم المستخدم أو كلمة السر غير صحيحة. محاولة {_attempts} من 3.";
                lblError.ForeColor = Color.Red;

                if (_attempts >= 3)
                {
                    MessageBox.Show("⚠️ عدد محاولات تسجيل الدخول الفاشلة تجاوز الحد المسموح.\nسيتم إغلاق التطبيق.", "قفل أمني",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Application.Exit();
                }

                txtbUsername.Focus();
                txtbPassword.Clear();
                return;
            }
            // 3. تسجيل الدخول (حفظ المستخدم في الجلسة)
            UserSession.Login(user);

            // 4. فتح النافذة الرئيسية
            OpenMainScreen();
        }

        // افتح الفورم الرئيسي
        private void OpenMainScreen()
        {
            // ملاحظة: حسب التصميم، إما
            // frmDashboard أو frmGamesClub
            var main = new frmDashboard(); // أو new frmGamesClub()
            this.Hide();
            main.Show();
        }

        private void _showHidePassword()
        {
            // زر إظهار كلمة المرور
            chkShowPassword.CheckedChanged += (s, e) => txtbPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            // If user closes Login manually, exit application completely
            if (e.CloseReason == CloseReason.UserClosing)
            {
                Application.Exit();
            }

            base.OnFormClosing(e);
        }

        private void txtbUsername_TextChanged(object sender, EventArgs e)
        {
            //_isEmptyUsernameAndPasswordTxtb();
        }

        private void txtbPassword_TextChanged(object sender, EventArgs e)
        {
            //_isEmptyUsernameAndPasswordTxtb();
        }
    }
}