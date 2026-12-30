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
            _showHidePassword();
            AcceptButton = btnLogin;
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
                    DialogResult = DialogResult.Cancel;
                }

                txtbUsername.Focus();
                txtbPassword.Clear();
                return;
            }
            // 3. تسجيل الدخول (حفظ المستخدم في الجلسة)
            UserSession.Login(user);

            DialogResult = DialogResult.OK;
        }

        private void _showHidePassword()
        {
            // زر إظهار كلمة المرور
            chkShowPassword.CheckedChanged += (s, e) => txtbPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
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