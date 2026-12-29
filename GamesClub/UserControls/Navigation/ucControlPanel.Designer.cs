
using GamesClub.Properties;

namespace GamesClub.UserControls.Navigation
{
    partial class ucControlPanel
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
                _cts.Cancel();
                //_updateTimer.Tick -= UpdateDynamicData_Tick; // اجعلها handler منفصل

                components.Dispose();

                _updateTimer?.Stop();
                _updateTimer?.Dispose();
                _cts.Dispose();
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
            uiPanel1 = new Sunny.UI.UIPanel();
            tableLayoutPanel4 = new TableLayoutPanel();
            label1 = new Label();
            uiPanel2 = new Sunny.UI.UIPanel();
            tableLayoutPanel2 = new TableLayoutPanel();
            lblWelcome = new Label();
            lblSubtitle = new Label();
            pnlStatsContainer = new Panel();
            tableLayoutPanel1 = new TableLayoutPanel();
            uiPanel4 = new Sunny.UI.UIPanel();
            tableLayoutPanel5 = new TableLayoutPanel();
            lblStatName = new Label();
            lblActiveGames = new Label();
            pnlIconBg = new Panel();
            pictureBox1 = new PictureBox();
            uiPanel5 = new Sunny.UI.UIPanel();
            tableLayoutPanel6 = new TableLayoutPanel();
            label7 = new Label();
            lblTotalRooms = new Label();
            panel22 = new Panel();
            pictureBox4 = new PictureBox();
            uiPanel6 = new Sunny.UI.UIPanel();
            tableLayoutPanel7 = new TableLayoutPanel();
            label8 = new Label();
            lblConnectedMembers = new Label();
            panel23 = new Panel();
            pictureBox5 = new PictureBox();
            uiPanel7 = new Sunny.UI.UIPanel();
            tableLayoutPanel8 = new TableLayoutPanel();
            label4 = new Label();
            lblUptime = new Label();
            panel1 = new Panel();
            pictureBox10 = new PictureBox();
            uiPanel3 = new Sunny.UI.UIPanel();
            tableLayoutPanel3 = new TableLayoutPanel();
            pnlQuickCard = new Sunny.UI.UIPanel();
            tableLayoutPanel9 = new TableLayoutPanel();
            pictureBox9 = new PictureBox();
            tableLayoutPanel11 = new TableLayoutPanel();
            lblGameType = new Label();
            lblGameName = new Label();
            btnPlay = new Sunny.UI.UIButton();
            uiPanel8 = new Sunny.UI.UIPanel();
            tableLayoutPanel10 = new TableLayoutPanel();
            pictureBox2 = new PictureBox();
            tableLayoutPanel12 = new TableLayoutPanel();
            uiButton1 = new Sunny.UI.UIButton();
            label2 = new Label();
            label3 = new Label();
            uiButton2 = new Sunny.UI.UIButton();
            uiPanel9 = new Sunny.UI.UIPanel();
            tableLayoutPanel13 = new TableLayoutPanel();
            pictureBox3 = new PictureBox();
            tableLayoutPanel14 = new TableLayoutPanel();
            label5 = new Label();
            label6 = new Label();
            uiButton3 = new Sunny.UI.UIButton();
            uiPanel10 = new Sunny.UI.UIPanel();
            tableLayoutPanel15 = new TableLayoutPanel();
            pictureBox6 = new PictureBox();
            tableLayoutPanel16 = new TableLayoutPanel();
            label9 = new Label();
            label10 = new Label();
            uiButton4 = new Sunny.UI.UIButton();
            uiPanel1.SuspendLayout();
            tableLayoutPanel4.SuspendLayout();
            uiPanel2.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            pnlStatsContainer.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            uiPanel4.SuspendLayout();
            tableLayoutPanel5.SuspendLayout();
            pnlIconBg.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            uiPanel5.SuspendLayout();
            tableLayoutPanel6.SuspendLayout();
            panel22.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            uiPanel6.SuspendLayout();
            tableLayoutPanel7.SuspendLayout();
            panel23.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            uiPanel7.SuspendLayout();
            tableLayoutPanel8.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox10).BeginInit();
            uiPanel3.SuspendLayout();
            tableLayoutPanel3.SuspendLayout();
            pnlQuickCard.SuspendLayout();
            tableLayoutPanel9.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox9).BeginInit();
            tableLayoutPanel11.SuspendLayout();
            uiPanel8.SuspendLayout();
            tableLayoutPanel10.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            tableLayoutPanel12.SuspendLayout();
            uiPanel9.SuspendLayout();
            tableLayoutPanel13.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            tableLayoutPanel14.SuspendLayout();
            uiPanel10.SuspendLayout();
            tableLayoutPanel15.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).BeginInit();
            tableLayoutPanel16.SuspendLayout();
            SuspendLayout();
            // 
            // uiPanel1
            // 
            uiPanel1.Controls.Add(tableLayoutPanel4);
            uiPanel1.Dock = DockStyle.Fill;
            uiPanel1.FillColor = Color.Transparent;
            uiPanel1.FillColor2 = Color.Transparent;
            uiPanel1.Font = new Font("Microsoft Sans Serif", 12F);
            uiPanel1.Location = new Point(20, 20);
            uiPanel1.Margin = new Padding(4, 5, 4, 5);
            uiPanel1.MinimumSize = new Size(1, 1);
            uiPanel1.Name = "uiPanel1";
            uiPanel1.RectColor = Color.Transparent;
            uiPanel1.Size = new Size(1049, 669);
            uiPanel1.Style = Sunny.UI.UIStyle.Custom;
            uiPanel1.TabIndex = 0;
            uiPanel1.Text = null;
            uiPanel1.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // tableLayoutPanel4
            // 
            tableLayoutPanel4.ColumnCount = 1;
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel4.Controls.Add(label1, 0, 4);
            tableLayoutPanel4.Controls.Add(uiPanel2, 0, 0);
            tableLayoutPanel4.Controls.Add(pnlStatsContainer, 0, 2);
            tableLayoutPanel4.Controls.Add(uiPanel3, 0, 5);
            tableLayoutPanel4.Dock = DockStyle.Top;
            tableLayoutPanel4.Location = new Point(0, 0);
            tableLayoutPanel4.Name = "tableLayoutPanel4";
            tableLayoutPanel4.RowCount = 8;
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 24.4373F));
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 16.6189117F));
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 59.0257874F));
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Absolute, 51F));
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Absolute, 39F));
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Absolute, 179F));
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel4.Size = new Size(1049, 669);
            tableLayoutPanel4.TabIndex = 12;
            // 
            // label1
            // 
            label1.BackColor = Color.Transparent;
            label1.Dock = DockStyle.Top;
            label1.Font = new Font("Segoe UI", 10F);
            label1.ForeColor = Color.FromArgb(139, 148, 158);
            label1.Location = new Point(3, 358);
            label1.Name = "label1";
            label1.Size = new Size(1043, 36);
            label1.TabIndex = 2;
            label1.Text = "الألعاب السريعة";
            label1.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // uiPanel2
            // 
            uiPanel2.Controls.Add(tableLayoutPanel2);
            uiPanel2.Dock = DockStyle.Top;
            uiPanel2.FillColor = Color.Transparent;
            uiPanel2.FillColor2 = Color.Transparent;
            uiPanel2.Font = new Font("Microsoft Sans Serif", 12F);
            uiPanel2.Location = new Point(0, 0);
            uiPanel2.Margin = new Padding(0);
            uiPanel2.MinimumSize = new Size(1, 1);
            uiPanel2.Name = "uiPanel2";
            uiPanel2.RectColor = Color.Transparent;
            uiPanel2.Size = new Size(1049, 75);
            uiPanel2.TabIndex = 10;
            uiPanel2.Text = null;
            uiPanel2.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 2;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32.41182F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 67.58818F));
            tableLayoutPanel2.Controls.Add(lblWelcome, 0, 0);
            tableLayoutPanel2.Controls.Add(lblSubtitle, 0, 1);
            tableLayoutPanel2.Dock = DockStyle.Fill;
            tableLayoutPanel2.Location = new Point(0, 0);
            tableLayoutPanel2.Margin = new Padding(0);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 2;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            tableLayoutPanel2.Size = new Size(1049, 75);
            tableLayoutPanel2.TabIndex = 9;
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.BackColor = Color.Transparent;
            lblWelcome.Dock = DockStyle.Bottom;
            lblWelcome.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblWelcome.ForeColor = Color.FromArgb(230, 237, 243);
            lblWelcome.Location = new Point(709, 15);
            lblWelcome.Margin = new Padding(0);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(340, 32);
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = "مرحباً بك، admin 👋";
            lblWelcome.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.BackColor = Color.Transparent;
            lblSubtitle.Dock = DockStyle.Top;
            lblSubtitle.Font = new Font("Segoe UI", 10F);
            lblSubtitle.ForeColor = Color.FromArgb(139, 148, 158);
            lblSubtitle.Location = new Point(709, 47);
            lblSubtitle.Margin = new Padding(0);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(340, 19);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "إدارة نادي الألعاب";
            lblSubtitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlStatsContainer
            // 
            pnlStatsContainer.BackColor = Color.Transparent;
            pnlStatsContainer.Controls.Add(tableLayoutPanel1);
            pnlStatsContainer.Dock = DockStyle.Top;
            pnlStatsContainer.Location = new Point(0, 126);
            pnlStatsContainer.Margin = new Padding(0);
            pnlStatsContainer.Name = "pnlStatsContainer";
            pnlStatsContainer.RightToLeft = RightToLeft.Yes;
            pnlStatsContainer.Size = new Size(1049, 181);
            pnlStatsContainer.TabIndex = 7;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 7;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 23.4455528F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 2.07258725F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 23.4455624F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 2.07258725F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 23.4455624F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 2.07258725F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 23.4455624F));
            tableLayoutPanel1.Controls.Add(uiPanel4, 0, 0);
            tableLayoutPanel1.Controls.Add(uiPanel5, 2, 0);
            tableLayoutPanel1.Controls.Add(uiPanel6, 4, 0);
            tableLayoutPanel1.Controls.Add(uiPanel7, 6, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Margin = new Padding(0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Size = new Size(1049, 181);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // uiPanel4
            // 
            uiPanel4.Controls.Add(tableLayoutPanel5);
            uiPanel4.Dock = DockStyle.Top;
            uiPanel4.FillColor = Color.FromArgb(22, 27, 34);
            uiPanel4.FillColor2 = Color.FromArgb(22, 27, 34);
            uiPanel4.Font = new Font("Microsoft Sans Serif", 12F);
            uiPanel4.Location = new Point(808, 5);
            uiPanel4.Margin = new Padding(4, 5, 4, 5);
            uiPanel4.MinimumSize = new Size(1, 1);
            uiPanel4.Name = "uiPanel4";
            uiPanel4.Radius = 15;
            uiPanel4.Size = new Size(237, 171);
            uiPanel4.Style = Sunny.UI.UIStyle.Custom;
            uiPanel4.TabIndex = 1;
            uiPanel4.Text = null;
            uiPanel4.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // tableLayoutPanel5
            // 
            tableLayoutPanel5.ColumnCount = 4;
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F));
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F));
            tableLayoutPanel5.Controls.Add(lblStatName, 2, 1);
            tableLayoutPanel5.Controls.Add(lblActiveGames, 2, 2);
            tableLayoutPanel5.Controls.Add(pnlIconBg, 1, 2);
            tableLayoutPanel5.Dock = DockStyle.Fill;
            tableLayoutPanel5.Location = new Point(0, 0);
            tableLayoutPanel5.Margin = new Padding(0);
            tableLayoutPanel5.Name = "tableLayoutPanel5";
            tableLayoutPanel5.RowCount = 4;
            tableLayoutPanel5.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tableLayoutPanel5.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tableLayoutPanel5.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tableLayoutPanel5.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tableLayoutPanel5.Size = new Size(237, 171);
            tableLayoutPanel5.TabIndex = 0;
            // 
            // lblStatName
            // 
            lblStatName.AutoSize = true;
            lblStatName.BackColor = Color.Transparent;
            lblStatName.Dock = DockStyle.Bottom;
            lblStatName.Font = new Font("Segoe UI", 10F);
            lblStatName.ForeColor = Color.FromArgb(139, 148, 158);
            lblStatName.Location = new Point(28, 65);
            lblStatName.Name = "lblStatName";
            lblStatName.Size = new Size(136, 19);
            lblStatName.TabIndex = 2;
            lblStatName.Text = "الألعاب النشطة";
            lblStatName.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblActiveGames
            // 
            lblActiveGames.BackColor = Color.Transparent;
            lblActiveGames.Dock = DockStyle.Top;
            lblActiveGames.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblActiveGames.ForeColor = Color.FromArgb(230, 237, 243);
            lblActiveGames.Location = new Point(28, 84);
            lblActiveGames.Name = "lblActiveGames";
            lblActiveGames.Size = new Size(136, 39);
            lblActiveGames.TabIndex = 1;
            lblActiveGames.Text = "1";
            lblActiveGames.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlIconBg
            // 
            pnlIconBg.BackColor = Color.FromArgb(26, 26, 62);
            pnlIconBg.Controls.Add(pictureBox1);
            pnlIconBg.Dock = DockStyle.Top;
            pnlIconBg.Location = new Point(170, 87);
            pnlIconBg.Name = "pnlIconBg";
            pnlIconBg.Size = new Size(41, 32);
            pnlIconBg.TabIndex = 0;
            // 
            // pictureBox1
            // 
            pictureBox1.Dock = DockStyle.Fill;
            pictureBox1.Image = Resources.games_32;
            pictureBox1.Location = new Point(0, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(41, 32);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // uiPanel5
            // 
            uiPanel5.Controls.Add(tableLayoutPanel6);
            uiPanel5.Dock = DockStyle.Top;
            uiPanel5.FillColor = Color.FromArgb(22, 27, 34);
            uiPanel5.FillColor2 = Color.FromArgb(22, 27, 34);
            uiPanel5.Font = new Font("Microsoft Sans Serif", 12F);
            uiPanel5.Location = new Point(542, 5);
            uiPanel5.Margin = new Padding(4, 5, 4, 5);
            uiPanel5.MinimumSize = new Size(1, 1);
            uiPanel5.Name = "uiPanel5";
            uiPanel5.Radius = 15;
            uiPanel5.Size = new Size(237, 171);
            uiPanel5.Style = Sunny.UI.UIStyle.Custom;
            uiPanel5.TabIndex = 2;
            uiPanel5.Text = null;
            uiPanel5.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // tableLayoutPanel6
            // 
            tableLayoutPanel6.ColumnCount = 4;
            tableLayoutPanel6.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F));
            tableLayoutPanel6.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableLayoutPanel6.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            tableLayoutPanel6.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F));
            tableLayoutPanel6.Controls.Add(label7, 2, 1);
            tableLayoutPanel6.Controls.Add(lblTotalRooms, 2, 2);
            tableLayoutPanel6.Controls.Add(panel22, 1, 2);
            tableLayoutPanel6.Dock = DockStyle.Fill;
            tableLayoutPanel6.Location = new Point(0, 0);
            tableLayoutPanel6.Margin = new Padding(0);
            tableLayoutPanel6.Name = "tableLayoutPanel6";
            tableLayoutPanel6.RowCount = 4;
            tableLayoutPanel6.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tableLayoutPanel6.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tableLayoutPanel6.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tableLayoutPanel6.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tableLayoutPanel6.Size = new Size(237, 171);
            tableLayoutPanel6.TabIndex = 1;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.Transparent;
            label7.Dock = DockStyle.Bottom;
            label7.Font = new Font("Segoe UI", 10F);
            label7.ForeColor = Color.FromArgb(139, 148, 158);
            label7.Location = new Point(28, 65);
            label7.Name = "label7";
            label7.Size = new Size(136, 19);
            label7.TabIndex = 2;
            label7.Text = "غرف اللعب";
            label7.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTotalRooms
            // 
            lblTotalRooms.BackColor = Color.Transparent;
            lblTotalRooms.Dock = DockStyle.Top;
            lblTotalRooms.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblTotalRooms.ForeColor = Color.FromArgb(230, 237, 243);
            lblTotalRooms.Location = new Point(28, 84);
            lblTotalRooms.Name = "lblTotalRooms";
            lblTotalRooms.Size = new Size(136, 39);
            lblTotalRooms.TabIndex = 1;
            lblTotalRooms.Text = "4";
            lblTotalRooms.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panel22
            // 
            panel22.BackColor = Color.FromArgb(13, 33, 55);
            panel22.Controls.Add(pictureBox4);
            panel22.Dock = DockStyle.Top;
            panel22.Location = new Point(170, 87);
            panel22.Name = "panel22";
            panel22.Size = new Size(41, 32);
            panel22.TabIndex = 0;
            // 
            // pictureBox4
            // 
            pictureBox4.Dock = DockStyle.Fill;
            pictureBox4.Image = Resources.grid_32;
            pictureBox4.Location = new Point(0, 0);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(41, 32);
            pictureBox4.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox4.TabIndex = 0;
            pictureBox4.TabStop = false;
            // 
            // uiPanel6
            // 
            uiPanel6.Controls.Add(tableLayoutPanel7);
            uiPanel6.Dock = DockStyle.Top;
            uiPanel6.FillColor = Color.FromArgb(22, 27, 34);
            uiPanel6.FillColor2 = Color.FromArgb(22, 27, 34);
            uiPanel6.Font = new Font("Microsoft Sans Serif", 12F);
            uiPanel6.Location = new Point(276, 5);
            uiPanel6.Margin = new Padding(4, 5, 4, 5);
            uiPanel6.MinimumSize = new Size(1, 1);
            uiPanel6.Name = "uiPanel6";
            uiPanel6.Radius = 15;
            uiPanel6.Size = new Size(237, 171);
            uiPanel6.TabIndex = 3;
            uiPanel6.Text = null;
            uiPanel6.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // tableLayoutPanel7
            // 
            tableLayoutPanel7.ColumnCount = 4;
            tableLayoutPanel7.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F));
            tableLayoutPanel7.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableLayoutPanel7.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            tableLayoutPanel7.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F));
            tableLayoutPanel7.Controls.Add(label8, 2, 1);
            tableLayoutPanel7.Controls.Add(lblConnectedMembers, 2, 2);
            tableLayoutPanel7.Controls.Add(panel23, 1, 2);
            tableLayoutPanel7.Dock = DockStyle.Fill;
            tableLayoutPanel7.Location = new Point(0, 0);
            tableLayoutPanel7.Margin = new Padding(0);
            tableLayoutPanel7.Name = "tableLayoutPanel7";
            tableLayoutPanel7.RowCount = 4;
            tableLayoutPanel7.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tableLayoutPanel7.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tableLayoutPanel7.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tableLayoutPanel7.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tableLayoutPanel7.Size = new Size(237, 171);
            tableLayoutPanel7.TabIndex = 2;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.BackColor = Color.Transparent;
            label8.Dock = DockStyle.Bottom;
            label8.Font = new Font("Segoe UI", 10F);
            label8.ForeColor = Color.FromArgb(139, 148, 158);
            label8.Location = new Point(28, 65);
            label8.Name = "label8";
            label8.Size = new Size(136, 19);
            label8.TabIndex = 2;
            label8.Text = "الأعضاء المتصلون";
            label8.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblConnectedMembers
            // 
            lblConnectedMembers.BackColor = Color.Transparent;
            lblConnectedMembers.Dock = DockStyle.Top;
            lblConnectedMembers.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblConnectedMembers.ForeColor = Color.FromArgb(230, 237, 243);
            lblConnectedMembers.Location = new Point(28, 84);
            lblConnectedMembers.Name = "lblConnectedMembers";
            lblConnectedMembers.Size = new Size(136, 39);
            lblConnectedMembers.TabIndex = 1;
            lblConnectedMembers.Text = "2";
            lblConnectedMembers.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panel23
            // 
            panel23.BackColor = Color.FromArgb(13, 43, 26);
            panel23.Controls.Add(pictureBox5);
            panel23.Dock = DockStyle.Top;
            panel23.Location = new Point(170, 87);
            panel23.Name = "panel23";
            panel23.Size = new Size(41, 32);
            panel23.TabIndex = 0;
            // 
            // pictureBox5
            // 
            pictureBox5.Dock = DockStyle.Fill;
            pictureBox5.Image = Resources.Admin1_32;
            pictureBox5.Location = new Point(0, 0);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(41, 32);
            pictureBox5.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox5.TabIndex = 0;
            pictureBox5.TabStop = false;
            // 
            // uiPanel7
            // 
            uiPanel7.Controls.Add(tableLayoutPanel8);
            uiPanel7.Dock = DockStyle.Top;
            uiPanel7.FillColor = Color.FromArgb(22, 27, 34);
            uiPanel7.FillColor2 = Color.FromArgb(22, 27, 34);
            uiPanel7.Font = new Font("Microsoft Sans Serif", 12F);
            uiPanel7.Location = new Point(4, 5);
            uiPanel7.Margin = new Padding(4, 5, 4, 5);
            uiPanel7.MinimumSize = new Size(1, 1);
            uiPanel7.Name = "uiPanel7";
            uiPanel7.Radius = 15;
            uiPanel7.Size = new Size(243, 171);
            uiPanel7.TabIndex = 4;
            uiPanel7.Text = null;
            uiPanel7.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // tableLayoutPanel8
            // 
            tableLayoutPanel8.ColumnCount = 4;
            tableLayoutPanel8.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F));
            tableLayoutPanel8.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableLayoutPanel8.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            tableLayoutPanel8.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F));
            tableLayoutPanel8.Controls.Add(label4, 2, 1);
            tableLayoutPanel8.Controls.Add(lblUptime, 2, 2);
            tableLayoutPanel8.Controls.Add(panel1, 1, 2);
            tableLayoutPanel8.Dock = DockStyle.Fill;
            tableLayoutPanel8.Location = new Point(0, 0);
            tableLayoutPanel8.Margin = new Padding(0);
            tableLayoutPanel8.Name = "tableLayoutPanel8";
            tableLayoutPanel8.RowCount = 4;
            tableLayoutPanel8.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tableLayoutPanel8.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tableLayoutPanel8.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tableLayoutPanel8.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tableLayoutPanel8.Size = new Size(243, 171);
            tableLayoutPanel8.TabIndex = 3;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Dock = DockStyle.Bottom;
            label4.Font = new Font("Segoe UI", 10F);
            label4.ForeColor = Color.FromArgb(139, 148, 158);
            label4.Location = new Point(29, 65);
            label4.Name = "label4";
            label4.Size = new Size(139, 19);
            label4.TabIndex = 2;
            label4.Text = "مدة التشغيل";
            label4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblUptime
            // 
            lblUptime.BackColor = Color.Transparent;
            lblUptime.Dock = DockStyle.Top;
            lblUptime.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblUptime.ForeColor = Color.FromArgb(230, 237, 243);
            lblUptime.Location = new Point(29, 84);
            lblUptime.Name = "lblUptime";
            lblUptime.RightToLeft = RightToLeft.No;
            lblUptime.Size = new Size(139, 39);
            lblUptime.TabIndex = 1;
            lblUptime.Text = "02:15:36";
            lblUptime.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(42, 28, 13);
            panel1.Controls.Add(pictureBox10);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(174, 87);
            panel1.Name = "panel1";
            panel1.Size = new Size(42, 32);
            panel1.TabIndex = 0;
            // 
            // pictureBox10
            // 
            pictureBox10.Dock = DockStyle.Fill;
            pictureBox10.Image = Resources.Timer_32;
            pictureBox10.Location = new Point(0, 0);
            pictureBox10.Name = "pictureBox10";
            pictureBox10.Size = new Size(42, 32);
            pictureBox10.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox10.TabIndex = 0;
            pictureBox10.TabStop = false;
            // 
            // uiPanel3
            // 
            uiPanel3.Controls.Add(tableLayoutPanel3);
            uiPanel3.Dock = DockStyle.Top;
            uiPanel3.FillColor = Color.Transparent;
            uiPanel3.FillColor2 = Color.Transparent;
            uiPanel3.Font = new Font("Microsoft Sans Serif", 12F);
            uiPanel3.Location = new Point(0, 397);
            uiPanel3.Margin = new Padding(0);
            uiPanel3.MinimumSize = new Size(1, 1);
            uiPanel3.Name = "uiPanel3";
            uiPanel3.Radius = 0;
            uiPanel3.RectColor = Color.Transparent;
            uiPanel3.Size = new Size(1049, 179);
            uiPanel3.TabIndex = 11;
            uiPanel3.Text = null;
            uiPanel3.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // tableLayoutPanel3
            // 
            tableLayoutPanel3.ColumnCount = 7;
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 23.4438972F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 2.07480073F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 23.4439011F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 2.07480073F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 23.4439011F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 2.07480073F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 23.4439011F));
            tableLayoutPanel3.Controls.Add(pnlQuickCard, 0, 0);
            tableLayoutPanel3.Controls.Add(uiPanel8, 2, 0);
            tableLayoutPanel3.Controls.Add(uiPanel9, 4, 0);
            tableLayoutPanel3.Controls.Add(uiPanel10, 6, 0);
            tableLayoutPanel3.Dock = DockStyle.Fill;
            tableLayoutPanel3.Location = new Point(0, 0);
            tableLayoutPanel3.Name = "tableLayoutPanel3";
            tableLayoutPanel3.RowCount = 1;
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel3.Size = new Size(1049, 179);
            tableLayoutPanel3.TabIndex = 0;
            // 
            // pnlQuickCard
            // 
            pnlQuickCard.Controls.Add(tableLayoutPanel9);
            pnlQuickCard.Dock = DockStyle.Top;
            pnlQuickCard.FillColor = Color.FromArgb(22, 27, 34);
            pnlQuickCard.FillColor2 = Color.FromArgb(22, 27, 34);
            pnlQuickCard.Font = new Font("Microsoft Sans Serif", 12F);
            pnlQuickCard.Location = new Point(808, 5);
            pnlQuickCard.Margin = new Padding(4, 5, 4, 5);
            pnlQuickCard.MinimumSize = new Size(1, 1);
            pnlQuickCard.Name = "pnlQuickCard";
            pnlQuickCard.Radius = 15;
            pnlQuickCard.Size = new Size(237, 169);
            pnlQuickCard.Style = Sunny.UI.UIStyle.Custom;
            pnlQuickCard.TabIndex = 2;
            pnlQuickCard.Text = null;
            pnlQuickCard.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // tableLayoutPanel9
            // 
            tableLayoutPanel9.BackColor = Color.Transparent;
            tableLayoutPanel9.ColumnCount = 2;
            tableLayoutPanel9.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel9.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel9.Controls.Add(pictureBox9, 1, 0);
            tableLayoutPanel9.Controls.Add(tableLayoutPanel11, 0, 0);
            tableLayoutPanel9.Dock = DockStyle.Fill;
            tableLayoutPanel9.Location = new Point(0, 0);
            tableLayoutPanel9.Name = "tableLayoutPanel9";
            tableLayoutPanel9.Padding = new Padding(5);
            tableLayoutPanel9.RowCount = 1;
            tableLayoutPanel9.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel9.Size = new Size(237, 169);
            tableLayoutPanel9.TabIndex = 0;
            // 
            // pictureBox9
            // 
            pictureBox9.BackColor = Color.Transparent;
            pictureBox9.Dock = DockStyle.Fill;
            pictureBox9.Image = Resources.Pool1Card_Gray;
            pictureBox9.Location = new Point(5, 5);
            pictureBox9.Margin = new Padding(0);
            pictureBox9.Name = "pictureBox9";
            pictureBox9.Size = new Size(114, 159);
            pictureBox9.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox9.TabIndex = 4;
            pictureBox9.TabStop = false;
            // 
            // tableLayoutPanel11
            // 
            tableLayoutPanel11.BackColor = Color.Transparent;
            tableLayoutPanel11.ColumnCount = 3;
            tableLayoutPanel11.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 6.83760643F));
            tableLayoutPanel11.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 86.32478F));
            tableLayoutPanel11.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 6.83760643F));
            tableLayoutPanel11.Controls.Add(lblGameType, 1, 2);
            tableLayoutPanel11.Controls.Add(lblGameName, 1, 1);
            tableLayoutPanel11.Controls.Add(btnPlay, 1, 3);
            tableLayoutPanel11.Dock = DockStyle.Fill;
            tableLayoutPanel11.Location = new Point(119, 5);
            tableLayoutPanel11.Margin = new Padding(0);
            tableLayoutPanel11.Name = "tableLayoutPanel11";
            tableLayoutPanel11.RowCount = 5;
            tableLayoutPanel11.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel11.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel11.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel11.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel11.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel11.Size = new Size(113, 159);
            tableLayoutPanel11.TabIndex = 0;
            // 
            // lblGameType
            // 
            lblGameType.AutoSize = true;
            lblGameType.BackColor = Color.Transparent;
            lblGameType.Dock = DockStyle.Top;
            lblGameType.Font = new Font("Segoe UI", 9.75F);
            lblGameType.ForeColor = Color.FromArgb(139, 148, 158);
            lblGameType.Location = new Point(9, 62);
            lblGameType.Margin = new Padding(0);
            lblGameType.Name = "lblGameType";
            lblGameType.Size = new Size(97, 17);
            lblGameType.TabIndex = 2;
            lblGameType.Text = "بلياردو";
            lblGameType.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblGameName
            // 
            lblGameName.AutoSize = true;
            lblGameName.BackColor = Color.Transparent;
            lblGameName.Dock = DockStyle.Top;
            lblGameName.Font = new Font("Segoe UI", 11F);
            lblGameName.ForeColor = Color.FromArgb(230, 237, 243);
            lblGameName.Location = new Point(9, 31);
            lblGameName.Margin = new Padding(0);
            lblGameName.Name = "lblGameName";
            lblGameName.Size = new Size(97, 20);
            lblGameName.TabIndex = 1;
            lblGameName.Text = "ترابيزة 1";
            lblGameName.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnPlay
            // 
            btnPlay.Cursor = Cursors.Hand;
            btnPlay.Dock = DockStyle.Top;
            btnPlay.FillColor = Color.FromArgb(37, 99, 235);
            btnPlay.FillColor2 = Color.FromArgb(29, 78, 216);
            btnPlay.FillColorGradient = true;
            btnPlay.FillHoverColor = Color.FromArgb(59, 130, 246);
            btnPlay.FillPressColor = Color.FromArgb(30, 64, 175);
            btnPlay.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPlay.Location = new Point(9, 93);
            btnPlay.Margin = new Padding(0);
            btnPlay.MinimumSize = new Size(1, 1);
            btnPlay.Name = "btnPlay";
            btnPlay.Radius = 12;
            btnPlay.Size = new Size(97, 25);
            btnPlay.TabIndex = 12;
            btnPlay.Text = "تشغيل";
            btnPlay.TipsFont = new Font("Microsoft Sans Serif", 9F);
            // 
            // uiPanel8
            // 
            uiPanel8.Controls.Add(tableLayoutPanel10);
            uiPanel8.Dock = DockStyle.Top;
            uiPanel8.FillColor = Color.FromArgb(22, 27, 34);
            uiPanel8.FillColor2 = Color.FromArgb(22, 27, 34);
            uiPanel8.Font = new Font("Microsoft Sans Serif", 12F);
            uiPanel8.Location = new Point(542, 5);
            uiPanel8.Margin = new Padding(4, 5, 4, 5);
            uiPanel8.MinimumSize = new Size(1, 1);
            uiPanel8.Name = "uiPanel8";
            uiPanel8.Radius = 15;
            uiPanel8.Size = new Size(237, 169);
            uiPanel8.Style = Sunny.UI.UIStyle.Custom;
            uiPanel8.TabIndex = 2;
            uiPanel8.Text = null;
            uiPanel8.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // tableLayoutPanel10
            // 
            tableLayoutPanel10.BackColor = Color.Transparent;
            tableLayoutPanel10.ColumnCount = 2;
            tableLayoutPanel10.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel10.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel10.Controls.Add(pictureBox2, 1, 0);
            tableLayoutPanel10.Controls.Add(tableLayoutPanel12, 0, 0);
            tableLayoutPanel10.Dock = DockStyle.Fill;
            tableLayoutPanel10.Location = new Point(0, 0);
            tableLayoutPanel10.Name = "tableLayoutPanel10";
            tableLayoutPanel10.Padding = new Padding(5);
            tableLayoutPanel10.RowCount = 1;
            tableLayoutPanel10.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel10.Size = new Size(237, 169);
            tableLayoutPanel10.TabIndex = 0;
            // 
            // pictureBox2
            // 
            pictureBox2.BackColor = Color.Transparent;
            pictureBox2.Dock = DockStyle.Fill;
            pictureBox2.Image = Resources.PlayStation1Card_Gray;
            pictureBox2.Location = new Point(5, 5);
            pictureBox2.Margin = new Padding(0);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(114, 159);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 4;
            pictureBox2.TabStop = false;
            // 
            // tableLayoutPanel12
            // 
            tableLayoutPanel12.BackColor = Color.Transparent;
            tableLayoutPanel12.ColumnCount = 3;
            tableLayoutPanel12.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 6.83760643F));
            tableLayoutPanel12.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 86.32478F));
            tableLayoutPanel12.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 6.83760643F));
            tableLayoutPanel12.Controls.Add(uiButton1, 0, 0);
            tableLayoutPanel12.Controls.Add(label2, 1, 2);
            tableLayoutPanel12.Controls.Add(label3, 1, 1);
            tableLayoutPanel12.Controls.Add(uiButton2, 1, 3);
            tableLayoutPanel12.Dock = DockStyle.Fill;
            tableLayoutPanel12.Location = new Point(119, 5);
            tableLayoutPanel12.Margin = new Padding(0);
            tableLayoutPanel12.Name = "tableLayoutPanel12";
            tableLayoutPanel12.RowCount = 5;
            tableLayoutPanel12.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel12.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel12.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel12.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel12.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel12.Size = new Size(113, 159);
            tableLayoutPanel12.TabIndex = 0;
            // 
            // uiButton1
            // 
            uiButton1.Cursor = Cursors.Hand;
            uiButton1.FillColor = Color.FromArgb(37, 99, 235);
            uiButton1.FillColor2 = Color.FromArgb(29, 78, 216);
            uiButton1.FillColorGradient = true;
            uiButton1.FillHoverColor = Color.FromArgb(59, 130, 246);
            uiButton1.FillPressColor = Color.FromArgb(30, 64, 175);
            uiButton1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            uiButton1.Location = new Point(109, 3);
            uiButton1.MinimumSize = new Size(1, 1);
            uiButton1.Name = "uiButton1";
            uiButton1.Radius = 1;
            uiButton1.Size = new Size(1, 25);
            uiButton1.TabIndex = 13;
            uiButton1.Text = "تشغيل";
            uiButton1.TipsFont = new Font("Microsoft Sans Serif", 9F);
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Dock = DockStyle.Top;
            label2.Font = new Font("Segoe UI", 9.75F);
            label2.ForeColor = Color.FromArgb(139, 148, 158);
            label2.Location = new Point(9, 62);
            label2.Margin = new Padding(0);
            label2.Name = "label2";
            label2.Size = new Size(97, 17);
            label2.TabIndex = 2;
            label2.Text = "PS";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Dock = DockStyle.Top;
            label3.Font = new Font("Segoe UI", 11F);
            label3.ForeColor = Color.FromArgb(230, 237, 243);
            label3.Location = new Point(9, 31);
            label3.Margin = new Padding(0);
            label3.Name = "label3";
            label3.Size = new Size(97, 20);
            label3.TabIndex = 1;
            label3.Text = "جهاز 1";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // uiButton2
            // 
            uiButton2.Cursor = Cursors.Hand;
            uiButton2.Dock = DockStyle.Top;
            uiButton2.FillColor = Color.FromArgb(37, 99, 235);
            uiButton2.FillColor2 = Color.FromArgb(29, 78, 216);
            uiButton2.FillColorGradient = true;
            uiButton2.FillHoverColor = Color.FromArgb(59, 130, 246);
            uiButton2.FillPressColor = Color.FromArgb(30, 64, 175);
            uiButton2.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            uiButton2.Location = new Point(9, 93);
            uiButton2.Margin = new Padding(0);
            uiButton2.MinimumSize = new Size(1, 1);
            uiButton2.Name = "uiButton2";
            uiButton2.Radius = 12;
            uiButton2.Size = new Size(97, 25);
            uiButton2.TabIndex = 14;
            uiButton2.Text = "تشغيل";
            uiButton2.TipsFont = new Font("Microsoft Sans Serif", 9F);
            // 
            // uiPanel9
            // 
            uiPanel9.Controls.Add(tableLayoutPanel13);
            uiPanel9.Dock = DockStyle.Top;
            uiPanel9.FillColor = Color.FromArgb(22, 27, 34);
            uiPanel9.FillColor2 = Color.FromArgb(22, 27, 34);
            uiPanel9.Font = new Font("Microsoft Sans Serif", 12F);
            uiPanel9.Location = new Point(276, 5);
            uiPanel9.Margin = new Padding(4, 5, 4, 5);
            uiPanel9.MinimumSize = new Size(1, 1);
            uiPanel9.Name = "uiPanel9";
            uiPanel9.Radius = 15;
            uiPanel9.Size = new Size(237, 169);
            uiPanel9.Style = Sunny.UI.UIStyle.Custom;
            uiPanel9.TabIndex = 2;
            uiPanel9.Text = null;
            uiPanel9.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // tableLayoutPanel13
            // 
            tableLayoutPanel13.BackColor = Color.Transparent;
            tableLayoutPanel13.ColumnCount = 2;
            tableLayoutPanel13.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel13.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel13.Controls.Add(pictureBox3, 1, 0);
            tableLayoutPanel13.Controls.Add(tableLayoutPanel14, 0, 0);
            tableLayoutPanel13.Dock = DockStyle.Fill;
            tableLayoutPanel13.Location = new Point(0, 0);
            tableLayoutPanel13.Name = "tableLayoutPanel13";
            tableLayoutPanel13.Padding = new Padding(5);
            tableLayoutPanel13.RowCount = 1;
            tableLayoutPanel13.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel13.Size = new Size(237, 169);
            tableLayoutPanel13.TabIndex = 0;
            // 
            // pictureBox3
            // 
            pictureBox3.BackColor = Color.Transparent;
            pictureBox3.Dock = DockStyle.Fill;
            pictureBox3.Image = Resources.Pool1Card_Gray;
            pictureBox3.Location = new Point(5, 5);
            pictureBox3.Margin = new Padding(0);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(114, 159);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 4;
            pictureBox3.TabStop = false;
            // 
            // tableLayoutPanel14
            // 
            tableLayoutPanel14.BackColor = Color.Transparent;
            tableLayoutPanel14.ColumnCount = 3;
            tableLayoutPanel14.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 6.83760643F));
            tableLayoutPanel14.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 86.32478F));
            tableLayoutPanel14.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 6.83760643F));
            tableLayoutPanel14.Controls.Add(label5, 1, 2);
            tableLayoutPanel14.Controls.Add(label6, 1, 1);
            tableLayoutPanel14.Controls.Add(uiButton3, 1, 3);
            tableLayoutPanel14.Dock = DockStyle.Fill;
            tableLayoutPanel14.Location = new Point(119, 5);
            tableLayoutPanel14.Margin = new Padding(0);
            tableLayoutPanel14.Name = "tableLayoutPanel14";
            tableLayoutPanel14.RowCount = 5;
            tableLayoutPanel14.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel14.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel14.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel14.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel14.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel14.Size = new Size(113, 159);
            tableLayoutPanel14.TabIndex = 0;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.Dock = DockStyle.Top;
            label5.Font = new Font("Segoe UI", 9.75F);
            label5.ForeColor = Color.FromArgb(139, 148, 158);
            label5.Location = new Point(9, 62);
            label5.Margin = new Padding(0);
            label5.Name = "label5";
            label5.Size = new Size(97, 17);
            label5.TabIndex = 2;
            label5.Text = "بلياردو";
            label5.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Transparent;
            label6.Dock = DockStyle.Top;
            label6.Font = new Font("Segoe UI", 11F);
            label6.ForeColor = Color.FromArgb(230, 237, 243);
            label6.Location = new Point(9, 31);
            label6.Margin = new Padding(0);
            label6.Name = "label6";
            label6.Size = new Size(97, 20);
            label6.TabIndex = 1;
            label6.Text = "ترابيزة 2";
            label6.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // uiButton3
            // 
            uiButton3.Cursor = Cursors.Hand;
            uiButton3.Dock = DockStyle.Top;
            uiButton3.FillColor = Color.FromArgb(37, 99, 235);
            uiButton3.FillColor2 = Color.FromArgb(29, 78, 216);
            uiButton3.FillColorGradient = true;
            uiButton3.FillHoverColor = Color.FromArgb(59, 130, 246);
            uiButton3.FillPressColor = Color.FromArgb(30, 64, 175);
            uiButton3.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            uiButton3.Location = new Point(9, 93);
            uiButton3.Margin = new Padding(0);
            uiButton3.MinimumSize = new Size(1, 1);
            uiButton3.Name = "uiButton3";
            uiButton3.Radius = 12;
            uiButton3.Size = new Size(97, 25);
            uiButton3.TabIndex = 14;
            uiButton3.Text = "تشغيل";
            uiButton3.TipsFont = new Font("Microsoft Sans Serif", 9F);
            // 
            // uiPanel10
            // 
            uiPanel10.Controls.Add(tableLayoutPanel15);
            uiPanel10.Dock = DockStyle.Top;
            uiPanel10.FillColor = Color.FromArgb(22, 27, 34);
            uiPanel10.FillColor2 = Color.FromArgb(22, 27, 34);
            uiPanel10.Font = new Font("Microsoft Sans Serif", 12F);
            uiPanel10.Location = new Point(4, 5);
            uiPanel10.Margin = new Padding(4, 5, 4, 5);
            uiPanel10.MinimumSize = new Size(1, 1);
            uiPanel10.Name = "uiPanel10";
            uiPanel10.Radius = 15;
            uiPanel10.Size = new Size(243, 169);
            uiPanel10.Style = Sunny.UI.UIStyle.Custom;
            uiPanel10.TabIndex = 2;
            uiPanel10.Text = null;
            uiPanel10.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // tableLayoutPanel15
            // 
            tableLayoutPanel15.BackColor = Color.Transparent;
            tableLayoutPanel15.ColumnCount = 2;
            tableLayoutPanel15.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel15.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel15.Controls.Add(pictureBox6, 1, 0);
            tableLayoutPanel15.Controls.Add(tableLayoutPanel16, 0, 0);
            tableLayoutPanel15.Dock = DockStyle.Fill;
            tableLayoutPanel15.Location = new Point(0, 0);
            tableLayoutPanel15.Name = "tableLayoutPanel15";
            tableLayoutPanel15.Padding = new Padding(5);
            tableLayoutPanel15.RowCount = 1;
            tableLayoutPanel15.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel15.Size = new Size(243, 169);
            tableLayoutPanel15.TabIndex = 0;
            // 
            // pictureBox6
            // 
            pictureBox6.BackColor = Color.Transparent;
            pictureBox6.Dock = DockStyle.Fill;
            pictureBox6.Image = Resources.PlayStation1Card_Gray;
            pictureBox6.Location = new Point(5, 5);
            pictureBox6.Margin = new Padding(0);
            pictureBox6.Name = "pictureBox6";
            pictureBox6.Size = new Size(117, 159);
            pictureBox6.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox6.TabIndex = 4;
            pictureBox6.TabStop = false;
            // 
            // tableLayoutPanel16
            // 
            tableLayoutPanel16.BackColor = Color.Transparent;
            tableLayoutPanel16.ColumnCount = 3;
            tableLayoutPanel16.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 6.83760643F));
            tableLayoutPanel16.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 86.32478F));
            tableLayoutPanel16.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 6.83760643F));
            tableLayoutPanel16.Controls.Add(label9, 1, 2);
            tableLayoutPanel16.Controls.Add(label10, 1, 1);
            tableLayoutPanel16.Controls.Add(uiButton4, 1, 3);
            tableLayoutPanel16.Dock = DockStyle.Fill;
            tableLayoutPanel16.Location = new Point(122, 5);
            tableLayoutPanel16.Margin = new Padding(0);
            tableLayoutPanel16.Name = "tableLayoutPanel16";
            tableLayoutPanel16.RowCount = 5;
            tableLayoutPanel16.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel16.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel16.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel16.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel16.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel16.Size = new Size(116, 159);
            tableLayoutPanel16.TabIndex = 0;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.BackColor = Color.Transparent;
            label9.Dock = DockStyle.Top;
            label9.Font = new Font("Segoe UI", 9.75F);
            label9.ForeColor = Color.FromArgb(139, 148, 158);
            label9.Location = new Point(9, 62);
            label9.Margin = new Padding(0);
            label9.Name = "label9";
            label9.Size = new Size(100, 17);
            label9.TabIndex = 2;
            label9.Text = "PS";
            label9.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.BackColor = Color.Transparent;
            label10.Dock = DockStyle.Top;
            label10.Font = new Font("Segoe UI", 11F);
            label10.ForeColor = Color.FromArgb(230, 237, 243);
            label10.Location = new Point(9, 31);
            label10.Margin = new Padding(0);
            label10.Name = "label10";
            label10.Size = new Size(100, 20);
            label10.TabIndex = 1;
            label10.Text = "جهاز 2";
            label10.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // uiButton4
            // 
            uiButton4.Cursor = Cursors.Hand;
            uiButton4.Dock = DockStyle.Top;
            uiButton4.FillColor = Color.FromArgb(37, 99, 235);
            uiButton4.FillColor2 = Color.FromArgb(29, 78, 216);
            uiButton4.FillColorGradient = true;
            uiButton4.FillHoverColor = Color.FromArgb(59, 130, 246);
            uiButton4.FillPressColor = Color.FromArgb(30, 64, 175);
            uiButton4.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            uiButton4.Location = new Point(9, 93);
            uiButton4.Margin = new Padding(0);
            uiButton4.MinimumSize = new Size(1, 1);
            uiButton4.Name = "uiButton4";
            uiButton4.Radius = 12;
            uiButton4.Size = new Size(100, 25);
            uiButton4.TabIndex = 14;
            uiButton4.Text = "تشغيل";
            uiButton4.TipsFont = new Font("Microsoft Sans Serif", 9F);
            // 
            // ucControlPanel
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = Color.FromArgb(13, 17, 23);
            Controls.Add(uiPanel1);
            DoubleBuffered = true;
            ForeColor = Color.FromArgb(230, 237, 243);
            Name = "ucControlPanel";
            Padding = new Padding(20);
            RightToLeft = RightToLeft.Yes;
            Size = new Size(1089, 709);
            uiPanel1.ResumeLayout(false);
            tableLayoutPanel4.ResumeLayout(false);
            uiPanel2.ResumeLayout(false);
            tableLayoutPanel2.ResumeLayout(false);
            tableLayoutPanel2.PerformLayout();
            pnlStatsContainer.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            uiPanel4.ResumeLayout(false);
            tableLayoutPanel5.ResumeLayout(false);
            tableLayoutPanel5.PerformLayout();
            pnlIconBg.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            uiPanel5.ResumeLayout(false);
            tableLayoutPanel6.ResumeLayout(false);
            tableLayoutPanel6.PerformLayout();
            panel22.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            uiPanel6.ResumeLayout(false);
            tableLayoutPanel7.ResumeLayout(false);
            tableLayoutPanel7.PerformLayout();
            panel23.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            uiPanel7.ResumeLayout(false);
            tableLayoutPanel8.ResumeLayout(false);
            tableLayoutPanel8.PerformLayout();
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox10).EndInit();
            uiPanel3.ResumeLayout(false);
            tableLayoutPanel3.ResumeLayout(false);
            pnlQuickCard.ResumeLayout(false);
            tableLayoutPanel9.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox9).EndInit();
            tableLayoutPanel11.ResumeLayout(false);
            tableLayoutPanel11.PerformLayout();
            uiPanel8.ResumeLayout(false);
            tableLayoutPanel10.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            tableLayoutPanel12.ResumeLayout(false);
            tableLayoutPanel12.PerformLayout();
            uiPanel9.ResumeLayout(false);
            tableLayoutPanel13.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            tableLayoutPanel14.ResumeLayout(false);
            tableLayoutPanel14.PerformLayout();
            uiPanel10.ResumeLayout(false);
            tableLayoutPanel15.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox6).EndInit();
            tableLayoutPanel16.ResumeLayout(false);
            tableLayoutPanel16.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Sunny.UI.UIPanel uiPanel1;
        private Panel pnlStatsContainer;
        private TableLayoutPanel tableLayoutPanel1;
        private Label label7;
        private Label lblTotalRooms;
        private Panel panel22;
        private PictureBox pictureBox4;
        private Label label8;
        private Label lblConnectedMembers;
        private Panel panel23;
        private PictureBox pictureBox5;
        private Sunny.UI.UIPanel uiPanel2;
        private TableLayoutPanel tableLayoutPanel2;
        private Label lblWelcome;
        private Label lblSubtitle;
        private TableLayoutPanel tableLayoutPanel4;
        private Label label1;
        private Label lblStatName;
        private Label lblActiveGames;
        private Panel pnlIconBg;
        private PictureBox pictureBox1;
        private TableLayoutPanel tableLayoutPanel5;
        private TableLayoutPanel tableLayoutPanel6;
        private TableLayoutPanel tableLayoutPanel7;
        private TableLayoutPanel tableLayoutPanel8;
        private Label lblUptime;
        private Label label4;
        private Panel panel1;
        private PictureBox pictureBox10;
        private Label lblGameName;
        private Label lblGameType;
        private Sunny.UI.UIPanel uiPanel4;
        private Sunny.UI.UIPanel uiPanel5;
        private Sunny.UI.UIPanel uiPanel6;
        private Sunny.UI.UIPanel uiPanel7;
        private Sunny.UI.UIPanel uiPanel3;
        private TableLayoutPanel tableLayoutPanel3;
        private Sunny.UI.UIPanel pnlQuickCard;
        private TableLayoutPanel tableLayoutPanel9;
        private TableLayoutPanel tableLayoutPanel11;
        private PictureBox pictureBox9;
        private Sunny.UI.UIPanel uiPanel8;
        private TableLayoutPanel tableLayoutPanel10;
        private PictureBox pictureBox2;
        private TableLayoutPanel tableLayoutPanel12;
        private Label label2;
        private Label label3;
        private Sunny.UI.UIPanel uiPanel9;
        private TableLayoutPanel tableLayoutPanel13;
        private PictureBox pictureBox3;
        private TableLayoutPanel tableLayoutPanel14;
        private Label label5;
        private Label label6;
        private Sunny.UI.UIPanel uiPanel10;
        private TableLayoutPanel tableLayoutPanel15;
        private PictureBox pictureBox6;
        private TableLayoutPanel tableLayoutPanel16;
        private Label label9;
        private Label label10;
        private Sunny.UI.UIButton btnPlay;
        private Sunny.UI.UIButton uiButton1;
        private Sunny.UI.UIButton uiButton2;
        private Sunny.UI.UIButton uiButton3;
        private Sunny.UI.UIButton uiButton4;
    }
}
