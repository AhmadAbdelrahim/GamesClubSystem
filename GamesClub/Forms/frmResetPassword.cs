using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using GamesClubShared;

namespace GamesClub
{
    public partial class frmResetPassword : Form
    {
        private readonly DatabaseHelper _db = DatabaseHelper.Instance;

        // كود سري محفوظ في Settings — Admin يضبطه
        // Project → Properties → Settings → Add:
        // Name: RecoveryCode | Type: string | Value: POOL2024
        private static string RecoveryCode => Properties.Settings.Default.RecoveryCode;

        public frmResetPassword()
        {
            InitializeComponent();
            this.Text = "Reset Password";
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            string code = txtbRecoveryCode.Text.Trim();
            string username = txtbUsername.Text.Trim();
            string newPass = txtbNewPassword.Text;
            string confirm = txtbConfirm.Text;

            // ✅ تحقق من الكود السري أولاً
            if (code != RecoveryCode)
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

            if (newPass.Length < 6)
            {
                MessageBox.Show("Password must be 6+ characters.", "Weak Password", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (newPass != confirm)
            {
                MessageBox.Show("Passwords don't match.", "Mismatch", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool done = _db.ResetPassword(username, newPass);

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
