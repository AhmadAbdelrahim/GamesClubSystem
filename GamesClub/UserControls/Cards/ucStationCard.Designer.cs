
namespace GamesClub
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
            pnlCard = new Sunny.UI.UIPanel();
            uiLine2 = new Sunny.UI.UILine();
            uiLine1 = new Sunny.UI.UILine();
            pnlButtons = new Sunny.UI.UIPanel();
            tableLayoutPanel2 = new TableLayoutPanel();
            btnUnlock = new Sunny.UI.UIButton();
            btnLock = new Sunny.UI.UIButton();
            btnMessage = new Sunny.UI.UIButton();
            btnStop = new Sunny.UI.UIButton();
            uiGroupBox_Timer = new Sunny.UI.UIGroupBox();
            lblTime = new Sunny.UI.UILabel();
            uiGroupBox_Info = new Sunny.UI.UIGroupBox();
            tableLayoutPanel1 = new TableLayoutPanel();
            lblStart = new Sunny.UI.UILabel();
            lblGameTypeLbl = new Sunny.UI.UILabel();
            lblPlayerLbl = new Sunny.UI.UILabel();
            lblStartLbl = new Sunny.UI.UILabel();
            lblPlayer = new Sunny.UI.UILabel();
            lblGameType = new Sunny.UI.UILabel();
            pnlTopBar = new Sunny.UI.UIPanel();
            lblStatus = new Sunny.UI.UILabel();
            lblStationId = new Sunny.UI.UILabel();
            pnlCard.SuspendLayout();
            pnlButtons.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            uiGroupBox_Timer.SuspendLayout();
            uiGroupBox_Info.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            pnlTopBar.SuspendLayout();
            SuspendLayout();
            // 
            // pnlCard
            // 
            pnlCard.Controls.Add(uiLine2);
            pnlCard.Controls.Add(uiLine1);
            pnlCard.Controls.Add(pnlButtons);
            pnlCard.Controls.Add(uiGroupBox_Timer);
            pnlCard.Controls.Add(uiGroupBox_Info);
            pnlCard.Controls.Add(pnlTopBar);
            pnlCard.Dock = DockStyle.Fill;
            pnlCard.FillColor = Color.FromArgb(22, 27, 34);
            pnlCard.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            pnlCard.ForeColor = Color.FromArgb(226, 232, 240);
            pnlCard.Location = new Point(0, 0);
            pnlCard.Margin = new Padding(8);
            pnlCard.MinimumSize = new Size(1, 1);
            pnlCard.Name = "pnlCard";
            pnlCard.Radius = 10;
            pnlCard.RectColor = Color.FromArgb(33, 38, 45);
            pnlCard.Size = new Size(220, 320);
            pnlCard.Style = Sunny.UI.UIStyle.Custom;
            pnlCard.TabIndex = 2;
            pnlCard.Text = null;
            pnlCard.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // uiLine2
            // 
            uiLine2.BackColor = Color.Transparent;
            uiLine2.Dock = DockStyle.Bottom;
            uiLine2.Font = new Font("Microsoft Sans Serif", 12F);
            uiLine2.ForeColor = Color.FromArgb(48, 48, 48);
            uiLine2.LineColor = Color.FromArgb(33, 38, 45);
            uiLine2.Location = new Point(0, 212);
            uiLine2.MinimumSize = new Size(1, 1);
            uiLine2.Name = "uiLine2";
            uiLine2.Padding = new Padding(10, 0, 10, 0);
            uiLine2.Size = new Size(220, 20);
            uiLine2.Style = Sunny.UI.UIStyle.Custom;
            uiLine2.TabIndex = 7;
            // 
            // uiLine1
            // 
            uiLine1.BackColor = Color.Transparent;
            uiLine1.Dock = DockStyle.Top;
            uiLine1.Font = new Font("Microsoft Sans Serif", 12F);
            uiLine1.ForeColor = Color.FromArgb(48, 48, 48);
            uiLine1.LineColor = Color.FromArgb(33, 38, 45);
            uiLine1.Location = new Point(0, 42);
            uiLine1.MinimumSize = new Size(1, 1);
            uiLine1.Name = "uiLine1";
            uiLine1.Padding = new Padding(10);
            uiLine1.Size = new Size(220, 20);
            uiLine1.Style = Sunny.UI.UIStyle.Custom;
            uiLine1.TabIndex = 6;
            // 
            // pnlButtons
            // 
            pnlButtons.Controls.Add(tableLayoutPanel2);
            pnlButtons.Dock = DockStyle.Bottom;
            pnlButtons.FillColor = Color.FromArgb(22, 27, 34);
            pnlButtons.Font = new Font("Microsoft Sans Serif", 12F);
            pnlButtons.Location = new Point(0, 232);
            pnlButtons.Margin = new Padding(4, 5, 4, 5);
            pnlButtons.MinimumSize = new Size(1, 1);
            pnlButtons.Name = "pnlButtons";
            pnlButtons.Padding = new Padding(10, 8, 10, 8);
            pnlButtons.Radius = 0;
            pnlButtons.RectColor = Color.FromArgb(33, 38, 45);
            pnlButtons.Size = new Size(220, 88);
            pnlButtons.Style = Sunny.UI.UIStyle.Custom;
            pnlButtons.TabIndex = 5;
            pnlButtons.Text = null;
            pnlButtons.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 2;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.Controls.Add(btnUnlock, 1, 1);
            tableLayoutPanel2.Controls.Add(btnLock, 0, 1);
            tableLayoutPanel2.Controls.Add(btnMessage, 1, 0);
            tableLayoutPanel2.Controls.Add(btnStop, 0, 0);
            tableLayoutPanel2.Dock = DockStyle.Fill;
            tableLayoutPanel2.Location = new Point(10, 8);
            tableLayoutPanel2.Margin = new Padding(0);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 2;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.Size = new Size(200, 72);
            tableLayoutPanel2.TabIndex = 0;
            // 
            // btnUnlock
            // 
            btnUnlock.Cursor = Cursors.Hand;
            btnUnlock.Dock = DockStyle.Fill;
            btnUnlock.FillColor = Color.FromArgb(13, 43, 26);
            btnUnlock.FillColor2 = Color.FromArgb(13, 43, 26);
            btnUnlock.FillHoverColor = Color.FromArgb(15, 56, 32);
            btnUnlock.FillPressColor = Color.Empty;
            btnUnlock.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnUnlock.ForeColor = Color.FromArgb(34, 197, 94);
            btnUnlock.Location = new Point(3, 39);
            btnUnlock.MinimumSize = new Size(1, 1);
            btnUnlock.Name = "btnUnlock";
            btnUnlock.Radius = 7;
            btnUnlock.RectColor = Color.FromArgb(22, 101, 52);
            btnUnlock.RectHoverColor = Color.FromArgb(34, 197, 94);
            btnUnlock.Size = new Size(94, 30);
            btnUnlock.Style = Sunny.UI.UIStyle.Custom;
            btnUnlock.TabIndex = 3;
            btnUnlock.Text = "فتح";
            btnUnlock.TipsFont = new Font("Microsoft Sans Serif", 9F);
            // 
            // btnLock
            // 
            btnLock.Cursor = Cursors.Hand;
            btnLock.Dock = DockStyle.Fill;
            btnLock.FillColor = Color.FromArgb(30, 41, 59);
            btnLock.FillColor2 = Color.FromArgb(30, 41, 59);
            btnLock.FillHoverColor = Color.FromArgb(38, 51, 71);
            btnLock.FillPressColor = Color.Empty;
            btnLock.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLock.ForeColor = Color.FromArgb(148, 163, 184);
            btnLock.Location = new Point(103, 39);
            btnLock.MinimumSize = new Size(1, 1);
            btnLock.Name = "btnLock";
            btnLock.Radius = 7;
            btnLock.RectColor = Color.FromArgb(33, 38, 45);
            btnLock.RectHoverColor = Color.FromArgb(56, 139, 253);
            btnLock.Size = new Size(94, 30);
            btnLock.Style = Sunny.UI.UIStyle.Custom;
            btnLock.TabIndex = 2;
            btnLock.Text = "قفل";
            btnLock.TipsFont = new Font("Microsoft Sans Serif", 9F);
            // 
            // btnMessage
            // 
            btnMessage.Cursor = Cursors.Hand;
            btnMessage.Dock = DockStyle.Fill;
            btnMessage.FillColor = Color.FromArgb(30, 41, 59);
            btnMessage.FillColor2 = Color.FromArgb(30, 41, 59);
            btnMessage.FillHoverColor = Color.FromArgb(38, 51, 71);
            btnMessage.FillPressColor = Color.FromArgb(22, 32, 50);
            btnMessage.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMessage.ForeColor = Color.FromArgb(226, 232, 240);
            btnMessage.Location = new Point(3, 3);
            btnMessage.MinimumSize = new Size(1, 1);
            btnMessage.Name = "btnMessage";
            btnMessage.Radius = 7;
            btnMessage.RectColor = Color.FromArgb(51, 65, 85);
            btnMessage.RectHoverColor = Color.FromArgb(56, 139, 253);
            btnMessage.Size = new Size(94, 30);
            btnMessage.Style = Sunny.UI.UIStyle.Custom;
            btnMessage.TabIndex = 1;
            btnMessage.Text = "رسالة";
            btnMessage.TipsFont = new Font("Microsoft Sans Serif", 9F);
            // 
            // btnStop
            // 
            btnStop.Cursor = Cursors.Hand;
            btnStop.Dock = DockStyle.Fill;
            btnStop.FillColor = Color.FromArgb(185, 28, 28);
            btnStop.FillColor2 = Color.FromArgb(185, 28, 28);
            btnStop.FillHoverColor = Color.FromArgb(220, 38, 38);
            btnStop.FillPressColor = Color.FromArgb(153, 27, 27);
            btnStop.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnStop.Location = new Point(103, 3);
            btnStop.MinimumSize = new Size(1, 1);
            btnStop.Name = "btnStop";
            btnStop.Radius = 7;
            btnStop.RectColor = Color.FromArgb(153, 27, 27);
            btnStop.RectHoverColor = Color.FromArgb(220, 38, 38);
            btnStop.Size = new Size(94, 30);
            btnStop.Style = Sunny.UI.UIStyle.Custom;
            btnStop.TabIndex = 0;
            btnStop.Text = "إيقاف";
            btnStop.TipsFont = new Font("Microsoft Sans Serif", 9F);
            // 
            // uiGroupBox_Timer
            // 
            uiGroupBox_Timer.Controls.Add(lblTime);
            uiGroupBox_Timer.FillColor = Color.FromArgb(13, 17, 23);
            uiGroupBox_Timer.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            uiGroupBox_Timer.ForeColor = Color.FromArgb(100, 116, 139);
            uiGroupBox_Timer.Location = new Point(10, 146);
            uiGroupBox_Timer.Margin = new Padding(4, 5, 4, 5);
            uiGroupBox_Timer.MinimumSize = new Size(1, 1);
            uiGroupBox_Timer.Name = "uiGroupBox_Timer";
            uiGroupBox_Timer.Padding = new Padding(6, 21, 6, 4);
            uiGroupBox_Timer.Radius = 8;
            uiGroupBox_Timer.RectColor = Color.FromArgb(33, 38, 45);
            uiGroupBox_Timer.RightToLeft = RightToLeft.Yes;
            uiGroupBox_Timer.Size = new Size(200, 60);
            uiGroupBox_Timer.Style = Sunny.UI.UIStyle.Custom;
            uiGroupBox_Timer.TabIndex = 4;
            uiGroupBox_Timer.Text = "مدة اللعب";
            uiGroupBox_Timer.TextAlignment = ContentAlignment.MiddleRight;
            uiGroupBox_Timer.TitleTop = 5;
            // 
            // lblTime
            // 
            lblTime.BackColor = Color.FromArgb(13, 17, 23);
            lblTime.Dock = DockStyle.Fill;
            lblTime.Font = new Font("Courier New", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTime.ForeColor = Color.FromArgb(34, 197, 94);
            lblTime.Location = new Point(6, 21);
            lblTime.Margin = new Padding(0);
            lblTime.Name = "lblTime";
            lblTime.Size = new Size(188, 35);
            lblTime.Style = Sunny.UI.UIStyle.Custom;
            lblTime.TabIndex = 6;
            lblTime.Text = "01:24:38";
            lblTime.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // uiGroupBox_Info
            // 
            uiGroupBox_Info.Controls.Add(tableLayoutPanel1);
            uiGroupBox_Info.FillColor = Color.FromArgb(22, 27, 34);
            uiGroupBox_Info.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            uiGroupBox_Info.ForeColor = Color.FromArgb(148, 163, 184);
            uiGroupBox_Info.Location = new Point(10, 50);
            uiGroupBox_Info.Margin = new Padding(0);
            uiGroupBox_Info.MinimumSize = new Size(1, 1);
            uiGroupBox_Info.Name = "uiGroupBox_Info";
            uiGroupBox_Info.Padding = new Padding(8, 32, 8, 6);
            uiGroupBox_Info.Radius = 8;
            uiGroupBox_Info.RectColor = Color.FromArgb(33, 38, 45);
            uiGroupBox_Info.RightToLeft = RightToLeft.Yes;
            uiGroupBox_Info.Size = new Size(200, 88);
            uiGroupBox_Info.Style = Sunny.UI.UIStyle.Custom;
            uiGroupBox_Info.TabIndex = 4;
            uiGroupBox_Info.Text = "معلومات الجلسة";
            uiGroupBox_Info.TextAlignment = ContentAlignment.MiddleRight;
            uiGroupBox_Info.TitleTop = 15;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25.543478F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 74.45652F));
            tableLayoutPanel1.Controls.Add(lblStart, 1, 2);
            tableLayoutPanel1.Controls.Add(lblGameTypeLbl, 0, 0);
            tableLayoutPanel1.Controls.Add(lblPlayerLbl, 0, 1);
            tableLayoutPanel1.Controls.Add(lblStartLbl, 0, 2);
            tableLayoutPanel1.Controls.Add(lblPlayer, 1, 1);
            tableLayoutPanel1.Controls.Add(lblGameType, 1, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(8, 32);
            tableLayoutPanel1.Margin = new Padding(0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 3;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel1.Size = new Size(184, 50);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // lblStart
            // 
            lblStart.Dock = DockStyle.Fill;
            lblStart.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblStart.ForeColor = Color.FromArgb(226, 232, 240);
            lblStart.Location = new Point(3, 32);
            lblStart.Name = "lblStart";
            lblStart.Size = new Size(131, 18);
            lblStart.Style = Sunny.UI.UIStyle.Custom;
            lblStart.TabIndex = 0;
            lblStart.Text = "10:04";
            lblStart.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblGameTypeLbl
            // 
            lblGameTypeLbl.Dock = DockStyle.Left;
            lblGameTypeLbl.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblGameTypeLbl.ForeColor = Color.FromArgb(100, 116, 139);
            lblGameTypeLbl.Location = new Point(140, 0);
            lblGameTypeLbl.Name = "lblGameTypeLbl";
            lblGameTypeLbl.Size = new Size(41, 16);
            lblGameTypeLbl.Style = Sunny.UI.UIStyle.Custom;
            lblGameTypeLbl.TabIndex = 0;
            lblGameTypeLbl.Text = "النوع";
            lblGameTypeLbl.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblPlayerLbl
            // 
            lblPlayerLbl.Dock = DockStyle.Left;
            lblPlayerLbl.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPlayerLbl.ForeColor = Color.FromArgb(100, 116, 139);
            lblPlayerLbl.Location = new Point(140, 16);
            lblPlayerLbl.Name = "lblPlayerLbl";
            lblPlayerLbl.Size = new Size(41, 16);
            lblPlayerLbl.Style = Sunny.UI.UIStyle.Custom;
            lblPlayerLbl.TabIndex = 0;
            lblPlayerLbl.Text = "اللاعب";
            lblPlayerLbl.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblStartLbl
            // 
            lblStartLbl.Dock = DockStyle.Left;
            lblStartLbl.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblStartLbl.ForeColor = Color.FromArgb(100, 116, 139);
            lblStartLbl.Location = new Point(140, 32);
            lblStartLbl.Name = "lblStartLbl";
            lblStartLbl.Size = new Size(41, 18);
            lblStartLbl.Style = Sunny.UI.UIStyle.Custom;
            lblStartLbl.TabIndex = 0;
            lblStartLbl.Text = "بدأ";
            lblStartLbl.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblPlayer
            // 
            lblPlayer.Dock = DockStyle.Fill;
            lblPlayer.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPlayer.ForeColor = Color.FromArgb(226, 232, 240);
            lblPlayer.Location = new Point(3, 16);
            lblPlayer.Name = "lblPlayer";
            lblPlayer.Size = new Size(131, 16);
            lblPlayer.Style = Sunny.UI.UIStyle.Custom;
            lblPlayer.TabIndex = 0;
            lblPlayer.Text = "Ahmed";
            lblPlayer.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblGameType
            // 
            lblGameType.Dock = DockStyle.Fill;
            lblGameType.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblGameType.ForeColor = Color.FromArgb(226, 232, 240);
            lblGameType.Location = new Point(3, 0);
            lblGameType.Name = "lblGameType";
            lblGameType.Size = new Size(131, 16);
            lblGameType.Style = Sunny.UI.UIStyle.Custom;
            lblGameType.TabIndex = 0;
            lblGameType.Text = "بلياردو";
            lblGameType.TextAlign = ContentAlignment.MiddleRight;
            // 
            // pnlTopBar
            // 
            pnlTopBar.Controls.Add(lblStatus);
            pnlTopBar.Controls.Add(lblStationId);
            pnlTopBar.Dock = DockStyle.Top;
            pnlTopBar.FillColor = Color.FromArgb(22, 27, 34);
            pnlTopBar.Font = new Font("Microsoft Sans Serif", 12F);
            pnlTopBar.Location = new Point(0, 0);
            pnlTopBar.Margin = new Padding(4, 5, 4, 5);
            pnlTopBar.MinimumSize = new Size(1, 1);
            pnlTopBar.Name = "pnlTopBar";
            pnlTopBar.Padding = new Padding(10, 0, 10, 0);
            pnlTopBar.Radius = 0;
            pnlTopBar.RectColor = Color.FromArgb(33, 38, 45);
            pnlTopBar.Size = new Size(220, 42);
            pnlTopBar.Style = Sunny.UI.UIStyle.Custom;
            pnlTopBar.TabIndex = 2;
            pnlTopBar.Text = null;
            pnlTopBar.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // lblStatus
            // 
            lblStatus.Dock = DockStyle.Right;
            lblStatus.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStatus.ForeColor = Color.FromArgb(34, 197, 94);
            lblStatus.Location = new Point(152, 0);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(58, 42);
            lblStatus.Style = Sunny.UI.UIStyle.Custom;
            lblStatus.TabIndex = 6;
            lblStatus.Text = "● نشط";
            lblStatus.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblStationId
            // 
            lblStationId.Dock = DockStyle.Left;
            lblStationId.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStationId.ForeColor = Color.FromArgb(226, 232, 240);
            lblStationId.Location = new Point(10, 0);
            lblStationId.Name = "lblStationId";
            lblStationId.Size = new Size(130, 42);
            lblStationId.Style = Sunny.UI.UIStyle.Custom;
            lblStationId.TabIndex = 5;
            lblStationId.Text = "Table 1";
            lblStationId.TextAlign = ContentAlignment.MiddleRight;
            // 
            // ucStationCard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            BackColor = Color.FromArgb(22, 27, 34);
            Controls.Add(pnlCard);
            DoubleBuffered = true;
            Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ForeColor = Color.FromArgb(226, 232, 240);
            Margin = new Padding(8);
            Name = "ucStationCard";
            RightToLeft = RightToLeft.Yes;
            Size = new Size(220, 320);
            pnlCard.ResumeLayout(false);
            pnlButtons.ResumeLayout(false);
            tableLayoutPanel2.ResumeLayout(false);
            uiGroupBox_Timer.ResumeLayout(false);
            uiGroupBox_Info.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            pnlTopBar.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private Sunny.UI.UIPanel pnlCard;
        private Sunny.UI.UIPanel pnlTopBar;
        private Sunny.UI.UIGroupBox uiGroupBox_Info;
        private Sunny.UI.UIGroupBox uiGroupBox_Timer;
        private Sunny.UI.UILabel lblStationId;
        private Sunny.UI.UILabel lblGameTypeLbl;
        private Sunny.UI.UILabel lblStart;
        private Sunny.UI.UILabel lblStartLbl;
        private Sunny.UI.UILabel lblPlayer;
        private Sunny.UI.UILabel lblPlayerLbl;
        private Sunny.UI.UILabel lblGameType;
        private TableLayoutPanel tableLayoutPanel1;
        private Sunny.UI.UILabel lblTime;
        private Sunny.UI.UIPanel pnlButtons;
        private TableLayoutPanel tableLayoutPanel2;
        private Sunny.UI.UIButton btnStop;
        private Sunny.UI.UIButton btnMessage;
        private Sunny.UI.UIButton btnUnlock;
        private Sunny.UI.UIButton btnLock;
        private Sunny.UI.UILine uiLine2;
        private Sunny.UI.UILine uiLine1;
        private Sunny.UI.UILabel lblStatus;
    }
}
