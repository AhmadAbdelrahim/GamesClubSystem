namespace GamesClub_PL
{
    partial class frmResetPassword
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
            txtbRecoveryCode = new TextBox();
            txtbUsername = new TextBox();
            txtbNewPassword = new TextBox();
            txtbConfirm = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            btnReset = new Button();
            btnCancel = new Button();
            SuspendLayout();
            // 
            // txtbRecoveryCode
            // 
            txtbRecoveryCode.Location = new Point(179, 35);
            txtbRecoveryCode.Name = "txtbRecoveryCode";
            txtbRecoveryCode.Size = new Size(317, 29);
            txtbRecoveryCode.TabIndex = 0;
            // 
            // txtbUsername
            // 
            txtbUsername.Location = new Point(179, 70);
            txtbUsername.Name = "txtbUsername";
            txtbUsername.Size = new Size(317, 29);
            txtbUsername.TabIndex = 0;
            // 
            // txtbNewPassword
            // 
            txtbNewPassword.Location = new Point(179, 105);
            txtbNewPassword.Name = "txtbNewPassword";
            txtbNewPassword.Size = new Size(317, 29);
            txtbNewPassword.TabIndex = 0;
            // 
            // txtbConfirm
            // 
            txtbConfirm.Location = new Point(179, 140);
            txtbConfirm.Name = "txtbConfirm";
            txtbConfirm.Size = new Size(317, 29);
            txtbConfirm.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(59, 39);
            label1.Name = "label1";
            label1.Size = new Size(114, 21);
            label1.TabIndex = 1;
            label1.Text = "Recovery Code";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(92, 74);
            label2.Name = "label2";
            label2.Size = new Size(81, 21);
            label2.TabIndex = 1;
            label2.Text = "Username";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(61, 109);
            label3.Name = "label3";
            label3.Size = new Size(112, 21);
            label3.TabIndex = 1;
            label3.Text = "New Password";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(36, 144);
            label4.Name = "label4";
            label4.Size = new Size(137, 21);
            label4.TabIndex = 1;
            label4.Text = "Password Confirm";
            // 
            // btnReset
            // 
            btnReset.Location = new Point(261, 196);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(104, 47);
            btnReset.TabIndex = 2;
            btnReset.Text = "Reset";
            btnReset.UseVisualStyleBackColor = true;
            btnReset.Click += btnReset_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(392, 196);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(104, 47);
            btnCancel.TabIndex = 2;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // frmResetPassword
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(533, 274);
            Controls.Add(btnCancel);
            Controls.Add(btnReset);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtbConfirm);
            Controls.Add(txtbNewPassword);
            Controls.Add(txtbUsername);
            Controls.Add(txtbRecoveryCode);
            Font = new Font("Segoe UI", 12F);
            Margin = new Padding(4);
            Name = "frmResetPassword";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Reset Password";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtbRecoveryCode;
        private TextBox txtbUsername;
        private TextBox txtbNewPassword;
        private TextBox txtbConfirm;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Button btnReset;
        private Button btnCancel;
    }
}