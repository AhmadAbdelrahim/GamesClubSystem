namespace GamesClub_PL
{
    partial class ucStationCard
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
            lblStationId = new Label();
            lblGameType = new Label();
            lblStatus = new Label();
            lblPlayer = new Label();
            lblTime = new Label();
            btnStop = new Button();
            btnLock = new Button();
            btnUnlock = new Button();
            btnMessage = new Button();
            SuspendLayout();
            // 
            // lblStationId
            // 
            lblStationId.AutoSize = true;
            lblStationId.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblStationId.ForeColor = SystemColors.Control;
            lblStationId.Location = new Point(17, 101);
            lblStationId.Name = "lblStationId";
            lblStationId.Size = new Size(69, 19);
            lblStationId.TabIndex = 0;
            lblStationId.Text = "StationId";
            // 
            // lblGameType
            // 
            lblGameType.AutoSize = true;
            lblGameType.ForeColor = Color.Gray;
            lblGameType.Location = new Point(17, 130);
            lblGameType.Name = "lblGameType";
            lblGameType.Size = new Size(87, 21);
            lblGameType.TabIndex = 0;
            lblGameType.Text = "Game Type";
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.ForeColor = Color.Gray;
            lblStatus.Location = new Point(17, 161);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(52, 21);
            lblStatus.TabIndex = 0;
            lblStatus.Text = "Status";
            // 
            // lblPlayer
            // 
            lblPlayer.AutoSize = true;
            lblPlayer.ForeColor = SystemColors.Control;
            lblPlayer.Location = new Point(17, 192);
            lblPlayer.Name = "lblPlayer";
            lblPlayer.Size = new Size(53, 21);
            lblPlayer.TabIndex = 0;
            lblPlayer.Text = "Player";
            // 
            // lblTime
            // 
            lblTime.AutoSize = true;
            lblTime.Font = new Font("Consolas", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTime.ForeColor = SystemColors.Control;
            lblTime.Location = new Point(91, 219);
            lblTime.Name = "lblTime";
            lblTime.Size = new Size(50, 22);
            lblTime.TabIndex = 0;
            lblTime.Text = "Time";
            // 
            // btnStop
            // 
            btnStop.BackColor = Color.Red;
            btnStop.ForeColor = SystemColors.Control;
            btnStop.Location = new Point(17, 260);
            btnStop.Name = "btnStop";
            btnStop.Size = new Size(96, 38);
            btnStop.TabIndex = 1;
            btnStop.Text = "Stop";
            btnStop.UseVisualStyleBackColor = false;
            btnStop.Click += btnStop_Click;
            // 
            // btnLock
            // 
            btnLock.BackColor = Color.DarkSlateGray;
            btnLock.ForeColor = SystemColors.Control;
            btnLock.Location = new Point(17, 313);
            btnLock.Name = "btnLock";
            btnLock.Size = new Size(96, 38);
            btnLock.TabIndex = 1;
            btnLock.Text = "Lock";
            btnLock.UseVisualStyleBackColor = false;
            btnLock.Click += btnLock_Click;
            // 
            // btnUnlock
            // 
            btnUnlock.BackColor = Color.DarkGreen;
            btnUnlock.ForeColor = SystemColors.Control;
            btnUnlock.Location = new Point(119, 313);
            btnUnlock.Name = "btnUnlock";
            btnUnlock.Size = new Size(96, 38);
            btnUnlock.TabIndex = 1;
            btnUnlock.Text = "Unlock";
            btnUnlock.UseVisualStyleBackColor = false;
            btnUnlock.Click += btnUnlock_Click;
            // 
            // btnMessage
            // 
            btnMessage.BackColor = Color.DarkGreen;
            btnMessage.ForeColor = SystemColors.Control;
            btnMessage.Location = new Point(119, 260);
            btnMessage.Name = "btnMessage";
            btnMessage.Size = new Size(96, 38);
            btnMessage.TabIndex = 1;
            btnMessage.Text = "Message";
            btnMessage.UseVisualStyleBackColor = false;
            btnMessage.Click += btnMessage_Click;
            // 
            // ucStationCard
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientInactiveCaption;
            Controls.Add(btnMessage);
            Controls.Add(btnUnlock);
            Controls.Add(btnLock);
            Controls.Add(btnStop);
            Controls.Add(lblTime);
            Controls.Add(lblPlayer);
            Controls.Add(lblStatus);
            Controls.Add(lblGameType);
            Controls.Add(lblStationId);
            Font = new Font("Segoe UI", 12F);
            Margin = new Padding(4);
            Name = "ucStationCard";
            Size = new Size(232, 361);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblStationId;
        private Label lblGameType;
        private Label lblStatus;
        private Label lblPlayer;
        private Label lblTime;
        private Button btnStop;
        private Button btnLock;
        private Button btnUnlock;
        private Button btnMessage;
    }
}
