namespace GamesClubClient
{
    partial class frmLockScreen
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
            lblMessage = new Label();
            lblTime = new Label();
            SuspendLayout();
            // 
            // lblMessage
            // 
            lblMessage.Dock = DockStyle.Fill;
            lblMessage.Font = new Font("Segoe UI", 24F);
            lblMessage.ForeColor = Color.White;
            lblMessage.Location = new Point(0, 0);
            lblMessage.Name = "lblMessage";
            lblMessage.Size = new Size(974, 674);
            lblMessage.TabIndex = 0;
            lblMessage.Text = "رسالة للمستخدم";
            lblMessage.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTime
            // 
            lblTime.Dock = DockStyle.Top;
            lblTime.Font = new Font("Segoe UI", 24F);
            lblTime.ForeColor = Color.OrangeRed;
            lblTime.Location = new Point(0, 0);
            lblTime.Name = "lblTime";
            lblTime.RightToLeft = RightToLeft.No;
            lblTime.Size = new Size(974, 45);
            lblTime.TabIndex = 0;
            lblTime.Text = "الوقت الحالي";
            lblTime.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // frmLockScreen
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(974, 674);
            Controls.Add(lblTime);
            Controls.Add(lblMessage);
            Font = new Font("Segoe UI", 12F);
            Margin = new Padding(4);
            Name = "frmLockScreen";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "قفل الشاشة";
            ResumeLayout(false);
        }

        #endregion

        private Label lblMessage;
        private Label lblTime;
    }
}