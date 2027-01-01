
namespace GamesClub
{
    partial class frmStationClient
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
            lblStationInfo = new Label();
            pnlHeader = new Panel();
            lblNetworkStatus = new Label();
            pnlGame = new Panel();
            timerStatus = new System.Windows.Forms.Timer(components);
            pnlHeader.SuspendLayout();
            SuspendLayout();
            // 
            // lblStationInfo
            // 
            lblStationInfo.AutoSize = true;
            lblStationInfo.ForeColor = Color.White;
            lblStationInfo.Location = new Point(12, 9);
            lblStationInfo.Name = "lblStationInfo";
            lblStationInfo.Size = new Size(102, 21);
            lblStationInfo.TabIndex = 0;
            lblStationInfo.Text = "lblStationInfo";
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(12, 68, 124);
            pnlHeader.Controls.Add(lblStationInfo);
            pnlHeader.Controls.Add(lblNetworkStatus);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(763, 40);
            pnlHeader.TabIndex = 1;
            // 
            // lblNetworkStatus
            // 
            lblNetworkStatus.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblNetworkStatus.AutoSize = true;
            lblNetworkStatus.ForeColor = Color.LimeGreen;
            lblNetworkStatus.Location = new Point(527, 9);
            lblNetworkStatus.Name = "lblNetworkStatus";
            lblNetworkStatus.Size = new Size(129, 21);
            lblNetworkStatus.TabIndex = 0;
            lblNetworkStatus.Text = "lblNetworkStatus";
            // 
            // pnlGame
            // 
            pnlGame.BackColor = Color.FromArgb(13, 17, 23);
            pnlGame.Dock = DockStyle.Fill;
            pnlGame.Location = new Point(0, 40);
            pnlGame.Name = "pnlGame";
            pnlGame.Size = new Size(763, 675);
            pnlGame.TabIndex = 2;
            // 
            // timerStatus
            // 
            timerStatus.Tick += timerStatus_Tick;
            // 
            // frmStationClient
            // 
            ClientSize = new Size(763, 715);
            Controls.Add(pnlGame);
            Controls.Add(pnlHeader);
            Font = new Font("Segoe UI", 12F);
            Name = "frmStationClient";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterScreen;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ResumeLayout(false);


        }

        private Label lblStationInfo;
        private Panel pnlHeader;

        #endregion

        private Label lblNetworkStatus;
        private Panel pnlGame;
        private System.Windows.Forms.Timer timerStatus;
    }
}