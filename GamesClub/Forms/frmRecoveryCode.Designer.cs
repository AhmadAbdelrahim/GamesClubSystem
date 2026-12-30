namespace GamesClub
{
    partial class frmRecoveryCode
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
            components = new System.ComponentModel.Container();
            lblTitle = new Sunny.UI.UILabel();
            txtbCode = new Sunny.UI.UITextBox();
            btnCopy = new Sunny.UI.UIButton();
            chkbSaveCode = new Sunny.UI.UICheckBox();
            btnOk = new Sunny.UI.UIButton();
            lblWarning = new Sunny.UI.UILabel();
            timerBlink = new System.Windows.Forms.Timer(components);
            lblStep1 = new Sunny.UI.UILabel();
            lblStep2 = new Sunny.UI.UILabel();
            lblStep3 = new Sunny.UI.UILabel();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.FromArgb(48, 48, 48);
            lblTitle.Location = new Point(80, 72);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(425, 19);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "انسخ الكود واحفظه في ملف (txt) للرجوع اليه في حالة فقدان كلمة السر";
            // 
            // txtbCode
            // 
            txtbCode.Font = new Font("Consolas", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtbCode.Location = new Point(195, 111);
            txtbCode.Margin = new Padding(4, 5, 4, 5);
            txtbCode.MinimumSize = new Size(1, 16);
            txtbCode.Name = "txtbCode";
            txtbCode.Padding = new Padding(5);
            txtbCode.ReadOnly = true;
            txtbCode.RightToLeft = RightToLeft.No;
            txtbCode.ShowText = false;
            txtbCode.Size = new Size(306, 29);
            txtbCode.TabIndex = 1;
            txtbCode.TabStop = false;
            txtbCode.TextAlignment = ContentAlignment.MiddleCenter;
            txtbCode.Watermark = "";
            // 
            // btnCopy
            // 
            btnCopy.Font = new Font("Microsoft Sans Serif", 12F);
            btnCopy.Location = new Point(85, 111);
            btnCopy.MinimumSize = new Size(1, 1);
            btnCopy.Name = "btnCopy";
            btnCopy.Size = new Size(90, 29);
            btnCopy.TabIndex = 0;
            btnCopy.Text = "نسخ";
            btnCopy.TipsFont = new Font("Microsoft Sans Serif", 9F);
            // 
            // chkbSaveCode
            // 
            chkbSaveCode.AutoSize = true;
            chkbSaveCode.Font = new Font("Microsoft Sans Serif", 12F);
            chkbSaveCode.ForeColor = Color.FromArgb(48, 48, 48);
            chkbSaveCode.Location = new Point(410, 157);
            chkbSaveCode.MinimumSize = new Size(1, 1);
            chkbSaveCode.Name = "chkbSaveCode";
            chkbSaveCode.RightToLeft = RightToLeft.Yes;
            chkbSaveCode.Size = new Size(94, 25);
            chkbSaveCode.TabIndex = 3;
            chkbSaveCode.Text = "حفظت الكود";
            // 
            // btnOk
            // 
            btnOk.DialogResult = DialogResult.OK;
            btnOk.Enabled = false;
            btnOk.Font = new Font("Microsoft Sans Serif", 12F);
            btnOk.Location = new Point(230, 214);
            btnOk.MinimumSize = new Size(1, 1);
            btnOk.Name = "btnOk";
            btnOk.Size = new Size(90, 35);
            btnOk.TabIndex = 2;
            btnOk.Text = "موافق";
            btnOk.TipsFont = new Font("Microsoft Sans Serif", 9F);
            // 
            // lblWarning
            // 
            lblWarning.AutoSize = true;
            lblWarning.Font = new Font("Segoe UI", 20F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblWarning.ForeColor = Color.FromArgb(220, 38, 38);
            lblWarning.Location = new Point(74, 28);
            lblWarning.Name = "lblWarning";
            lblWarning.Size = new Size(54, 37);
            lblWarning.TabIndex = 0;
            lblWarning.Text = "⚠";
            // 
            // timerBlink
            // 
            timerBlink.Enabled = true;
            timerBlink.Interval = 500;
            // 
            // lblStep1
            // 
            lblStep1.AutoSize = true;
            lblStep1.Font = new Font("Segoe UI", 13F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblStep1.ForeColor = Color.FromArgb(220, 38, 38);
            lblStep1.Location = new Point(51, 115);
            lblStep1.Name = "lblStep1";
            lblStep1.Size = new Size(28, 25);
            lblStep1.TabIndex = 0;
            lblStep1.Text = "①";
            // 
            // lblStep2
            // 
            lblStep2.AutoSize = true;
            lblStep2.Font = new Font("Segoe UI", 13F);
            lblStep2.ForeColor = Color.FromArgb(220, 38, 38);
            lblStep2.Location = new Point(376, 157);
            lblStep2.Name = "lblStep2";
            lblStep2.Size = new Size(28, 25);
            lblStep2.TabIndex = 0;
            lblStep2.Text = "②";
            // 
            // lblStep3
            // 
            lblStep3.AutoSize = true;
            lblStep3.Font = new Font("Segoe UI", 13F);
            lblStep3.ForeColor = Color.FromArgb(220, 38, 38);
            lblStep3.Location = new Point(196, 224);
            lblStep3.Name = "lblStep3";
            lblStep3.Size = new Size(28, 25);
            lblStep3.TabIndex = 0;
            lblStep3.Text = "③";
            // 
            // frmRecoveryCode
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(550, 305);
            ControlBox = false;
            Controls.Add(chkbSaveCode);
            Controls.Add(btnOk);
            Controls.Add(btnCopy);
            Controls.Add(txtbCode);
            Controls.Add(lblWarning);
            Controls.Add(lblStep3);
            Controls.Add(lblStep2);
            Controls.Add(lblStep1);
            Controls.Add(lblTitle);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmRecoveryCode";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "كود الاستعادة (مفتاح إحتياط)";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Sunny.UI.UILabel lblTitle;
        private Sunny.UI.UITextBox txtbCode;
        private Sunny.UI.UIButton btnCopy;
        private Sunny.UI.UICheckBox chkbSaveCode;
        private Sunny.UI.UIButton btnOk;
        private Sunny.UI.UILabel lblWarning;
        private System.Windows.Forms.Timer timerBlink;
        private Sunny.UI.UILabel lblStep1;
        private Sunny.UI.UILabel lblStep2;
        private Sunny.UI.UILabel lblStep3;
    }
}