
namespace GamesClub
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
            btnReset = new Sunny.UI.UIButton();
            btnCancel = new Sunny.UI.UIButton();
            chkShow = new CheckBox();
            SuspendLayout();
            // 
            // txtbRecoveryCode
            // 
            txtbRecoveryCode.Location = new Point(172, 34);
            txtbRecoveryCode.Name = "txtbRecoveryCode";
            txtbRecoveryCode.RightToLeft = RightToLeft.No;
            txtbRecoveryCode.Size = new Size(317, 29);
            txtbRecoveryCode.TabIndex = 0;
            txtbRecoveryCode.UseSystemPasswordChar = true;
            // 
            // txtbUsername
            // 
            txtbUsername.Location = new Point(172, 69);
            txtbUsername.Name = "txtbUsername";
            txtbUsername.RightToLeft = RightToLeft.Yes;
            txtbUsername.Size = new Size(317, 29);
            txtbUsername.TabIndex = 1;
            // 
            // txtbNewPassword
            // 
            txtbNewPassword.Location = new Point(172, 104);
            txtbNewPassword.Name = "txtbNewPassword";
            txtbNewPassword.RightToLeft = RightToLeft.Yes;
            txtbNewPassword.Size = new Size(317, 29);
            txtbNewPassword.TabIndex = 2;
            txtbNewPassword.UseSystemPasswordChar = true;
            // 
            // txtbConfirm
            // 
            txtbConfirm.Location = new Point(172, 139);
            txtbConfirm.Name = "txtbConfirm";
            txtbConfirm.RightToLeft = RightToLeft.Yes;
            txtbConfirm.Size = new Size(317, 29);
            txtbConfirm.TabIndex = 3;
            txtbConfirm.UseSystemPasswordChar = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(69, 38);
            label1.Name = "label1";
            label1.RightToLeft = RightToLeft.Yes;
            label1.Size = new Size(98, 21);
            label1.TabIndex = 1;
            label1.Text = "كود الإستعادة";
            label1.TextAlign = ContentAlignment.TopRight;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(65, 73);
            label2.Name = "label2";
            label2.Size = new Size(102, 21);
            label2.TabIndex = 1;
            label2.Text = "اسم المستخدم";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(44, 108);
            label3.Name = "label3";
            label3.RightToLeft = RightToLeft.Yes;
            label3.Size = new Size(123, 21);
            label3.TabIndex = 1;
            label3.Text = "كلمة السر الجديدة";
            label3.TextAlign = ContentAlignment.TopRight;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(61, 143);
            label4.Name = "label4";
            label4.RightToLeft = RightToLeft.Yes;
            label4.Size = new Size(106, 21);
            label4.TabIndex = 1;
            label4.Text = "تأكيد كلمة السر";
            label4.TextAlign = ContentAlignment.TopRight;
            // 
            // btnReset
            // 
            btnReset.Font = new Font("Microsoft Sans Serif", 12F);
            btnReset.Location = new Point(172, 225);
            btnReset.MinimumSize = new Size(1, 1);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(100, 35);
            btnReset.TabIndex = 4;
            btnReset.Text = "تغيير";
            btnReset.TipsFont = new Font("Microsoft Sans Serif", 9F);
            btnReset.Click += btnReset_Click;
            // 
            // btnCancel
            // 
            btnCancel.Font = new Font("Microsoft Sans Serif", 12F);
            btnCancel.Location = new Point(389, 225);
            btnCancel.MinimumSize = new Size(1, 1);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(100, 35);
            btnCancel.TabIndex = 5;
            btnCancel.Text = "إلغاء";
            btnCancel.TipsFont = new Font("Microsoft Sans Serif", 9F);
            btnCancel.Click += btnCancel_Click;
            // 
            // chkShow
            // 
            chkShow.AutoSize = true;
            chkShow.Location = new Point(422, 182);
            chkShow.Name = "chkShow";
            chkShow.RightToLeft = RightToLeft.No;
            chkShow.Size = new Size(65, 25);
            chkShow.TabIndex = 6;
            chkShow.Text = "إظهار";
            chkShow.UseVisualStyleBackColor = true;
            chkShow.CheckedChanged += chkShow_CheckedChanged;
            // 
            // frmResetPassword
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancel;
            ClientSize = new Size(533, 294);
            Controls.Add(chkShow);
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
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(4);
            MaximizeBox = false;
            Name = "frmResetPassword";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterParent;
            Text = "إستعادة كلمة السر";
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
        private Sunny.UI.UIButton btnReset;
        private Sunny.UI.UIButton btnCancel;
        private CheckBox chkShow;
    }
}