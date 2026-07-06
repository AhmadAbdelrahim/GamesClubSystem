
using GamesClubShared;

namespace GamesClub_PL
{
    public partial class frmLogin : Form
    {
        private readonly clsDatabaseHelper _db = clsDatabaseHelper.Instance;
        private int _attempts = 0;

        private string _user = "";
        private string _pass = "";

        public frmLogin()
        {
            InitializeComponent();
            _db.InitDatabase();
            _db.InitUsersDatabase();
            _db.InitQueueDatabase();

            // نسخ احتياطي تلقائي عند فتح البرنامج
            clsBackupManager.AutoBackupIfNeeded();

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
            if (_db.HasAnyUser()) return; // مستخدمين موجودين = عادي

            // أول تشغيل — افتح Setup
            using var setup = new frmFirstSetup();
            var result = setup.ShowDialog();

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
            string _user = txtbUsername.Text.Trim();
            string _pass = txtbPassword.Text.Trim();
            
            var userModel = _db.Login(_user, _pass);

            if (userModel == null)
            {
                _attempts++;
                lblError.Text = $"⚠️ اسم المستخدم أو كلمة السر غير صحيحة. محاولة {_attempts} من 3.";
                lblError.ForeColor = Color.Red;

                // قفل بعد 3 محاولات فاشلة
                if (_attempts >= 3)
                {
                    MessageBox.Show("⚠️ عدد محاولات تسجيل الدخول الفاشلة تجاوز الحد المسموح.\nسيتم إغلاق التطبيق.", "قفل أمني",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    Application.Exit();
                }

                txtbUsername.Focus();
                txtbPassword.Clear();

                //Array.Clear(_passChars, 0, _passChars.Length);  // مسح من الذاكرة

                return;
            }

            btnLogin.Enabled = true;
            chkShowPassword.Enabled = true;

            // حفظ المستخدم الحالي - دخول ناجح
            clsUserModel.SetCurrentUser(userModel);

            OpenMainScreen();
        }

        // افتح الفورم الرئيسي
        private void OpenMainScreen()
        {
            var main = new frmGamesClub();
            this.Hide();
            main.Show();
        }

        private void _showHidePassword()
        {
            // زر إظهار كلمة المرور
            chkShowPassword.CheckedChanged += (s, e) => txtbPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private bool _isEmptyUsernameAndPasswordTxtb()
        {
            _user = txtbUsername.Text.Trim();
            _pass = txtbPassword.Text;

            if (string.IsNullOrWhiteSpace(_user) || string.IsNullOrWhiteSpace(_pass))
            {
                btnLogin.Enabled = false;
                chkShowPassword.Enabled = false;
                lnkForgotPassword.Enabled = false;
                return false;
            }
            else
            {
                btnLogin.Enabled = true;
                chkShowPassword.Enabled = true;
                lnkForgotPassword.Enabled = true;
                return true;
            }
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
            _isEmptyUsernameAndPasswordTxtb();
        }

        private void txtbPassword_TextChanged(object sender, EventArgs e)
        {
            _isEmptyUsernameAndPasswordTxtb();
        }
    }
}