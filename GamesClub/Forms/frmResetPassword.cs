using GamesClub_BeL.Entities;
using GamesClub_DataAL.Repositories;
using GamesClubShared.Interfaces.Repositories;
using GamesClubShared.Security;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace GamesClub
{
    public partial class frmResetPassword : Form
    {
        private readonly USERS_BL _usersBL;

        public frmResetPassword()
        {
            InitializeComponent();          

            IUsersRepository _userRepo = new USERS_DA();
            _usersBL = new USERS_BL(_userRepo);
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            string code = txtbRecoveryCode.Text.Trim();
            string username = txtbUsername.Text.Trim();
            string newPass = txtbNewPassword.Text;
            string confirm = txtbConfirm.Text;

            // ✅ تحقق من الكود السري أولاً
            if (!RecoveryCodeStore.Verify(code))
            {
                MessageBox.Show("كود الاستعادة غير صحيح.", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtbRecoveryCode.Clear();
                txtbRecoveryCode.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(username))
            {
                MessageBox.Show("اكتب اسم المستخدم.", "مطلوب", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (newPass.Length < 8)
            {
                MessageBox.Show("كلمة السر لازم تكون 8 حروف على الأقل.", "كلمة سر ضعيفة", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (newPass != confirm)
            {
                MessageBox.Show("كلمتا السر غير متطابقتين.", "عدم تطابق", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool done = _usersBL.ResetPassword(username, newPass);

            if (done)
            {
                MessageBox.Show(
                                $"تم تغيير كلمة سر '{username}'.\n" +
                                "سجل الدخول بكلمة السر الجديدة.",
                                "تم", MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                MessageBox.Show($"اسم المستخدم '{username}' غير موجود.", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e) => Close();

        private void chkShow_CheckedChanged(object sender, EventArgs e)
        {
            txtbRecoveryCode.UseSystemPasswordChar = !chkShow.Checked;
            txtbNewPassword.UseSystemPasswordChar = !chkShow.Checked;
            txtbConfirm.UseSystemPasswordChar = !chkShow.Checked;
        }
    }
}
