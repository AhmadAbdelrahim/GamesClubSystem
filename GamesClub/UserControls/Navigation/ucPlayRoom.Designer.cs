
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
            pictureBox1 = new PictureBox();
            lblTopTimer = new Sunny.UI.UILabel();
            uiLabel9 = new Sunny.UI.UILabel();
            lblRoomName = new Sunny.UI.UILabel();
            lblPlayerName = new Sunny.UI.UILabel();
            uiTableLayoutPanel2 = new Sunny.UI.UITableLayoutPanel();
            uiPanel1 = new Sunny.UI.UIPanel();
            uiPanel5 = new Sunny.UI.UIPanel();
            uiLabel6 = new Sunny.UI.UILabel();
            uiLabel7 = new Sunny.UI.UILabel();
            hopePictureBox3 = new ReaLTaiizor.Controls.HopePictureBox();
            uiPanel4 = new Sunny.UI.UIPanel();
            uiLabel4 = new Sunny.UI.UILabel();
            uiLabel5 = new Sunny.UI.UILabel();
            hopePictureBox2 = new ReaLTaiizor.Controls.HopePictureBox();
            uiPanel3 = new Sunny.UI.UIPanel();
            uiLabel3 = new Sunny.UI.UILabel();
            uiLabel2 = new Sunny.UI.UILabel();
            hopePictureBox1 = new ReaLTaiizor.Controls.HopePictureBox();
            uiLabel1 = new Sunny.UI.UILabel();
            uiPanel6 = new Sunny.UI.UIPanel();
            uiButton4 = new Sunny.UI.UIButton();
            uiButton3 = new Sunny.UI.UIButton();
            uiButton2 = new Sunny.UI.UIButton();
            uiButton1 = new Sunny.UI.UIButton();
            uiLabel8 = new Sunny.UI.UILabel();
            uiTableLayoutPanel1 = new Sunny.UI.UITableLayoutPanel();
            uiPanel2 = new Sunny.UI.UIPanel();
            txtbMessage = new Sunny.UI.UITextBox();
            btnFullScreen = new Sunny.UI.UIButton();
            btnSound = new Sunny.UI.UIButton();
            btnSitting = new Sunny.UI.UIButton();
            lblStatus = new Sunny.UI.UILabel();
            lblGameType = new Sunny.UI.UILabel();
            pnlPlayerinformation.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            uiTableLayoutPanel2.SuspendLayout();
            uiPanel1.SuspendLayout();
            uiPanel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)hopePictureBox3).BeginInit();
            uiPanel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)hopePictureBox2).BeginInit();
            uiPanel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)hopePictureBox1).BeginInit();
            uiPanel6.SuspendLayout();
            uiTableLayoutPanel1.SuspendLayout();
            uiPanel2.SuspendLayout();
            SuspendLayout();
            // 
            // pnlPlayerinformation
            // 
            pnlPlayerinformation.Controls.Add(pictureBox1);
            pnlPlayerinformation.Controls.Add(lblTopTimer);
            pnlPlayerinformation.Controls.Add(uiLabel9);
            pnlPlayerinformation.Controls.Add(lblRoomName);
            pnlPlayerinformation.Controls.Add(lblPlayerName);
            pnlPlayerinformation.Dock = DockStyle.Top;
            pnlPlayerinformation.FillColor = Color.FromArgb(22, 27, 34);
            pnlPlayerinformation.Font = new Font("Microsoft Sans Serif", 12F);
            pnlPlayerinformation.Location = new Point(4, 5);
            pnlPlayerinformation.Margin = new Padding(4, 5, 4, 5);
            pnlPlayerinformation.MinimumSize = new Size(1, 1);
            pnlPlayerinformation.Name = "pnlPlayerinformation";
            pnlPlayerinformation.Padding = new Padding(12, 8, 12, 8);
            pnlPlayerinformation.RectColor = Color.FromArgb(48, 54, 61);
            pnlPlayerinformation.Size = new Size(773, 548);
            pnlPlayerinformation.TabIndex = 1;
            pnlPlayerinformation.Text = "uiPanel1";
            pnlPlayerinformation.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.FromArgb(22, 27, 34);
            pictureBox1.Image = Resources.pngwing_com__16_;
            pictureBox1.Location = new Point(56, 74);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Padding = new Padding(16);
            pictureBox1.Size = new Size(661, 400);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // lblTopTimer
            // 
            lblTopTimer.AutoSize = true;
            lblTopTimer.BackColor = Color.FromArgb(22, 27, 34);
            lblTopTimer.Font = new Font("Consolas", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTopTimer.ForeColor = Color.FromArgb(63, 185, 80);
            lblTopTimer.Location = new Point(10, 35);
            lblTopTimer.Name = "lblTopTimer";
            lblTopTimer.Size = new Size(72, 18);
            lblTopTimer.TabIndex = 0;
            lblTopTimer.Text = "00:11:10";
            // 
            // uiLabel9
            // 
            uiLabel9.AutoSize = true;
            uiLabel9.BackColor = Color.FromArgb(22, 27, 34);
            uiLabel9.Font = new Font("Segoe UI", 12.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            uiLabel9.ForeColor = Color.FromArgb(63, 185, 80);
            uiLabel9.Location = new Point(84, 7);
            uiLabel9.Name = "uiLabel9";
            uiLabel9.Size = new Size(20, 23);
            uiLabel9.TabIndex = 0;
            uiLabel9.Text = "●";
            // 
            // lblRoomName
            // 
            lblRoomName.AutoSize = true;
            lblRoomName.BackColor = Color.FromArgb(22, 27, 34);
            lblRoomName.Font = new Font("Segoe UI", 12.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRoomName.ForeColor = Color.FromArgb(230, 237, 243);
            lblRoomName.Location = new Point(649, 8);
            lblRoomName.Name = "lblRoomName";
            lblRoomName.Size = new Size(109, 23);
            lblRoomName.TabIndex = 0;
            lblRoomName.Text = "Room Name";
            // 
            // lblPlayerName
            // 
            lblPlayerName.AutoSize = true;
            lblPlayerName.BackColor = Color.FromArgb(22, 27, 34);
            lblPlayerName.Font = new Font("Segoe UI", 12.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPlayerName.ForeColor = Color.FromArgb(230, 237, 243);
            lblPlayerName.Location = new Point(9, 7);
            lblPlayerName.Name = "lblPlayerName";
            lblPlayerName.Size = new Size(74, 23);
            lblPlayerName.TabIndex = 0;
            lblPlayerName.Text = "Player 1";
            // 
            // uiTableLayoutPanel2
            // 
            uiTableLayoutPanel2.ColumnCount = 1;
            uiTableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            uiTableLayoutPanel2.Controls.Add(uiPanel1, 0, 0);
            uiTableLayoutPanel2.Controls.Add(uiPanel6, 0, 1);
            uiTableLayoutPanel2.Dock = DockStyle.Fill;
            uiTableLayoutPanel2.Location = new Point(784, 3);
            uiTableLayoutPanel2.Name = "uiTableLayoutPanel2";
            uiTableLayoutPanel2.RowCount = 2;
            uiTableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 37.0129852F));
            uiTableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 62.9870148F));
            uiTableLayoutPanel2.Size = new Size(262, 616);
            uiTableLayoutPanel2.TabIndex = 0;
            uiTableLayoutPanel2.TagString = null;
            // 
            // uiPanel1
            // 
            uiPanel1.BackColor = Color.FromArgb(13, 17, 23);
            uiPanel1.Controls.Add(uiPanel5);
            uiPanel1.Controls.Add(uiPanel4);
            uiPanel1.Controls.Add(uiPanel3);
            uiPanel1.Controls.Add(uiLabel1);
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
            uiPanel1.Size = new Size(254, 217);
            uiPanel1.TabIndex = 0;
            uiPanel1.Text = null;
            uiPanel1.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // uiPanel5
            // 
            uiPanel5.Controls.Add(uiLabel6);
            uiPanel5.Controls.Add(uiLabel7);
            uiPanel5.Controls.Add(hopePictureBox3);
            uiPanel5.FillColor = Color.FromArgb(31, 41, 55);
            uiPanel5.Font = new Font("Microsoft Sans Serif", 12F);
            uiPanel5.Location = new Point(10, 158);
            uiPanel5.Margin = new Padding(0, 4, 0, 0);
            uiPanel5.MinimumSize = new Size(1, 1);
            uiPanel5.Name = "uiPanel5";
            uiPanel5.Radius = 10;
            uiPanel5.RectColor = Color.FromArgb(48, 54, 61);
            uiPanel5.Size = new Size(240, 40);
            uiPanel5.TabIndex = 1;
            uiPanel5.Text = null;
            uiPanel5.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // uiLabel6
            // 
            uiLabel6.BackColor = Color.Transparent;
            uiLabel6.Dock = DockStyle.Right;
            uiLabel6.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            uiLabel6.ForeColor = Color.FromArgb(63, 185, 80);
            uiLabel6.Location = new Point(198, 0);
            uiLabel6.Name = "uiLabel6";
            uiLabel6.Size = new Size(42, 40);
            uiLabel6.TabIndex = 1;
            uiLabel6.Text = "أنت";
            uiLabel6.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // uiLabel7
            // 
            uiLabel7.BackColor = Color.Transparent;
            uiLabel7.Dock = DockStyle.Fill;
            uiLabel7.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            uiLabel7.ForeColor = Color.FromArgb(63, 185, 80);
            uiLabel7.Location = new Point(24, 0);
            uiLabel7.Name = "uiLabel7";
            uiLabel7.Size = new Size(216, 40);
            uiLabel7.TabIndex = 1;
            uiLabel7.Text = "اسم اللاعب ●";
            uiLabel7.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // hopePictureBox3
            // 
            hopePictureBox3.BackColor = Color.FromArgb(192, 196, 204);
            hopePictureBox3.Dock = DockStyle.Left;
            hopePictureBox3.Image = Resources.Avatar_32;
            hopePictureBox3.Location = new Point(0, 0);
            hopePictureBox3.Name = "hopePictureBox3";
            hopePictureBox3.PixelOffsetType = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
            hopePictureBox3.Size = new Size(24, 40);
            hopePictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            hopePictureBox3.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            hopePictureBox3.TabIndex = 0;
            hopePictureBox3.TabStop = false;
            hopePictureBox3.TextRenderingType = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            // 
            // uiPanel4
            // 
            uiPanel4.Controls.Add(uiLabel4);
            uiPanel4.Controls.Add(uiLabel5);
            uiPanel4.Controls.Add(hopePictureBox2);
            uiPanel4.FillColor = Color.FromArgb(31, 41, 55);
            uiPanel4.Font = new Font("Microsoft Sans Serif", 12F);
            uiPanel4.Location = new Point(10, 110);
            uiPanel4.Margin = new Padding(0, 4, 0, 0);
            uiPanel4.MinimumSize = new Size(1, 1);
            uiPanel4.Name = "uiPanel4";
            uiPanel4.Radius = 10;
            uiPanel4.RectColor = Color.FromArgb(48, 54, 61);
            uiPanel4.Size = new Size(240, 40);
            uiPanel4.TabIndex = 1;
            uiPanel4.Text = null;
            uiPanel4.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // uiLabel4
            // 
            uiLabel4.BackColor = Color.Transparent;
            uiLabel4.Dock = DockStyle.Right;
            uiLabel4.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            uiLabel4.ForeColor = Color.FromArgb(63, 185, 80);
            uiLabel4.Location = new Point(198, 0);
            uiLabel4.Name = "uiLabel4";
            uiLabel4.Size = new Size(42, 40);
            uiLabel4.TabIndex = 1;
            uiLabel4.Text = "أنت";
            uiLabel4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // uiLabel5
            // 
            uiLabel5.BackColor = Color.Transparent;
            uiLabel5.Dock = DockStyle.Fill;
            uiLabel5.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            uiLabel5.ForeColor = Color.FromArgb(63, 185, 80);
            uiLabel5.Location = new Point(24, 0);
            uiLabel5.Name = "uiLabel5";
            uiLabel5.Size = new Size(216, 40);
            uiLabel5.TabIndex = 1;
            uiLabel5.Text = "اسم اللاعب ●";
            uiLabel5.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // hopePictureBox2
            // 
            hopePictureBox2.BackColor = Color.FromArgb(192, 196, 204);
            hopePictureBox2.Dock = DockStyle.Left;
            hopePictureBox2.Image = Resources.Avatar_32;
            hopePictureBox2.Location = new Point(0, 0);
            hopePictureBox2.Name = "hopePictureBox2";
            hopePictureBox2.PixelOffsetType = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
            hopePictureBox2.Size = new Size(24, 40);
            hopePictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            hopePictureBox2.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            hopePictureBox2.TabIndex = 0;
            hopePictureBox2.TabStop = false;
            hopePictureBox2.TextRenderingType = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            // 
            // uiPanel3
            // 
            uiPanel3.Controls.Add(uiLabel3);
            uiPanel3.Controls.Add(uiLabel2);
            uiPanel3.Controls.Add(hopePictureBox1);
            uiPanel3.FillColor = Color.FromArgb(31, 41, 55);
            uiPanel3.Font = new Font("Microsoft Sans Serif", 12F);
            uiPanel3.Location = new Point(10, 62);
            uiPanel3.Margin = new Padding(0, 4, 0, 0);
            uiPanel3.MinimumSize = new Size(1, 1);
            uiPanel3.Name = "uiPanel3";
            uiPanel3.Radius = 10;
            uiPanel3.RectColor = Color.FromArgb(48, 54, 61);
            uiPanel3.Size = new Size(240, 40);
            uiPanel3.TabIndex = 1;
            uiPanel3.Text = null;
            uiPanel3.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // uiLabel3
            // 
            uiLabel3.BackColor = Color.Transparent;
            uiLabel3.Dock = DockStyle.Right;
            uiLabel3.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            uiLabel3.ForeColor = Color.FromArgb(63, 185, 80);
            uiLabel3.Location = new Point(198, 0);
            uiLabel3.Name = "uiLabel3";
            uiLabel3.Size = new Size(42, 40);
            uiLabel3.TabIndex = 1;
            uiLabel3.Text = "أنت";
            uiLabel3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // uiLabel2
            // 
            uiLabel2.BackColor = Color.Transparent;
            uiLabel2.Dock = DockStyle.Fill;
            uiLabel2.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            uiLabel2.ForeColor = Color.FromArgb(63, 185, 80);
            uiLabel2.Location = new Point(24, 0);
            uiLabel2.Name = "uiLabel2";
            uiLabel2.Size = new Size(216, 40);
            uiLabel2.TabIndex = 1;
            uiLabel2.Text = "اسم اللاعب ●";
            uiLabel2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // hopePictureBox1
            // 
            hopePictureBox1.BackColor = Color.FromArgb(192, 196, 204);
            hopePictureBox1.Dock = DockStyle.Left;
            hopePictureBox1.Image = Resources.Avatar_32;
            hopePictureBox1.Location = new Point(0, 0);
            hopePictureBox1.Name = "hopePictureBox1";
            hopePictureBox1.PixelOffsetType = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
            hopePictureBox1.Size = new Size(24, 40);
            hopePictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            hopePictureBox1.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            hopePictureBox1.TabIndex = 0;
            hopePictureBox1.TabStop = false;
            hopePictureBox1.TextRenderingType = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            // 
            // uiLabel1
            // 
            uiLabel1.Dock = DockStyle.Top;
            uiLabel1.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            uiLabel1.ForeColor = Color.FromArgb(230, 237, 243);
            uiLabel1.Location = new Point(10, 10);
            uiLabel1.Name = "uiLabel1";
            uiLabel1.RightToLeft = RightToLeft.Yes;
            uiLabel1.Size = new Size(234, 43);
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
            uiPanel6.Location = new Point(4, 232);
            uiPanel6.Margin = new Padding(4, 5, 4, 5);
            uiPanel6.MinimumSize = new Size(1, 1);
            uiPanel6.Name = "uiPanel6";
            uiPanel6.Padding = new Padding(15);
            uiPanel6.Radius = 15;
            uiPanel6.Size = new Size(254, 379);
            uiPanel6.TabIndex = 1;
            uiPanel6.Text = null;
            uiPanel6.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // uiButton4
            // 
            uiButton4.FillColor = Color.FromArgb(0, 0, 2, 22);
            uiButton4.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            uiButton4.Location = new Point(15, 205);
            uiButton4.Margin = new Padding(0, 4, 0, 4);
            uiButton4.MinimumSize = new Size(1, 1);
            uiButton4.Name = "uiButton4";
            uiButton4.Radius = 9;
            uiButton4.RectColor = Color.FromArgb(20, 83, 45);
            uiButton4.Size = new Size(224, 38);
            uiButton4.Style = Sunny.UI.UIStyle.Custom;
            uiButton4.TabIndex = 1;
            uiButton4.Text = "منح الغرفة";
            uiButton4.TipsFont = new Font("Microsoft Sans Serif", 9F);
            // 
            // uiButton3
            // 
            uiButton3.FillColor = Color.FromArgb(31, 41, 55);
            uiButton3.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            uiButton3.ForeColor = Color.FromArgb(139, 148, 158);
            uiButton3.Location = new Point(15, 159);
            uiButton3.Margin = new Padding(0, 4, 0, 4);
            uiButton3.MinimumSize = new Size(1, 1);
            uiButton3.Name = "uiButton3";
            uiButton3.Radius = 9;
            uiButton3.RectColor = Color.FromArgb(48, 54, 61);
            uiButton3.Size = new Size(224, 38);
            uiButton3.Style = Sunny.UI.UIStyle.Custom;
            uiButton3.TabIndex = 1;
            uiButton3.Text = "قفل الغرفة";
            uiButton3.TipsFont = new Font("Microsoft Sans Serif", 9F);
            // 
            // uiButton2
            // 
            uiButton2.FillColor = Color.FromArgb(29, 78, 216);
            uiButton2.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            uiButton2.Location = new Point(15, 113);
            uiButton2.Margin = new Padding(0, 4, 0, 4);
            uiButton2.MinimumSize = new Size(1, 1);
            uiButton2.Name = "uiButton2";
            uiButton2.Radius = 9;
            uiButton2.RectColor = Color.FromArgb(30, 58, 138);
            uiButton2.Size = new Size(224, 38);
            uiButton2.Style = Sunny.UI.UIStyle.Custom;
            uiButton2.TabIndex = 1;
            uiButton2.Text = "رسالة";
            uiButton2.TipsFont = new Font("Microsoft Sans Serif", 9F);
            // 
            // uiButton1
            // 
            uiButton1.FillColor = Color.FromArgb(185, 28, 28);
            uiButton1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            uiButton1.Location = new Point(15, 67);
            uiButton1.Margin = new Padding(0, 4, 0, 4);
            uiButton1.MinimumSize = new Size(1, 1);
            uiButton1.Name = "uiButton1";
            uiButton1.Radius = 9;
            uiButton1.RectColor = Color.FromArgb(127, 29, 29);
            uiButton1.Size = new Size(224, 38);
            uiButton1.Style = Sunny.UI.UIStyle.Custom;
            uiButton1.TabIndex = 1;
            uiButton1.Text = "إنهاء اللعبة";
            uiButton1.TipsFont = new Font("Microsoft Sans Serif", 9F);
            // 
            // uiLabel8
            // 
            uiLabel8.Dock = DockStyle.Top;
            uiLabel8.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            uiLabel8.ForeColor = Color.FromArgb(230, 237, 243);
            uiLabel8.Location = new Point(15, 15);
            uiLabel8.Name = "uiLabel8";
            uiLabel8.Size = new Size(224, 36);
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
            uiTableLayoutPanel1.Dock = DockStyle.Top;
            uiTableLayoutPanel1.Location = new Point(20, 20);
            uiTableLayoutPanel1.Name = "uiTableLayoutPanel1";
            uiTableLayoutPanel1.RowCount = 1;
            uiTableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            uiTableLayoutPanel1.Size = new Size(1049, 622);
            uiTableLayoutPanel1.TabIndex = 0;
            uiTableLayoutPanel1.TagString = null;
            // 
            // uiPanel2
            // 
            uiPanel2.Controls.Add(txtbMessage);
            uiPanel2.Controls.Add(btnFullScreen);
            uiPanel2.Controls.Add(btnSound);
            uiPanel2.Controls.Add(btnSitting);
            uiPanel2.Dock = DockStyle.Bottom;
            uiPanel2.FillColor = Color.Transparent;
            uiPanel2.Font = new Font("Microsoft Sans Serif", 12F);
            uiPanel2.Location = new Point(20, 736);
            uiPanel2.Margin = new Padding(4, 5, 4, 5);
            uiPanel2.MinimumSize = new Size(1, 1);
            uiPanel2.Name = "uiPanel2";
            uiPanel2.Padding = new Padding(10, 8, 10, 8);
            uiPanel2.RectColor = Color.FromArgb(48, 54, 61);
            uiPanel2.Size = new Size(1049, 48);
            uiPanel2.TabIndex = 1;
            uiPanel2.Text = null;
            uiPanel2.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // txtbMessage
            // 
            txtbMessage.FillColor = Color.FromArgb(13, 17, 23);
            txtbMessage.Font = new Font("Microsoft Sans Serif", 12F);
            txtbMessage.Location = new Point(563, 6);
            txtbMessage.Margin = new Padding(4, 5, 4, 5);
            txtbMessage.MinimumSize = new Size(1, 16);
            txtbMessage.Name = "txtbMessage";
            txtbMessage.Padding = new Padding(5);
            txtbMessage.Radius = 18;
            txtbMessage.RectColor = Color.FromArgb(48, 54, 61);
            txtbMessage.RightToLeft = RightToLeft.Yes;
            txtbMessage.ShowText = false;
            txtbMessage.Size = new Size(472, 36);
            txtbMessage.Style = Sunny.UI.UIStyle.Custom;
            txtbMessage.TabIndex = 1;
            txtbMessage.Text = "اكتب رسالتك...";
            txtbMessage.TextAlignment = ContentAlignment.MiddleLeft;
            txtbMessage.Watermark = "";
            // 
            // btnFullScreen
            // 
            btnFullScreen.FillColor = Color.Transparent;
            btnFullScreen.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnFullScreen.Location = new Point(93, 7);
            btnFullScreen.MinimumSize = new Size(1, 1);
            btnFullScreen.Name = "btnFullScreen";
            btnFullScreen.RectColor = Color.FromArgb(48, 54, 61);
            btnFullScreen.Size = new Size(33, 35);
            btnFullScreen.TabIndex = 0;
            btnFullScreen.Text = "⛶";
            btnFullScreen.TipsFont = new Font("Microsoft Sans Serif", 9F);
            btnFullScreen.TipsText = "ملء الشاشة";
            // 
            // btnSound
            // 
            btnSound.FillColor = Color.Transparent;
            btnSound.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSound.Location = new Point(54, 7);
            btnSound.MinimumSize = new Size(1, 1);
            btnSound.Name = "btnSound";
            btnSound.RectColor = Color.FromArgb(48, 54, 61);
            btnSound.Size = new Size(33, 35);
            btnSound.TabIndex = 0;
            btnSound.Text = "🔊";
            btnSound.TipsFont = new Font("Microsoft Sans Serif", 9F);
            btnSound.TipsText = "صوت";
            // 
            // btnSitting
            // 
            btnSitting.FillColor = Color.Transparent;
            btnSitting.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSitting.Location = new Point(14, 7);
            btnSitting.MinimumSize = new Size(1, 1);
            btnSitting.Name = "btnSitting";
            btnSitting.RectColor = Color.FromArgb(48, 54, 61);
            btnSitting.Size = new Size(33, 35);
            btnSitting.TabIndex = 0;
            btnSitting.Text = "⚙";
            btnSitting.TipsFont = new Font("Microsoft Sans Serif", 9F);
            btnSitting.TipsText = "إعدادات";
            // 
            // lblStatus
            // 
            lblStatus.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStatus.ForeColor = Color.FromArgb(230, 237, 243);
            lblStatus.Location = new Point(15, 282);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(224, 36);
            lblStatus.TabIndex = 2;
            lblStatus.Text = "الحالة";
            lblStatus.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblGameType
            // 
            lblGameType.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblGameType.ForeColor = Color.FromArgb(230, 237, 243);
            lblGameType.Location = new Point(15, 328);
            lblGameType.Name = "lblGameType";
            lblGameType.Size = new Size(224, 36);
            lblGameType.TabIndex = 2;
            lblGameType.Text = "نوع اللعب";
            lblGameType.TextAlign = ContentAlignment.MiddleCenter;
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
            Size = new Size(1089, 804);
            pnlPlayerinformation.ResumeLayout(false);
            pnlPlayerinformation.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            uiTableLayoutPanel2.ResumeLayout(false);
            uiPanel1.ResumeLayout(false);
            uiPanel5.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)hopePictureBox3).EndInit();
            uiPanel4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)hopePictureBox2).EndInit();
            uiPanel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)hopePictureBox1).EndInit();
            uiPanel6.ResumeLayout(false);
            uiTableLayoutPanel1.ResumeLayout(false);
            uiPanel2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Sunny.UI.UIPanel pnlPlayerinformation;
        private Sunny.UI.UITableLayoutPanel uiTableLayoutPanel2;
        private Sunny.UI.UITableLayoutPanel uiTableLayoutPanel1;
        private Sunny.UI.UIPanel uiPanel2;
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
        private ReaLTaiizor.Controls.HopePictureBox hopePictureBox1;
        private Sunny.UI.UILabel uiLabel2;
        private Sunny.UI.UILabel uiLabel3;
        private Sunny.UI.UIPanel uiPanel5;
        private Sunny.UI.UILabel uiLabel6;
        private Sunny.UI.UILabel uiLabel7;
        private ReaLTaiizor.Controls.HopePictureBox hopePictureBox3;
        private Sunny.UI.UIPanel uiPanel4;
        private Sunny.UI.UILabel uiLabel4;
        private Sunny.UI.UILabel uiLabel5;
        private ReaLTaiizor.Controls.HopePictureBox hopePictureBox2;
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
    }
}
