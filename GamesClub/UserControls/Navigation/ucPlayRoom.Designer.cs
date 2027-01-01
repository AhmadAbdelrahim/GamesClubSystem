
using GamesClub.Properties;

namespace GamesClub
{
    partial class ucPlayRoom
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
                // ★ تنظيف الـ Timer
                _timer?.Stop();
                _timer?.Dispose();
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
            pnlPlayerinformation = new Sunny.UI.UIPanel();
            uiTableLayoutPanel3 = new Sunny.UI.UITableLayoutPanel();
            uiLabel9 = new Sunny.UI.UILabel();
            lblPlayerName = new Sunny.UI.UILabel();
            lblTopTimer = new Sunny.UI.UILabel();
            lblRoomName = new Sunny.UI.UILabel();
            pictureBox1 = new PictureBox();
            lblYou = new Sunny.UI.UILabel();
            lblDot = new Label();
            uiPanel3 = new Sunny.UI.UIPanel();
            uiTableLayoutPanel5 = new Sunny.UI.UITableLayoutPanel();
            lblPName = new Sunny.UI.UILabel();
            pbAvatar = new PictureBox();
            uiTableLayoutPanel2 = new Sunny.UI.UITableLayoutPanel();
            uiPanel1 = new Sunny.UI.UIPanel();
            uiTableLayoutPanel4 = new Sunny.UI.UITableLayoutPanel();
            uiLabel1 = new Sunny.UI.UILabel();
            uiPanel6 = new Sunny.UI.UIPanel();
            lblGameType = new Sunny.UI.UILabel();
            lblStatus = new Sunny.UI.UILabel();
            uiButton4 = new Sunny.UI.UIButton();
            uiButton3 = new Sunny.UI.UIButton();
            uiButton2 = new Sunny.UI.UIButton();
            uiButton1 = new Sunny.UI.UIButton();
            uiLabel8 = new Sunny.UI.UILabel();
            uiTableLayoutPanel1 = new Sunny.UI.UITableLayoutPanel();
            txtbMessage = new Sunny.UI.UITextBox();
            btnFullScreen = new Sunny.UI.UIButton();
            btnSound = new Sunny.UI.UIButton();
            btnSitting = new Sunny.UI.UIButton();
            uiPanel2 = new Sunny.UI.UIPanel();
            uiTableLayoutPanel6 = new Sunny.UI.UITableLayoutPanel();
            pnlPlayerinformation.SuspendLayout();
            uiTableLayoutPanel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            uiPanel3.SuspendLayout();
            uiTableLayoutPanel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbAvatar).BeginInit();
            uiTableLayoutPanel2.SuspendLayout();
            uiPanel1.SuspendLayout();
            uiTableLayoutPanel4.SuspendLayout();
            uiPanel6.SuspendLayout();
            uiTableLayoutPanel1.SuspendLayout();
            uiPanel2.SuspendLayout();
            uiTableLayoutPanel6.SuspendLayout();
            SuspendLayout();
            // 
            // pnlPlayerinformation
            // 
            pnlPlayerinformation.Controls.Add(uiTableLayoutPanel3);
            pnlPlayerinformation.Controls.Add(pictureBox1);
            pnlPlayerinformation.Dock = DockStyle.Fill;
            pnlPlayerinformation.FillColor = Color.FromArgb(22, 27, 34);
            pnlPlayerinformation.Font = new Font("Microsoft Sans Serif", 12F);
            pnlPlayerinformation.Location = new Point(7, 8);
            pnlPlayerinformation.Margin = new Padding(4, 5, 4, 5);
            pnlPlayerinformation.MinimumSize = new Size(1, 1);
            pnlPlayerinformation.Name = "pnlPlayerinformation";
            pnlPlayerinformation.Padding = new Padding(12, 8, 12, 8);
            pnlPlayerinformation.RectColor = Color.FromArgb(48, 54, 61);
            pnlPlayerinformation.Size = new Size(767, 561);
            pnlPlayerinformation.TabIndex = 1;
            pnlPlayerinformation.Text = "uiPanel1";
            pnlPlayerinformation.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // uiTableLayoutPanel3
            // 
            uiTableLayoutPanel3.BackColor = Color.FromArgb(22, 27, 34);
            uiTableLayoutPanel3.ColumnCount = 3;
            uiTableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            uiTableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 34F));
            uiTableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 143F));
            uiTableLayoutPanel3.Controls.Add(uiLabel9, 1, 0);
            uiTableLayoutPanel3.Controls.Add(lblPlayerName, 2, 0);
            uiTableLayoutPanel3.Controls.Add(lblTopTimer, 2, 1);
            uiTableLayoutPanel3.Controls.Add(lblRoomName, 0, 0);
            uiTableLayoutPanel3.Dock = DockStyle.Top;
            uiTableLayoutPanel3.Location = new Point(12, 8);
            uiTableLayoutPanel3.Margin = new Padding(0);
            uiTableLayoutPanel3.Name = "uiTableLayoutPanel3";
            uiTableLayoutPanel3.RightToLeft = RightToLeft.Yes;
            uiTableLayoutPanel3.RowCount = 2;
            uiTableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            uiTableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            uiTableLayoutPanel3.Size = new Size(743, 60);
            uiTableLayoutPanel3.TabIndex = 2;
            uiTableLayoutPanel3.TagString = null;
            // 
            // uiLabel9
            // 
            uiLabel9.AutoSize = true;
            uiLabel9.BackColor = Color.FromArgb(22, 27, 34);
            uiLabel9.Dock = DockStyle.Top;
            uiLabel9.Font = new Font("Segoe UI", 12.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            uiLabel9.ForeColor = Color.FromArgb(63, 185, 80);
            uiLabel9.Location = new Point(146, 0);
            uiLabel9.Name = "uiLabel9";
            uiLabel9.Size = new Size(28, 23);
            uiLabel9.TabIndex = 0;
            uiLabel9.Text = "●";
            // 
            // lblPlayerName
            // 
            lblPlayerName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblPlayerName.AutoSize = true;
            lblPlayerName.BackColor = Color.FromArgb(22, 27, 34);
            lblPlayerName.Font = new Font("Segoe UI", 12.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPlayerName.ForeColor = Color.FromArgb(230, 237, 243);
            lblPlayerName.Location = new Point(3, 0);
            lblPlayerName.Name = "lblPlayerName";
            lblPlayerName.Size = new Size(137, 23);
            lblPlayerName.TabIndex = 0;
            lblPlayerName.Text = "Player 1";
            lblPlayerName.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblTopTimer
            // 
            lblTopTimer.AutoSize = true;
            lblTopTimer.BackColor = Color.FromArgb(22, 27, 34);
            lblTopTimer.Dock = DockStyle.Top;
            lblTopTimer.Font = new Font("Consolas", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTopTimer.ForeColor = Color.FromArgb(63, 185, 80);
            lblTopTimer.Location = new Point(3, 30);
            lblTopTimer.Name = "lblTopTimer";
            lblTopTimer.Size = new Size(137, 18);
            lblTopTimer.TabIndex = 0;
            lblTopTimer.Text = "00:11:10";
            // 
            // lblRoomName
            // 
            lblRoomName.BackColor = Color.FromArgb(22, 27, 34);
            lblRoomName.Dock = DockStyle.Fill;
            lblRoomName.Font = new Font("Segoe UI", 12.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRoomName.ForeColor = Color.FromArgb(230, 237, 243);
            lblRoomName.Location = new Point(180, 0);
            lblRoomName.Name = "lblRoomName";
            lblRoomName.Size = new Size(560, 30);
            lblRoomName.TabIndex = 0;
            lblRoomName.Text = "Room Name";
            lblRoomName.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.FromArgb(22, 27, 34);
            pictureBox1.Dock = DockStyle.Fill;
            pictureBox1.Image = Resources.pngwing_com__16_;
            pictureBox1.Location = new Point(12, 8);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Padding = new Padding(16);
            pictureBox1.Size = new Size(743, 545);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // lblYou
            // 
            lblYou.BackColor = Color.Transparent;
            lblYou.Dock = DockStyle.Fill;
            lblYou.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblYou.ForeColor = Color.FromArgb(212, 175, 55);
            lblYou.Location = new Point(193, 0);
            lblYou.Name = "lblYou";
            lblYou.Size = new Size(28, 30);
            lblYou.TabIndex = 1;
            lblYou.Text = "أنت";
            lblYou.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblDot
            // 
            lblDot.AutoSize = true;
            lblDot.BackColor = Color.Transparent;
            lblDot.Dock = DockStyle.Fill;
            lblDot.Font = new Font("Microsoft Sans Serif", 12F);
            lblDot.ForeColor = Color.FromArgb(63, 185, 80);
            lblDot.Location = new Point(169, 0);
            lblDot.Name = "lblDot";
            lblDot.Size = new Size(18, 30);
            lblDot.TabIndex = 3;
            lblDot.Text = "●";
            lblDot.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // uiPanel3
            // 
            uiPanel3.Controls.Add(uiTableLayoutPanel5);
            uiPanel3.Dock = DockStyle.Fill;
            uiPanel3.FillColor = Color.FromArgb(22, 27, 34);
            uiPanel3.Font = new Font("Microsoft Sans Serif", 12F);
            uiPanel3.Location = new Point(4, 65);
            uiPanel3.Margin = new Padding(4, 5, 4, 5);
            uiPanel3.MinimumSize = new Size(1, 1);
            uiPanel3.Name = "uiPanel3";
            uiPanel3.Radius = 10;
            uiPanel3.RectColor = Color.FromArgb(48, 54, 61);
            uiPanel3.RightToLeft = RightToLeft.Yes;
            uiPanel3.Size = new Size(224, 30);
            uiPanel3.TabIndex = 1;
            uiPanel3.Text = null;
            uiPanel3.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // uiTableLayoutPanel5
            // 
            uiTableLayoutPanel5.BackColor = Color.Transparent;
            uiTableLayoutPanel5.ColumnCount = 4;
            uiTableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 34F));
            uiTableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 24F));
            uiTableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            uiTableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 35F));
            uiTableLayoutPanel5.Controls.Add(lblPName, 2, 0);
            uiTableLayoutPanel5.Controls.Add(lblDot, 1, 0);
            uiTableLayoutPanel5.Controls.Add(lblYou, 0, 0);
            uiTableLayoutPanel5.Controls.Add(pbAvatar, 3, 0);
            uiTableLayoutPanel5.Dock = DockStyle.Fill;
            uiTableLayoutPanel5.Location = new Point(0, 0);
            uiTableLayoutPanel5.Margin = new Padding(0);
            uiTableLayoutPanel5.Name = "uiTableLayoutPanel5";
            uiTableLayoutPanel5.RightToLeft = RightToLeft.Yes;
            uiTableLayoutPanel5.RowCount = 1;
            uiTableLayoutPanel5.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            uiTableLayoutPanel5.Size = new Size(224, 30);
            uiTableLayoutPanel5.TabIndex = 1;
            uiTableLayoutPanel5.TagString = null;
            // 
            // lblPName
            // 
            lblPName.BackColor = Color.Transparent;
            lblPName.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPName.ForeColor = Color.FromArgb(230, 237, 243);
            lblPName.Location = new Point(38, 0);
            lblPName.Name = "lblPName";
            lblPName.RightToLeft = RightToLeft.Yes;
            lblPName.Size = new Size(125, 30);
            lblPName.TabIndex = 1;
            lblPName.Text = "اسم اللاعب";
            lblPName.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pbAvatar
            // 
            pbAvatar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pbAvatar.BackColor = Color.Transparent;
            pbAvatar.Image = Resources.Avatar_32;
            pbAvatar.Location = new Point(3, 3);
            pbAvatar.Name = "pbAvatar";
            pbAvatar.Size = new Size(29, 24);
            pbAvatar.SizeMode = PictureBoxSizeMode.Zoom;
            pbAvatar.TabIndex = 2;
            pbAvatar.TabStop = false;
            // 
            // uiTableLayoutPanel2
            // 
            uiTableLayoutPanel2.ColumnCount = 1;
            uiTableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            uiTableLayoutPanel2.Controls.Add(uiPanel1, 0, 0);
            uiTableLayoutPanel2.Controls.Add(uiPanel6, 0, 1);
            uiTableLayoutPanel2.Dock = DockStyle.Fill;
            uiTableLayoutPanel2.Location = new Point(781, 6);
            uiTableLayoutPanel2.Name = "uiTableLayoutPanel2";
            uiTableLayoutPanel2.RowCount = 2;
            uiTableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 130F));
            uiTableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            uiTableLayoutPanel2.Size = new Size(260, 565);
            uiTableLayoutPanel2.TabIndex = 0;
            uiTableLayoutPanel2.TagString = null;
            // 
            // uiPanel1
            // 
            uiPanel1.BackColor = Color.FromArgb(13, 17, 23);
            uiPanel1.Controls.Add(uiTableLayoutPanel4);
            uiPanel1.Dock = DockStyle.Fill;
            uiPanel1.FillColor = Color.FromArgb(13, 17, 23);
            uiPanel1.Font = new Font("Microsoft Sans Serif", 12F);
            uiPanel1.ForeColor = Color.FromArgb(22, 27, 34);
            uiPanel1.Location = new Point(4, 5);
            uiPanel1.Margin = new Padding(4, 5, 4, 5);
            uiPanel1.MinimumSize = new Size(1, 1);
            uiPanel1.Name = "uiPanel1";
            uiPanel1.Padding = new Padding(10);
            uiPanel1.Radius = 15;
            uiPanel1.Size = new Size(252, 120);
            uiPanel1.TabIndex = 0;
            uiPanel1.Text = null;
            uiPanel1.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // uiTableLayoutPanel4
            // 
            uiTableLayoutPanel4.ColumnCount = 1;
            uiTableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            uiTableLayoutPanel4.Controls.Add(uiPanel3, 0, 1);
            uiTableLayoutPanel4.Controls.Add(uiLabel1, 0, 0);
            uiTableLayoutPanel4.Dock = DockStyle.Fill;
            uiTableLayoutPanel4.Location = new Point(10, 10);
            uiTableLayoutPanel4.Margin = new Padding(0);
            uiTableLayoutPanel4.Name = "uiTableLayoutPanel4";
            uiTableLayoutPanel4.RowCount = 4;
            uiTableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));
            uiTableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            uiTableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            uiTableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            uiTableLayoutPanel4.Size = new Size(232, 100);
            uiTableLayoutPanel4.TabIndex = 0;
            uiTableLayoutPanel4.TagString = null;
            // 
            // uiLabel1
            // 
            uiLabel1.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            uiLabel1.ForeColor = Color.FromArgb(230, 237, 243);
            uiLabel1.Location = new Point(3, 0);
            uiLabel1.Name = "uiLabel1";
            uiLabel1.RightToLeft = RightToLeft.Yes;
            uiLabel1.Size = new Size(226, 43);
            uiLabel1.TabIndex = 0;
            uiLabel1.Text = "اللاعبون";
            uiLabel1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // uiPanel6
            // 
            uiPanel6.Controls.Add(lblGameType);
            uiPanel6.Controls.Add(lblStatus);
            uiPanel6.Controls.Add(uiButton4);
            uiPanel6.Controls.Add(uiButton3);
            uiPanel6.Controls.Add(uiButton2);
            uiPanel6.Controls.Add(uiButton1);
            uiPanel6.Controls.Add(uiLabel8);
            uiPanel6.Dock = DockStyle.Fill;
            uiPanel6.FillColor = Color.FromArgb(13, 17, 23);
            uiPanel6.Font = new Font("Microsoft Sans Serif", 12F);
            uiPanel6.Location = new Point(4, 135);
            uiPanel6.Margin = new Padding(4, 5, 4, 5);
            uiPanel6.MinimumSize = new Size(0, 360);
            uiPanel6.Name = "uiPanel6";
            uiPanel6.Padding = new Padding(15);
            uiPanel6.Radius = 15;
            uiPanel6.Size = new Size(252, 425);
            uiPanel6.TabIndex = 1;
            uiPanel6.Text = null;
            uiPanel6.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // lblGameType
            // 
            lblGameType.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblGameType.BackColor = Color.Transparent;
            lblGameType.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblGameType.ForeColor = Color.FromArgb(230, 237, 243);
            lblGameType.Location = new Point(15, 295);
            lblGameType.Name = "lblGameType";
            lblGameType.Size = new Size(222, 36);
            lblGameType.Style = Sunny.UI.UIStyle.Custom;
            lblGameType.TabIndex = 2;
            lblGameType.Text = "نوع اللعب";
            lblGameType.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblStatus
            // 
            lblStatus.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblStatus.BackColor = Color.Transparent;
            lblStatus.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStatus.ForeColor = Color.FromArgb(230, 237, 243);
            lblStatus.Location = new Point(15, 255);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(222, 36);
            lblStatus.Style = Sunny.UI.UIStyle.Custom;
            lblStatus.TabIndex = 2;
            lblStatus.Text = "الحالة";
            lblStatus.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // uiButton4
            // 
            uiButton4.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            uiButton4.FillColor = Color.FromArgb(0, 0, 2, 22);
            uiButton4.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            uiButton4.Location = new Point(15, 205);
            uiButton4.Margin = new Padding(0, 4, 0, 4);
            uiButton4.MinimumSize = new Size(1, 1);
            uiButton4.Name = "uiButton4";
            uiButton4.Radius = 9;
            uiButton4.RectColor = Color.FromArgb(20, 83, 45);
            uiButton4.Size = new Size(222, 38);
            uiButton4.Style = Sunny.UI.UIStyle.Custom;
            uiButton4.TabIndex = 1;
            uiButton4.Text = "منح الغرفة";
            uiButton4.TipsFont = new Font("Microsoft Sans Serif", 9F);
            // 
            // uiButton3
            // 
            uiButton3.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            uiButton3.FillColor = Color.FromArgb(31, 41, 55);
            uiButton3.FillDisableColor = Color.FromArgb(31, 41, 55);
            uiButton3.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            uiButton3.ForeColor = Color.FromArgb(139, 148, 158);
            uiButton3.ForeDisableColor = Color.FromArgb(139, 148, 158);
            uiButton3.Location = new Point(15, 159);
            uiButton3.Margin = new Padding(0, 4, 0, 4);
            uiButton3.MinimumSize = new Size(1, 1);
            uiButton3.Name = "uiButton3";
            uiButton3.Radius = 9;
            uiButton3.RectColor = Color.FromArgb(48, 54, 61);
            uiButton3.Size = new Size(222, 38);
            uiButton3.Style = Sunny.UI.UIStyle.Custom;
            uiButton3.TabIndex = 1;
            uiButton3.Text = "قفل الغرفة";
            uiButton3.TipsFont = new Font("Microsoft Sans Serif", 9F);
            // 
            // uiButton2
            // 
            uiButton2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            uiButton2.FillColor = Color.FromArgb(29, 78, 216);
            uiButton2.FillDisableColor = Color.FromArgb(31, 41, 55);
            uiButton2.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            uiButton2.ForeDisableColor = Color.FromArgb(139, 148, 158);
            uiButton2.Location = new Point(15, 113);
            uiButton2.Margin = new Padding(0, 4, 0, 4);
            uiButton2.MinimumSize = new Size(1, 1);
            uiButton2.Name = "uiButton2";
            uiButton2.Radius = 9;
            uiButton2.RectColor = Color.FromArgb(30, 58, 138);
            uiButton2.Size = new Size(222, 38);
            uiButton2.Style = Sunny.UI.UIStyle.Custom;
            uiButton2.TabIndex = 1;
            uiButton2.Text = "رسالة";
            uiButton2.TipsFont = new Font("Microsoft Sans Serif", 9F);
            // 
            // uiButton1
            // 
            uiButton1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            uiButton1.FillColor = Color.FromArgb(185, 28, 28);
            uiButton1.FillDisableColor = Color.FromArgb(31, 41, 55);
            uiButton1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            uiButton1.ForeDisableColor = Color.FromArgb(139, 148, 158);
            uiButton1.Location = new Point(15, 67);
            uiButton1.Margin = new Padding(0, 4, 0, 4);
            uiButton1.MinimumSize = new Size(1, 1);
            uiButton1.Name = "uiButton1";
            uiButton1.Radius = 9;
            uiButton1.RectColor = Color.FromArgb(127, 29, 29);
            uiButton1.Size = new Size(222, 38);
            uiButton1.Style = Sunny.UI.UIStyle.Custom;
            uiButton1.TabIndex = 1;
            uiButton1.Text = "إنهاء اللعبة";
            uiButton1.TipsFont = new Font("Microsoft Sans Serif", 9F);
            // 
            // uiLabel8
            // 
            uiLabel8.BackColor = Color.Transparent;
            uiLabel8.Dock = DockStyle.Top;
            uiLabel8.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            uiLabel8.ForeColor = Color.FromArgb(230, 237, 243);
            uiLabel8.Location = new Point(15, 15);
            uiLabel8.Name = "uiLabel8";
            uiLabel8.Size = new Size(222, 36);
            uiLabel8.Style = Sunny.UI.UIStyle.Custom;
            uiLabel8.TabIndex = 0;
            uiLabel8.Text = "إجراءات الغرفة";
            uiLabel8.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // uiTableLayoutPanel1
            // 
            uiTableLayoutPanel1.ColumnCount = 2;
            uiTableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 74.45186F));
            uiTableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25.5481415F));
            uiTableLayoutPanel1.Controls.Add(uiTableLayoutPanel2, 1, 0);
            uiTableLayoutPanel1.Controls.Add(pnlPlayerinformation, 0, 0);
            uiTableLayoutPanel1.Dock = DockStyle.Fill;
            uiTableLayoutPanel1.Location = new Point(20, 20);
            uiTableLayoutPanel1.Name = "uiTableLayoutPanel1";
            uiTableLayoutPanel1.Padding = new Padding(3, 3, 3, 50);
            uiTableLayoutPanel1.RowCount = 1;
            uiTableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            uiTableLayoutPanel1.Size = new Size(1047, 624);
            uiTableLayoutPanel1.TabIndex = 0;
            uiTableLayoutPanel1.TagString = null;
            // 
            // txtbMessage
            // 
            txtbMessage.Dock = DockStyle.Fill;
            txtbMessage.FillColor = Color.FromArgb(13, 17, 23);
            txtbMessage.FillDisableColor = Color.FromArgb(31, 41, 55);
            txtbMessage.Font = new Font("Microsoft Sans Serif", 12F);
            txtbMessage.ForeColor = Color.White;
            txtbMessage.ForeDisableColor = Color.FromArgb(139, 148, 158);
            txtbMessage.Location = new Point(122, 2);
            txtbMessage.Margin = new Padding(2);
            txtbMessage.MinimumSize = new Size(1, 16);
            txtbMessage.Name = "txtbMessage";
            txtbMessage.Padding = new Padding(5);
            txtbMessage.Radius = 18;
            txtbMessage.RectColor = Color.FromArgb(48, 54, 61);
            txtbMessage.RightToLeft = RightToLeft.Yes;
            txtbMessage.ShowText = false;
            txtbMessage.Size = new Size(903, 28);
            txtbMessage.Style = Sunny.UI.UIStyle.Custom;
            txtbMessage.TabIndex = 1;
            txtbMessage.TextAlignment = ContentAlignment.MiddleLeft;
            txtbMessage.Watermark = "اكتب رسالتك...";
            // 
            // btnFullScreen
            // 
            btnFullScreen.Dock = DockStyle.Fill;
            btnFullScreen.FillColor = Color.Transparent;
            btnFullScreen.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnFullScreen.Location = new Point(83, 3);
            btnFullScreen.MinimumSize = new Size(1, 1);
            btnFullScreen.Name = "btnFullScreen";
            btnFullScreen.RectColor = Color.FromArgb(48, 54, 61);
            btnFullScreen.Size = new Size(34, 26);
            btnFullScreen.TabIndex = 0;
            btnFullScreen.Text = "⛶";
            btnFullScreen.TipsFont = new Font("Microsoft Sans Serif", 9F);
            btnFullScreen.TipsText = "ملء الشاشة";
            // 
            // btnSound
            // 
            btnSound.Dock = DockStyle.Fill;
            btnSound.FillColor = Color.Transparent;
            btnSound.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSound.Location = new Point(43, 3);
            btnSound.MinimumSize = new Size(1, 1);
            btnSound.Name = "btnSound";
            btnSound.RectColor = Color.FromArgb(48, 54, 61);
            btnSound.Size = new Size(34, 26);
            btnSound.TabIndex = 0;
            btnSound.Text = "🔊";
            btnSound.TipsFont = new Font("Microsoft Sans Serif", 9F);
            btnSound.TipsText = "صوت";
            // 
            // btnSitting
            // 
            btnSitting.Dock = DockStyle.Fill;
            btnSitting.FillColor = Color.Transparent;
            btnSitting.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSitting.Location = new Point(3, 3);
            btnSitting.MinimumSize = new Size(1, 1);
            btnSitting.Name = "btnSitting";
            btnSitting.RectColor = Color.FromArgb(48, 54, 61);
            btnSitting.Size = new Size(34, 26);
            btnSitting.TabIndex = 0;
            btnSitting.Text = "⚙";
            btnSitting.TipsFont = new Font("Microsoft Sans Serif", 9F);
            btnSitting.TipsText = "إعدادات";
            // 
            // uiPanel2
            // 
            uiPanel2.Controls.Add(uiTableLayoutPanel6);
            uiPanel2.Dock = DockStyle.Bottom;
            uiPanel2.FillColor = Color.Transparent;
            uiPanel2.Font = new Font("Microsoft Sans Serif", 12F);
            uiPanel2.Location = new Point(20, 596);
            uiPanel2.Margin = new Padding(4, 5, 4, 5);
            uiPanel2.MinimumSize = new Size(1, 1);
            uiPanel2.Name = "uiPanel2";
            uiPanel2.Padding = new Padding(10, 8, 10, 8);
            uiPanel2.RectColor = Color.FromArgb(48, 54, 61);
            uiPanel2.Size = new Size(1047, 48);
            uiPanel2.TabIndex = 1;
            uiPanel2.Text = null;
            uiPanel2.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // uiTableLayoutPanel6
            // 
            uiTableLayoutPanel6.ColumnCount = 4;
            uiTableLayoutPanel6.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            uiTableLayoutPanel6.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 40F));
            uiTableLayoutPanel6.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 40F));
            uiTableLayoutPanel6.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 40F));
            uiTableLayoutPanel6.Controls.Add(txtbMessage, 0, 0);
            uiTableLayoutPanel6.Controls.Add(btnSitting, 3, 0);
            uiTableLayoutPanel6.Controls.Add(btnSound, 2, 0);
            uiTableLayoutPanel6.Controls.Add(btnFullScreen, 1, 0);
            uiTableLayoutPanel6.Dock = DockStyle.Fill;
            uiTableLayoutPanel6.Location = new Point(10, 8);
            uiTableLayoutPanel6.Name = "uiTableLayoutPanel6";
            uiTableLayoutPanel6.RightToLeft = RightToLeft.Yes;
            uiTableLayoutPanel6.RowCount = 1;
            uiTableLayoutPanel6.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            uiTableLayoutPanel6.Size = new Size(1027, 32);
            uiTableLayoutPanel6.TabIndex = 0;
            uiTableLayoutPanel6.TagString = null;
            // 
            // ucPlayRoom
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(13, 17, 23);
            Controls.Add(uiPanel2);
            Controls.Add(uiTableLayoutPanel1);
            Name = "ucPlayRoom";
            Padding = new Padding(20);
            Size = new Size(1087, 664);
            pnlPlayerinformation.ResumeLayout(false);
            uiTableLayoutPanel3.ResumeLayout(false);
            uiTableLayoutPanel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            uiPanel3.ResumeLayout(false);
            uiTableLayoutPanel5.ResumeLayout(false);
            uiTableLayoutPanel5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pbAvatar).EndInit();
            uiTableLayoutPanel2.ResumeLayout(false);
            uiPanel1.ResumeLayout(false);
            uiTableLayoutPanel4.ResumeLayout(false);
            uiPanel6.ResumeLayout(false);
            uiTableLayoutPanel1.ResumeLayout(false);
            uiPanel2.ResumeLayout(false);
            uiTableLayoutPanel6.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Sunny.UI.UIPanel pnlPlayerinformation;
        private Sunny.UI.UITableLayoutPanel uiTableLayoutPanel2;
        private Sunny.UI.UITableLayoutPanel uiTableLayoutPanel1;
        private Sunny.UI.UILabel lblPlayerName;
        private Sunny.UI.UILabel lblTopTimer;
        private PictureBox pictureBox1;
        private Sunny.UI.UIButton btnFullScreen;
        private Sunny.UI.UIButton btnSound;
        private Sunny.UI.UIButton btnSitting;
        private Sunny.UI.UITextBox txtbMessage;
        private Sunny.UI.UIPanel uiPanel1;
        private Sunny.UI.UILabel uiLabel1;
        private Sunny.UI.UIPanel uiPanel3;
        private Sunny.UI.UILabel lblPName;
        private Sunny.UI.UILabel lblYou;
        private Sunny.UI.UIPanel uiPanel6;
        private Sunny.UI.UILabel uiLabel8;
        private Sunny.UI.UIButton uiButton1;
        private Sunny.UI.UIButton uiButton4;
        private Sunny.UI.UIButton uiButton3;
        private Sunny.UI.UIButton uiButton2;
        private Sunny.UI.UILabel uiLabel9;
        private Sunny.UI.UILabel lblRoomName;
        private Sunny.UI.UILabel lblStatus;
        private Sunny.UI.UILabel lblGameType;
        private Sunny.UI.UITableLayoutPanel uiTableLayoutPanel3;
        private PictureBox pbAvatar;
        private Label lblDot;
        private Sunny.UI.UITableLayoutPanel uiTableLayoutPanel4;
        private Sunny.UI.UITableLayoutPanel uiTableLayoutPanel5;
        private Sunny.UI.UIPanel uiPanel2;
        private Sunny.UI.UITableLayoutPanel uiTableLayoutPanel6;
    }
}
