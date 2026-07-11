namespace GamesClub_PL
{
    partial class ucSettings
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtbClubName = new Sunny.UI.UITextBox();
            numHourlyRate = new ReaLTaiizor.Controls.HopeNumeric();
            numWarningMin = new ReaLTaiizor.Controls.HopeNumeric();
            txtbServerPort = new Sunny.UI.UITextBox();
            chkbAutoBackup = new Sunny.UI.UICheckBox();
            SuspendLayout();
            // 
            // txtbClubName
            // 
            txtbClubName.Font = new Font("Microsoft Sans Serif", 12F);
            txtbClubName.Location = new Point(175, 39);
            txtbClubName.Margin = new Padding(4, 5, 4, 5);
            txtbClubName.MinimumSize = new Size(1, 16);
            txtbClubName.Name = "txtbClubName";
            txtbClubName.Padding = new Padding(5);
            txtbClubName.ShowText = false;
            txtbClubName.Size = new Size(150, 29);
            txtbClubName.TabIndex = 0;
            txtbClubName.Text = "ClubName";
            txtbClubName.TextAlignment = ContentAlignment.MiddleLeft;
            txtbClubName.Watermark = "";
            // 
            // numHourlyRate
            // 
            numHourlyRate.BackColor = Color.White;
            numHourlyRate.BaseColor = Color.FromArgb(242, 246, 252);
            numHourlyRate.BorderColorA = Color.FromArgb(192, 196, 204);
            numHourlyRate.BorderColorB = Color.FromArgb(192, 196, 204);
            numHourlyRate.BorderHoverColorA = Color.FromArgb(64, 158, 255);
            numHourlyRate.ButtonTextColorA = Color.FromArgb(144, 147, 153);
            numHourlyRate.ButtonTextColorB = Color.FromArgb(144, 147, 153);
            numHourlyRate.EnterKey = true;
            numHourlyRate.Font = new Font("Segoe UI", 12F);
            numHourlyRate.ForeColor = Color.Black;
            numHourlyRate.HoverButtonTextColorA = Color.FromArgb(64, 158, 255);
            numHourlyRate.HoverButtonTextColorB = Color.FromArgb(64, 158, 255);
            numHourlyRate.Location = new Point(205, 123);
            numHourlyRate.MaxNum = 10F;
            numHourlyRate.MinNum = 0F;
            numHourlyRate.Name = "numHourlyRate";
            numHourlyRate.Precision = 0;
            numHourlyRate.Size = new Size(120, 32);
            numHourlyRate.Step = 1F;
            numHourlyRate.Style = ReaLTaiizor.Controls.HopeNumeric.NumericStyle.LeftRight;
            numHourlyRate.TabIndex = 7;
            numHourlyRate.Text = "hopeNumeric1";
            numHourlyRate.ValueNumber = 0F;
            // 
            // numWarningMin
            // 
            numWarningMin.BackColor = Color.White;
            numWarningMin.BaseColor = Color.FromArgb(242, 246, 252);
            numWarningMin.BorderColorA = Color.FromArgb(192, 196, 204);
            numWarningMin.BorderColorB = Color.FromArgb(192, 196, 204);
            numWarningMin.BorderHoverColorA = Color.FromArgb(64, 158, 255);
            numWarningMin.ButtonTextColorA = Color.FromArgb(144, 147, 153);
            numWarningMin.ButtonTextColorB = Color.FromArgb(144, 147, 153);
            numWarningMin.EnterKey = true;
            numWarningMin.Font = new Font("Segoe UI", 12F);
            numWarningMin.ForeColor = Color.Black;
            numWarningMin.HoverButtonTextColorA = Color.FromArgb(64, 158, 255);
            numWarningMin.HoverButtonTextColorB = Color.FromArgb(64, 158, 255);
            numWarningMin.Location = new Point(205, 198);
            numWarningMin.MaxNum = 10F;
            numWarningMin.MinNum = 0F;
            numWarningMin.Name = "numWarningMin";
            numWarningMin.Precision = 0;
            numWarningMin.Size = new Size(120, 32);
            numWarningMin.Step = 1F;
            numWarningMin.Style = ReaLTaiizor.Controls.HopeNumeric.NumericStyle.LeftRight;
            numWarningMin.TabIndex = 7;
            numWarningMin.Text = "hopeNumeric1";
            numWarningMin.ValueNumber = 0F;
            // 
            // txtbServerPort
            // 
            txtbServerPort.Font = new Font("Microsoft Sans Serif", 12F);
            txtbServerPort.Location = new Point(175, 384);
            txtbServerPort.Margin = new Padding(4, 5, 4, 5);
            txtbServerPort.MinimumSize = new Size(1, 16);
            txtbServerPort.Name = "txtbServerPort";
            txtbServerPort.Padding = new Padding(5);
            txtbServerPort.ShowText = false;
            txtbServerPort.Size = new Size(150, 29);
            txtbServerPort.TabIndex = 0;
            txtbServerPort.Text = "Server Port";
            txtbServerPort.TextAlignment = ContentAlignment.MiddleLeft;
            txtbServerPort.Watermark = "";
            // 
            // chkbAutoBackup
            // 
            chkbAutoBackup.Font = new Font("Microsoft Sans Serif", 12F);
            chkbAutoBackup.ForeColor = Color.FromArgb(48, 48, 48);
            chkbAutoBackup.Location = new Point(571, 328);
            chkbAutoBackup.MinimumSize = new Size(1, 1);
            chkbAutoBackup.Name = "chkbAutoBackup";
            chkbAutoBackup.Size = new Size(150, 29);
            chkbAutoBackup.TabIndex = 8;
            chkbAutoBackup.Text = "Auto Backup";
            // 
            // ucSettings
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(13, 17, 23);
            Controls.Add(chkbAutoBackup);
            Controls.Add(numWarningMin);
            Controls.Add(numHourlyRate);
            Controls.Add(txtbServerPort);
            Controls.Add(txtbClubName);
            Name = "ucSettings";
            RightToLeft = RightToLeft.Yes;
            Size = new Size(1089, 709);
            ResumeLayout(false);
        }

        #endregion

        private Sunny.UI.UITextBox txtbClubName;
        private ReaLTaiizor.Controls.HopeNumeric numHourlyRate;
        private ReaLTaiizor.Controls.HopeNumeric numWarningMin;
        private Sunny.UI.UITextBox txtbServerPort;
        private Sunny.UI.UICheckBox chkbAutoBackup;
    }
}
