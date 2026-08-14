
namespace GamesClub
{
    partial class ucStationCard1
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
            flpStations = new FlowLayoutPanel();
            pnlHeader = new Panel();
            pnlStatus = new Panel();
            lblSubtype = new Label();
            lblTitle = new Label();
            pnlAvatar = new Panel();
            pnlBody = new Panel();
            lblPlayerLbl = new Label();
            label1 = new Label();
            pnlTimer = new Panel();
            label2 = new Label();
            lblTimer = new Label();
            pnlActions = new Panel();
            tableLayoutPanel1 = new TableLayoutPanel();
            flpStations.SuspendLayout();
            pnlHeader.SuspendLayout();
            pnlStatus.SuspendLayout();
            pnlBody.SuspendLayout();
            pnlTimer.SuspendLayout();
            pnlActions.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // lblStationId
            // 
            lblStationId.AutoSize = true;
            lblStationId.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblStationId.ForeColor = SystemColors.Control;
            lblStationId.Location = new Point(5, 34);
            lblStationId.Margin = new Padding(2, 0, 2, 0);
            lblStationId.Name = "lblStationId";
            lblStationId.Size = new Size(69, 19);
            lblStationId.TabIndex = 0;
            lblStationId.Text = "StationId";
            // 
            // lblGameType
            // 
            lblGameType.AutoSize = true;
            lblGameType.ForeColor = Color.Gray;
            lblGameType.Location = new Point(68, 58);
            lblGameType.Margin = new Padding(2, 0, 2, 0);
            lblGameType.Name = "lblGameType";
            lblGameType.Size = new Size(66, 15);
            lblGameType.TabIndex = 0;
            lblGameType.Text = "Game Type";
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.ForeColor = Color.Gray;
            lblStatus.Location = new Point(7, 3);
            lblStatus.Margin = new Padding(2, 0, 2, 0);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(39, 15);
            lblStatus.TabIndex = 0;
            lblStatus.Text = "Status";
            // 
            // lblPlayer
            // 
            lblPlayer.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPlayer.ForeColor = Color.FromArgb(226, 232, 240);
            lblPlayer.Location = new Point(12, 12);
            lblPlayer.Margin = new Padding(2, 0, 2, 0);
            lblPlayer.Name = "lblPlayer";
            lblPlayer.Size = new Size(110, 20);
            lblPlayer.TabIndex = 0;
            lblPlayer.Text = "اللاعب";
            lblPlayer.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblTime
            // 
            lblTime.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTime.ForeColor = Color.FromArgb(226, 232, 240);
            lblTime.Location = new Point(12, 38);
            lblTime.Margin = new Padding(2, 0, 2, 0);
            lblTime.Name = "lblTime";
            lblTime.Size = new Size(110, 20);
            lblTime.TabIndex = 0;
            lblTime.Text = "بدأ";
            lblTime.TextAlign = ContentAlignment.MiddleRight;
            // 
            // btnStop
            // 
            btnStop.BackColor = Color.Red;
            btnStop.Cursor = Cursors.Hand;
            btnStop.Dock = DockStyle.Fill;
            btnStop.FlatAppearance.MouseOverBackColor = Color.FromArgb(220, 38, 38);
            btnStop.FlatStyle = FlatStyle.Flat;
            btnStop.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnStop.ForeColor = SystemColors.Control;
            btnStop.Location = new Point(93, 3);
            btnStop.Name = "btnStop";
            btnStop.Size = new Size(84, 27);
            btnStop.TabIndex = 1;
            btnStop.Text = "إيقاف";
            btnStop.UseVisualStyleBackColor = false;
            btnStop.Click += btnStop_Click;
            // 
            // btnLock
            // 
            btnLock.BackColor = Color.FromArgb(30, 41, 59);
            btnLock.Dock = DockStyle.Fill;
            btnLock.FlatAppearance.BorderColor = Color.FromArgb(33, 38, 45);
            btnLock.FlatStyle = FlatStyle.Flat;
            btnLock.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLock.ForeColor = SystemColors.Control;
            btnLock.Location = new Point(93, 36);
            btnLock.Name = "btnLock";
            btnLock.Size = new Size(84, 27);
            btnLock.TabIndex = 1;
            btnLock.Text = "قفل";
            btnLock.UseVisualStyleBackColor = false;
            btnLock.Click += btnLock_Click;
            // 
            // btnUnlock
            // 
            btnUnlock.BackColor = Color.FromArgb(13, 43, 26);
            btnUnlock.Dock = DockStyle.Fill;
            btnUnlock.FlatAppearance.BorderColor = Color.FromArgb(22, 101, 52);
            btnUnlock.FlatStyle = FlatStyle.Flat;
            btnUnlock.ForeColor = Color.FromArgb(34, 197, 94);
            btnUnlock.Location = new Point(3, 36);
            btnUnlock.Name = "btnUnlock";
            btnUnlock.Size = new Size(84, 27);
            btnUnlock.TabIndex = 1;
            btnUnlock.Text = "فتح";
            btnUnlock.UseVisualStyleBackColor = false;
            btnUnlock.Click += btnUnlock_Click;
            // 
            // btnMessage
            // 
            btnMessage.BackColor = Color.FromArgb(30, 41, 59);
            btnMessage.Dock = DockStyle.Fill;
            btnMessage.FlatAppearance.BorderColor = Color.FromArgb(51, 65, 85);
            btnMessage.FlatAppearance.MouseOverBackColor = Color.FromArgb(38, 51, 71);
            btnMessage.FlatStyle = FlatStyle.Flat;
            btnMessage.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMessage.ForeColor = SystemColors.Control;
            btnMessage.Location = new Point(3, 3);
            btnMessage.Name = "btnMessage";
            btnMessage.Size = new Size(84, 27);
            btnMessage.TabIndex = 1;
            btnMessage.Text = "رسالة";
            btnMessage.UseVisualStyleBackColor = false;
            btnMessage.Click += btnMessage_Click;
            // 
            // flpStations
            // 
            flpStations.AutoScroll = true;
            flpStations.BackColor = Color.FromArgb(13, 17, 23);
            flpStations.Controls.Add(pnlHeader);
            flpStations.Controls.Add(pnlBody);
            flpStations.Controls.Add(pnlActions);
            flpStations.Dock = DockStyle.Fill;
            flpStations.FlowDirection = FlowDirection.RightToLeft;
            flpStations.Location = new Point(0, 0);
            flpStations.Name = "flpStations";
            flpStations.Padding = new Padding(12);
            flpStations.Size = new Size(220, 310);
            flpStations.TabIndex = 2;
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.Transparent;
            pnlHeader.Controls.Add(pnlStatus);
            pnlHeader.Controls.Add(lblStationId);
            pnlHeader.Controls.Add(lblSubtype);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(pnlAvatar);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(15, 15);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Padding = new Padding(12, 10, 12, 10);
            pnlHeader.Size = new Size(200, 58);
            pnlHeader.TabIndex = 2;
            // 
            // pnlStatus
            // 
            pnlStatus.BackColor = Color.Transparent;
            pnlStatus.Controls.Add(lblStatus);
            pnlStatus.Location = new Point(5, 11);
            pnlStatus.Name = "pnlStatus";
            pnlStatus.Size = new Size(60, 20);
            pnlStatus.TabIndex = 2;
            // 
            // lblSubtype
            // 
            lblSubtype.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSubtype.ForeColor = Color.FromArgb(148, 163, 184);
            lblSubtype.Location = new Point(40, 28);
            lblSubtype.Name = "lblSubtype";
            lblSubtype.Size = new Size(110, 15);
            lblSubtype.TabIndex = 1;
            lblSubtype.Text = "بلياردو";
            lblSubtype.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(40, 10);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(110, 18);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "Table 1";
            // 
            // pnlAvatar
            // 
            pnlAvatar.BackColor = Color.FromArgb(29, 78, 216);
            pnlAvatar.Dock = DockStyle.Right;
            pnlAvatar.Location = new Point(152, 10);
            pnlAvatar.Name = "pnlAvatar";
            pnlAvatar.Size = new Size(36, 38);
            pnlAvatar.TabIndex = 0;
            // 
            // pnlBody
            // 
            pnlBody.BackColor = Color.Transparent;
            pnlBody.Controls.Add(pnlTimer);
            pnlBody.Controls.Add(lblPlayer);
            pnlBody.Controls.Add(label1);
            pnlBody.Controls.Add(lblGameType);
            pnlBody.Controls.Add(lblPlayerLbl);
            pnlBody.Controls.Add(lblTime);
            pnlBody.Dock = DockStyle.Top;
            pnlBody.Location = new Point(15, 79);
            pnlBody.Name = "pnlBody";
            pnlBody.Padding = new Padding(12, 10, 12, 6);
            pnlBody.Size = new Size(200, 140);
            pnlBody.TabIndex = 3;
            // 
            // lblPlayerLbl
            // 
            lblPlayerLbl.ForeColor = Color.FromArgb(100, 116, 139);
            lblPlayerLbl.Location = new Point(126, 12);
            lblPlayerLbl.Margin = new Padding(2, 0, 2, 0);
            lblPlayerLbl.Name = "lblPlayerLbl";
            lblPlayerLbl.Size = new Size(60, 20);
            lblPlayerLbl.TabIndex = 0;
            lblPlayerLbl.Text = "اللاعب";
            lblPlayerLbl.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label1
            // 
            label1.ForeColor = Color.FromArgb(100, 116, 139);
            label1.Location = new Point(126, 38);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(60, 20);
            label1.TabIndex = 0;
            label1.Text = "بدأ";
            label1.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlTimer
            // 
            pnlTimer.Controls.Add(label2);
            pnlTimer.Controls.Add(lblTimer);
            pnlTimer.Dock = DockStyle.Bottom;
            pnlTimer.Location = new Point(12, 82);
            pnlTimer.Name = "pnlTimer";
            pnlTimer.Size = new Size(176, 52);
            pnlTimer.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.FromArgb(71, 85, 105);
            label2.Location = new Point(56, 0);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(58, 15);
            label2.TabIndex = 0;
            label2.Text = "مدة اللعب";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTimer
            // 
            lblTimer.AutoSize = true;
            lblTimer.Font = new Font("Courier New", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTimer.ForeColor = Color.FromArgb(34, 197, 94);
            lblTimer.Location = new Point(31, 23);
            lblTimer.Margin = new Padding(2, 0, 2, 0);
            lblTimer.Name = "lblTimer";
            lblTimer.Size = new Size(124, 27);
            lblTimer.TabIndex = 0;
            lblTimer.Text = "01:24:38";
            lblTimer.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlActions
            // 
            pnlActions.BackColor = Color.Transparent;
            pnlActions.Controls.Add(tableLayoutPanel1);
            pnlActions.Dock = DockStyle.Top;
            pnlActions.Location = new Point(15, 225);
            pnlActions.Name = "pnlActions";
            pnlActions.Padding = new Padding(10, 8, 10, 8);
            pnlActions.Size = new Size(200, 82);
            pnlActions.TabIndex = 4;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Controls.Add(btnMessage, 1, 0);
            tableLayoutPanel1.Controls.Add(btnStop, 0, 0);
            tableLayoutPanel1.Controls.Add(btnUnlock, 1, 1);
            tableLayoutPanel1.Controls.Add(btnLock, 0, 1);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(10, 8);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Size = new Size(180, 66);
            tableLayoutPanel1.TabIndex = 2;
            // 
            // ucStationCard1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            BackColor = Color.FromArgb(22, 27, 34);
            Controls.Add(flpStations);
            DoubleBuffered = true;
            Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ForeColor = Color.FromArgb(226, 232, 240);
            Margin = new Padding(8);
            Name = "ucStationCard1";
            RightToLeft = RightToLeft.Yes;
            Size = new Size(220, 310);
            flpStations.ResumeLayout(false);
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlStatus.ResumeLayout(false);
            pnlStatus.PerformLayout();
            pnlBody.ResumeLayout(false);
            pnlBody.PerformLayout();
            pnlTimer.ResumeLayout(false);
            pnlTimer.PerformLayout();
            pnlActions.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            ResumeLayout(false);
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
        private FlowLayoutPanel flpStations;
        private Panel pnlHeader;
        private Panel pnlAvatar;
        private Label lblTitle;
        private Panel pnlStatus;
        private Label lblSubtype;
        private Panel pnlBody;
        private Label label1;
        private Label lblPlayerLbl;
        private Panel pnlTimer;
        private Label label2;
        private Label lblTimer;
        private Panel pnlActions;
        private TableLayoutPanel tableLayoutPanel1;
    }
}
