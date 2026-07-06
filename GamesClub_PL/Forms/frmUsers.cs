using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using GamesClubShared;

namespace GamesClub_PL
{
    public partial class frmUsers : Form
    {
        private readonly clsDatabaseHelper _db = clsDatabaseHelper.Instance;

        public frmUsers()
        {
            InitializeComponent();

            // Admin فقط يقدر يفتح هذا الفورم
            if (!clsUserModel.Current.IsAdmin)
            {
                MessageBox.Show("Access Denied! Admins only.", "Unauthorized", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Load += (s, e) => Close();
                return;
            }
            clsUtilities.SetupGrid(dgvUsers);
            LoadUsers();
        }
     
        private void LoadUsers()
            => dgvUsers.DataSource = _db.GetAllUsers();

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string user = txtbUsername.Text.Trim();
            string pass = txtbPassword.Text;
            string role = cmbRole.SelectedItem?.ToString() ?? "Cashier";

            if (string.IsNullOrWhiteSpace(user) || string.IsNullOrWhiteSpace(pass))
            {
                MessageBox.Show("Fill all fields.", "Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (pass.Length < 6)
            {
                MessageBox.Show("Password must be at least 6 characters.", "Weak Password", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_db.AddUser(user, pass, role))
            {
                MessageBox.Show($"User '{user}' added as {role}.","Success", MessageBoxButtons.OK,MessageBoxIcon.Information);
                txtbUsername.Clear();
                txtbPassword.Clear();
                LoadUsers();
            }
            else
            {
                MessageBox.Show("Username already exists!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
            => Close();
    }
}