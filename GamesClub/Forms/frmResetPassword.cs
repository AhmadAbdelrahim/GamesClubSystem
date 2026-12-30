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
                MessageBox.Show("Invalid recovery code.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtbRecoveryCode.Clear();
                txtbRecoveryCode.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(username))
            {
                MessageBox.Show("Enter username.", "Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (newPass.Length < 8)
            {
                MessageBox.Show("Password must be 8+ characters.", "Weak Password", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (newPass != confirm)
            {
                MessageBox.Show("Passwords don't match.", "Mismatch", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool done = _usersBL.ResetPassword(username, newPass);

            if (done)
            {
                MessageBox.Show(
                                $"Password for '{username}' has been reset.\n" +
                                "Please log in with your new password.",
                                "Success", MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                MessageBox.Show($"Username '{username}' not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e) => Close();
    }
}
