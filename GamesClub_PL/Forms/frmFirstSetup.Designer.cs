namespace GamesClub_PL
{
    partial class frmFirstSetup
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
            label1 = new Label();
            txtbUsername = new TextBox();
            btnCreate = new Button();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtbPassword = new TextBox();
            label5 = new Label();
            txtbConfirm = new TextBox();
            label6 = new Label();
            txtbClubName = new TextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(80, 24);
            label1.Name = "label1";
            label1.Size = new Size(360, 45);
            label1.TabIndex = 0;
            label1.Text = "مرحباً بك في نادي الألعاب";
            // 
            // txtbUsername
            // 
            txtbUsername.BackColor = Color.White;
            txtbUsername.Location = new Point(24, 136);
            txtbUsername.Name = "txtbUsername";
            txtbUsername.Size = new Size(363, 29);
            txtbUsername.TabIndex = 0;
            // 
            // btnCreate
            // 
            btnCreate.BackColor = Color.FromArgb(0, 120, 212);
            btnCreate.FlatAppearance.BorderSize = 0;
            btnCreate.FlatStyle = FlatStyle.Popup;
            btnCreate.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCreate.ForeColor = Color.White;
            btnCreate.Location = new Point(283, 349);
            btnCreate.Name = "btnCreate";
            btnCreate.Size = new Size(209, 42);
            btnCreate.TabIndex = 4;
            btnCreate.Text = "إنشاء حساب المسؤول";
            btnCreate.UseVisualStyleBackColor = false;
            btnCreate.Click += btnCreate_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(390, 140);
            label2.Name = "label2";
            label2.Size = new Size(102, 21);
            label2.TabIndex = 0;
            label2.Text = "اسم المستخدم";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(121, 82);
            label3.Name = "label3";
            label3.Size = new Size(279, 21);
            label3.TabIndex = 0;
            label3.Text = "قم بإنشاء حساب المسؤول الخاص بك للبدء";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(390, 184);
            label4.Name = "label4";
            label4.Size = new Size(72, 21);
            label4.TabIndex = 0;
            label4.Text = "كلمة السر";
            // 
            // txtbPassword
            // 
            txtbPassword.BackColor = Color.White;
            txtbPassword.Location = new Point(24, 180);
            txtbPassword.Name = "txtbPassword";
            txtbPassword.PasswordChar = '*';
            txtbPassword.Size = new Size(363, 29);
            txtbPassword.TabIndex = 1;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(390, 228);
            label5.Name = "label5";
            label5.Size = new Size(106, 21);
            label5.TabIndex = 0;
            label5.Text = "تأكيد كلمة السر";
            // 
            // txtbConfirm
            // 
            txtbConfirm.BackColor = Color.White;
            txtbConfirm.Location = new Point(24, 224);
            txtbConfirm.Name = "txtbConfirm";
            txtbConfirm.PasswordChar = '*';
            txtbConfirm.Size = new Size(363, 29);
            txtbConfirm.TabIndex = 2;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(390, 272);
            label6.Name = "label6";
            label6.Size = new Size(78, 21);
            label6.TabIndex = 0;
            label6.Text = "اسم النادي";
            // 
            // txtbClubName
            // 
            txtbClubName.BackColor = Color.White;
            txtbClubName.Location = new Point(24, 268);
            txtbClubName.Name = "txtbClubName";
            txtbClubName.PasswordChar = '*';
            txtbClubName.Size = new Size(363, 29);
            txtbClubName.TabIndex = 3;
            // 
            // frmFirstSetup
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(240, 242, 245);
            ClientSize = new Size(521, 432);
            Controls.Add(btnCreate);
            Controls.Add(txtbClubName);
            Controls.Add(txtbConfirm);
            Controls.Add(txtbPassword);
            Controls.Add(txtbUsername);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            MaximizeBox = false;
            Name = "frmFirstSetup";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "إنشاء حساب المسؤول";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtbUsername;
        private Button btnCreate;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtbPassword;
        private Label label5;
        private TextBox txtbConfirm;
        private Label label6;
        private TextBox txtbClubName;
    }
}