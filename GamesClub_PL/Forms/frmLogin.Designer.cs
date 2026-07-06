namespace GamesClub_PL
{
    partial class frmLogin
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtbUsername = new TextBox();
            txtbPassword = new TextBox();
            lblError = new Label();
            btnLogin = new Button();
            label1 = new Label();
            lnkForgotPassword = new LinkLabel();
            chkShowPassword = new CheckBox();
            lblUsernameError = new Label();
            lblPasswordError = new Label();
            label2 = new Label();
            label3 = new Label();
            SuspendLayout();
            // 
            // txtbUsername
            // 
            txtbUsername.BackColor = Color.White;
            txtbUsername.Location = new Point(87, 223);
            txtbUsername.Name = "txtbUsername";
            txtbUsername.PlaceholderText = "اسم المستخدم";
            txtbUsername.Size = new Size(298, 29);
            txtbUsername.TabIndex = 0;
            txtbUsername.TextChanged += txtbUsername_TextChanged;
            // 
            // txtbPassword
            // 
            txtbPassword.BackColor = Color.White;
            txtbPassword.Location = new Point(87, 290);
            txtbPassword.Name = "txtbPassword";
            txtbPassword.PlaceholderText = "كلمة السر";
            txtbPassword.Size = new Size(298, 29);
            txtbPassword.TabIndex = 1;
            txtbPassword.UseSystemPasswordChar = true;
            txtbPassword.TextChanged += txtbPassword_TextChanged;
            // 
            // lblError
            // 
            lblError.AutoSize = true;
            lblError.Font = new Font("Segoe UI", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblError.ForeColor = Color.Red;
            lblError.Location = new Point(114, 352);
            lblError.Name = "lblError";
            lblError.RightToLeft = RightToLeft.Yes;
            lblError.Size = new Size(0, 13);
            lblError.TabIndex = 7;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.FromArgb(0, 120, 212);
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(275, 400);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(110, 42);
            btnLogin.TabIndex = 4;
            btnLogin.Text = "تسجيل الدخول";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ControlText;
            label1.Location = new Point(75, 69);
            label1.Name = "label1";
            label1.Size = new Size(323, 45);
            label1.TabIndex = 8;
            label1.Text = "نظام إدارة نادي الألعاب";
            // 
            // lnkForgotPassword
            // 
            lnkForgotPassword.AutoSize = true;
            lnkForgotPassword.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lnkForgotPassword.Location = new Point(281, 322);
            lnkForgotPassword.Name = "lnkForgotPassword";
            lnkForgotPassword.Size = new Size(105, 19);
            lnkForgotPassword.TabIndex = 6;
            lnkForgotPassword.TabStop = true;
            lnkForgotPassword.Text = "نسيت كلمة السر";
            lnkForgotPassword.LinkClicked += lnkForgotPassword_LinkClicked;
            // 
            // chkShowPassword
            // 
            chkShowPassword.AutoSize = true;
            chkShowPassword.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            chkShowPassword.Location = new Point(86, 321);
            chkShowPassword.Name = "chkShowPassword";
            chkShowPassword.Size = new Size(122, 23);
            chkShowPassword.TabIndex = 3;
            chkShowPassword.Text = "إظهار كلمة السر";
            chkShowPassword.UseVisualStyleBackColor = true;
            // 
            // lblUsernameError
            // 
            lblUsernameError.AutoSize = true;
            lblUsernameError.Font = new Font("Segoe UI", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblUsernameError.ForeColor = Color.Red;
            lblUsernameError.Location = new Point(54, 210);
            lblUsernameError.Name = "lblUsernameError";
            lblUsernameError.RightToLeft = RightToLeft.Yes;
            lblUsernameError.Size = new Size(0, 13);
            lblUsernameError.TabIndex = 9;
            // 
            // lblPasswordError
            // 
            lblPasswordError.AutoSize = true;
            lblPasswordError.Font = new Font("Segoe UI", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPasswordError.ForeColor = Color.Red;
            lblPasswordError.Location = new Point(54, 277);
            lblPasswordError.Name = "lblPasswordError";
            lblPasswordError.RightToLeft = RightToLeft.Yes;
            lblPasswordError.Size = new Size(0, 13);
            lblPasswordError.TabIndex = 10;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ControlText;
            label2.Location = new Point(159, 163);
            label2.Name = "label2";
            label2.Size = new Size(155, 32);
            label2.TabIndex = 8;
            label2.Text = "تسجيل الدخول";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.ControlText;
            label3.Location = new Point(17, 27);
            label3.Name = "label3";
            label3.Size = new Size(438, 37);
            label3.TabIndex = 8;
            label3.Text = "GamesClub Management System";
            // 
            // frmLogin
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(240, 242, 245);
            ClientSize = new Size(473, 483);
            Controls.Add(lblPasswordError);
            Controls.Add(lblUsernameError);
            Controls.Add(chkShowPassword);
            Controls.Add(lnkForgotPassword);
            Controls.Add(label2);
            Controls.Add(label3);
            Controls.Add(label1);
            Controls.Add(btnLogin);
            Controls.Add(lblError);
            Controls.Add(txtbPassword);
            Controls.Add(txtbUsername);
            Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(4);
            MaximizeBox = false;
            Name = "frmLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "تسجيل الدخول - نظام نادي ألعاب";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtbUsername;
        private TextBox txtbPassword;
        private Label lblError;
        private Button btnLogin;
        private Label label1;
        private LinkLabel lnkForgotPassword;
        private CheckBox chkShowPassword;
        private Label lblUsernameError;
        private Label lblPasswordError;
        private Label label2;
        private Label label3;
    }
}