using GamesClub_PL.Properties;

namespace GamesClub_PL
{
    partial class frmDashboard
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
            lblServerStatus = new Label();
            lblConnected = new Label();
            txtbMessage = new TextBox();
            lblTitle = new Label();
            pnlBroadcast = new Panel();
            btnStopAll = new Button();
            btnBroadcast = new Button();
            pnlTopbar = new Panel();
            lblClock = new Label();
            lblPageTitle = new Label();
            pictureBox1 = new PictureBox();
            btnBack = new Button();
            pnlUserDot = new Panel();
            lblUserName = new Label();
            lblAppTitle = new Label();
            pnlSidebar = new Panel();
            panel14 = new Panel();
            panel15 = new Panel();
            btnNav_Logout = new Button();
            pnlNavItem_Settings = new Panel();
            pnlIndicator_Settings = new Panel();
            btnNav_Settings = new Button();
            pnlNavItem_Reports = new Panel();
            pnlIndicator_Reports = new Panel();
            btnNav_Reports = new Button();
            pnlNavItem_Members = new Panel();
            pnlIndicator_Members = new Panel();
            btnNav_Members = new Button();
            pnlNavItem_Rooms = new Panel();
            pnlIndicator_Rooms = new Panel();
            btnNav_Rooms = new Button();
            pnlNavItem_Games = new Panel();
            pnlIndicator_Games = new Panel();
            btnNav_Games = new Button();
            pnlNavItem_ControlPanel = new Panel();
            pnlIndicator_ControlPanel = new Panel();
            btnNav_Dashboard = new Button();
            panel1 = new Panel();
            pnlContent = new Panel();
            tmrClock = new System.Windows.Forms.Timer(components);
            pnlBroadcast.SuspendLayout();
            pnlTopbar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            pnlSidebar.SuspendLayout();
            panel14.SuspendLayout();
            pnlNavItem_Settings.SuspendLayout();
            pnlNavItem_Reports.SuspendLayout();
            pnlNavItem_Members.SuspendLayout();
            pnlNavItem_Rooms.SuspendLayout();
            pnlNavItem_Games.SuspendLayout();
            pnlNavItem_ControlPanel.SuspendLayout();
            SuspendLayout();
            // 
            // lblServerStatus
            // 
            lblServerStatus.AutoSize = true;
            lblServerStatus.ForeColor = Color.LimeGreen;
            lblServerStatus.Location = new Point(61, 21);
            lblServerStatus.Name = "lblServerStatus";
            lblServerStatus.Size = new Size(144, 21);
            lblServerStatus.TabIndex = 0;
            lblServerStatus.Text = "\U0001f7e2 Server Running";
            // 
            // lblConnected
            // 
            lblConnected.AutoSize = true;
            lblConnected.ForeColor = Color.White;
            lblConnected.Location = new Point(322, 21);
            lblConnected.Name = "lblConnected";
            lblConnected.Size = new Size(101, 21);
            lblConnected.TabIndex = 0;
            lblConnected.Text = "lblConnected";
            // 
            // txtbMessage
            // 
            txtbMessage.Location = new Point(31, 11);
            txtbMessage.Name = "txtbMessage";
            txtbMessage.Size = new Size(282, 23);
            txtbMessage.TabIndex = 2;
            // 
            // lblTitle
            // 
            lblTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblTitle.AutoSize = true;
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(561, 21);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(110, 21);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "🖥️ لوحة التحكم";
            // 
            // pnlBroadcast
            // 
            pnlBroadcast.Controls.Add(btnStopAll);
            pnlBroadcast.Controls.Add(btnBroadcast);
            pnlBroadcast.Controls.Add(txtbMessage);
            pnlBroadcast.Dock = DockStyle.Bottom;
            pnlBroadcast.Location = new Point(0, 676);
            pnlBroadcast.Name = "pnlBroadcast";
            pnlBroadcast.Size = new Size(945, 50);
            pnlBroadcast.TabIndex = 4;
            // 
            // btnStopAll
            // 
            btnStopAll.Location = new Point(659, 5);
            btnStopAll.Name = "btnStopAll";
            btnStopAll.Size = new Size(116, 40);
            btnStopAll.TabIndex = 5;
            btnStopAll.Text = "⏹ Stop All";
            btnStopAll.UseVisualStyleBackColor = true;
            btnStopAll.Click += btnStopAll_Click;
            // 
            // btnBroadcast
            // 
            btnBroadcast.Location = new Point(817, 5);
            btnBroadcast.Name = "btnBroadcast";
            btnBroadcast.Size = new Size(116, 40);
            btnBroadcast.TabIndex = 5;
            btnBroadcast.Text = "📢 Send All";
            btnBroadcast.UseVisualStyleBackColor = true;
            btnBroadcast.Click += btnBroadcast_Click;
            // 
            // pnlTopbar
            // 
            pnlTopbar.BackColor = Color.FromArgb(22, 27, 34);
            pnlTopbar.Controls.Add(lblClock);
            pnlTopbar.Controls.Add(lblPageTitle);
            pnlTopbar.Controls.Add(pictureBox1);
            pnlTopbar.Controls.Add(btnBack);
            pnlTopbar.Controls.Add(pnlUserDot);
            pnlTopbar.Controls.Add(lblUserName);
            pnlTopbar.Controls.Add(lblAppTitle);
            pnlTopbar.Dock = DockStyle.Top;
            pnlTopbar.Location = new Point(0, 0);
            pnlTopbar.Name = "pnlTopbar";
            pnlTopbar.Padding = new Padding(0, 16, 0, 16);
            pnlTopbar.Size = new Size(1264, 52);
            pnlTopbar.TabIndex = 1;
            // 
            // lblClock
            // 
            lblClock.AutoSize = true;
            lblClock.BackColor = Color.Transparent;
            lblClock.ForeColor = Color.FromArgb(230, 237, 243);
            lblClock.Location = new Point(223, 20);
            lblClock.Name = "lblClock";
            lblClock.Size = new Size(68, 15);
            lblClock.TabIndex = 4;
            lblClock.Text = "10:10:03 ص";
            lblClock.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblPageTitle
            // 
            lblPageTitle.AutoSize = true;
            lblPageTitle.BackColor = Color.Transparent;
            lblPageTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblPageTitle.Location = new Point(1062, 14);
            lblPageTitle.Name = "lblPageTitle";
            lblPageTitle.Size = new Size(106, 25);
            lblPageTitle.TabIndex = 1;
            lblPageTitle.Text = "نادي الألعاب";
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(1169, 14);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(25, 25);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.Transparent;
            btnBack.Cursor = Cursors.Hand;
            btnBack.FlatAppearance.BorderColor = Color.FromArgb(48, 54, 61);
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.FlatAppearance.MouseOverBackColor = Color.FromArgb(33, 38, 45);
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Segoe UI", 10F);
            btnBack.ForeColor = Color.White;
            btnBack.Image = Resources.Arrow_big_right_24;
            btnBack.Location = new Point(1206, 10);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(50, 32);
            btnBack.TabIndex = 3;
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Visible = false;
            // 
            // pnlUserDot
            // 
            pnlUserDot.BackColor = Color.FromArgb(63, 185, 80);
            pnlUserDot.Location = new Point(137, 22);
            pnlUserDot.Name = "pnlUserDot";
            pnlUserDot.Size = new Size(8, 8);
            pnlUserDot.TabIndex = 2;
            // 
            // lblUserName
            // 
            lblUserName.BackColor = Color.Transparent;
            lblUserName.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblUserName.Location = new Point(3, 16);
            lblUserName.Name = "lblUserName";
            lblUserName.Size = new Size(120, 20);
            lblUserName.TabIndex = 1;
            lblUserName.Text = "admin";
            lblUserName.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblAppTitle
            // 
            lblAppTitle.AutoSize = true;
            lblAppTitle.BackColor = Color.Transparent;
            lblAppTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblAppTitle.Location = new Point(579, 14);
            lblAppTitle.Name = "lblAppTitle";
            lblAppTitle.Size = new Size(107, 25);
            lblAppTitle.TabIndex = 0;
            lblAppTitle.Text = "نادي الألعاب";
            // 
            // pnlSidebar
            // 
            pnlSidebar.Controls.Add(panel14);
            pnlSidebar.Controls.Add(pnlNavItem_Settings);
            pnlSidebar.Controls.Add(pnlNavItem_Reports);
            pnlSidebar.Controls.Add(pnlNavItem_Members);
            pnlSidebar.Controls.Add(pnlNavItem_Rooms);
            pnlSidebar.Controls.Add(pnlNavItem_Games);
            pnlSidebar.Controls.Add(pnlNavItem_ControlPanel);
            pnlSidebar.Controls.Add(panel1);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 52);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Padding = new Padding(8, 20, 8, 20);
            pnlSidebar.Size = new Size(175, 709);
            pnlSidebar.TabIndex = 2;
            // 
            // panel14
            // 
            panel14.Controls.Add(panel15);
            panel14.Controls.Add(btnNav_Logout);
            panel14.Dock = DockStyle.Bottom;
            panel14.Location = new Point(8, 647);
            panel14.Name = "panel14";
            panel14.Size = new Size(159, 42);
            panel14.TabIndex = 3;
            // 
            // panel15
            // 
            panel15.BackColor = Color.FromArgb(56, 139, 253);
            panel15.Dock = DockStyle.Right;
            panel15.Location = new Point(156, 0);
            panel15.Name = "panel15";
            panel15.Size = new Size(3, 42);
            panel15.TabIndex = 3;
            // 
            // btnNav_Logout
            // 
            btnNav_Logout.BackColor = Color.Transparent;
            btnNav_Logout.Cursor = Cursors.Hand;
            btnNav_Logout.Dock = DockStyle.Fill;
            btnNav_Logout.FlatAppearance.BorderSize = 0;
            btnNav_Logout.FlatAppearance.MouseOverBackColor = Color.FromArgb(42, 18, 21);
            btnNav_Logout.FlatStyle = FlatStyle.Flat;
            btnNav_Logout.Font = new Font("Segoe UI", 10F);
            btnNav_Logout.ForeColor = Color.FromArgb(248, 113, 113);
            btnNav_Logout.Image = Resources.Logout2_32;
            btnNav_Logout.ImageAlign = ContentAlignment.MiddleLeft;
            btnNav_Logout.Location = new Point(0, 0);
            btnNav_Logout.Name = "btnNav_Logout";
            btnNav_Logout.Padding = new Padding(14, 0, 16, 0);
            btnNav_Logout.Size = new Size(159, 42);
            btnNav_Logout.TabIndex = 2;
            btnNav_Logout.Tag = "Exit";
            btnNav_Logout.Text = "خروج";
            btnNav_Logout.TextAlign = ContentAlignment.MiddleLeft;
            btnNav_Logout.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnNav_Logout.UseVisualStyleBackColor = false;
            // 
            // pnlNavItem_Settings
            // 
            pnlNavItem_Settings.Controls.Add(pnlIndicator_Settings);
            pnlNavItem_Settings.Controls.Add(btnNav_Settings);
            pnlNavItem_Settings.Dock = DockStyle.Top;
            pnlNavItem_Settings.Location = new Point(8, 231);
            pnlNavItem_Settings.Name = "pnlNavItem_Settings";
            pnlNavItem_Settings.Size = new Size(159, 42);
            pnlNavItem_Settings.TabIndex = 3;
            // 
            // pnlIndicator_Settings
            // 
            pnlIndicator_Settings.BackColor = Color.FromArgb(56, 139, 253);
            pnlIndicator_Settings.Dock = DockStyle.Right;
            pnlIndicator_Settings.Location = new Point(156, 0);
            pnlIndicator_Settings.Name = "pnlIndicator_Settings";
            pnlIndicator_Settings.Size = new Size(3, 42);
            pnlIndicator_Settings.TabIndex = 3;
            pnlIndicator_Settings.Visible = false;
            // 
            // btnNav_Settings
            // 
            btnNav_Settings.BackColor = Color.Transparent;
            btnNav_Settings.Cursor = Cursors.Hand;
            btnNav_Settings.Dock = DockStyle.Fill;
            btnNav_Settings.FlatAppearance.BorderSize = 0;
            btnNav_Settings.FlatAppearance.MouseOverBackColor = Color.FromArgb(22, 27, 34);
            btnNav_Settings.FlatStyle = FlatStyle.Flat;
            btnNav_Settings.Font = new Font("Segoe UI", 10F);
            btnNav_Settings.ForeColor = Color.FromArgb(139, 148, 158);
            btnNav_Settings.Image = Resources.Settings5_32;
            btnNav_Settings.ImageAlign = ContentAlignment.MiddleLeft;
            btnNav_Settings.Location = new Point(0, 0);
            btnNav_Settings.Name = "btnNav_Settings";
            btnNav_Settings.Padding = new Padding(14, 0, 16, 0);
            btnNav_Settings.Size = new Size(159, 42);
            btnNav_Settings.TabIndex = 2;
            btnNav_Settings.Tag = "Settings";
            btnNav_Settings.Text = "الإعدادات";
            btnNav_Settings.TextAlign = ContentAlignment.MiddleLeft;
            btnNav_Settings.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnNav_Settings.UseVisualStyleBackColor = false;
            // 
            // pnlNavItem_Reports
            // 
            pnlNavItem_Reports.Controls.Add(pnlIndicator_Reports);
            pnlNavItem_Reports.Controls.Add(btnNav_Reports);
            pnlNavItem_Reports.Dock = DockStyle.Top;
            pnlNavItem_Reports.Location = new Point(8, 189);
            pnlNavItem_Reports.Name = "pnlNavItem_Reports";
            pnlNavItem_Reports.Size = new Size(159, 42);
            pnlNavItem_Reports.TabIndex = 3;
            // 
            // pnlIndicator_Reports
            // 
            pnlIndicator_Reports.BackColor = Color.FromArgb(56, 139, 253);
            pnlIndicator_Reports.Dock = DockStyle.Right;
            pnlIndicator_Reports.Location = new Point(156, 0);
            pnlIndicator_Reports.Name = "pnlIndicator_Reports";
            pnlIndicator_Reports.Size = new Size(3, 42);
            pnlIndicator_Reports.TabIndex = 3;
            pnlIndicator_Reports.Visible = false;
            // 
            // btnNav_Reports
            // 
            btnNav_Reports.BackColor = Color.Transparent;
            btnNav_Reports.Cursor = Cursors.Hand;
            btnNav_Reports.Dock = DockStyle.Fill;
            btnNav_Reports.FlatAppearance.BorderSize = 0;
            btnNav_Reports.FlatAppearance.MouseOverBackColor = Color.FromArgb(22, 27, 34);
            btnNav_Reports.FlatStyle = FlatStyle.Flat;
            btnNav_Reports.Font = new Font("Segoe UI", 10F);
            btnNav_Reports.ForeColor = Color.FromArgb(139, 148, 158);
            btnNav_Reports.Image = Resources.Report1_32;
            btnNav_Reports.ImageAlign = ContentAlignment.MiddleLeft;
            btnNav_Reports.Location = new Point(0, 0);
            btnNav_Reports.Name = "btnNav_Reports";
            btnNav_Reports.Padding = new Padding(14, 0, 16, 0);
            btnNav_Reports.Size = new Size(159, 42);
            btnNav_Reports.TabIndex = 2;
            btnNav_Reports.Tag = "Reports";
            btnNav_Reports.Text = "التقارير";
            btnNav_Reports.TextAlign = ContentAlignment.MiddleLeft;
            btnNav_Reports.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnNav_Reports.UseVisualStyleBackColor = false;
            // 
            // pnlNavItem_Members
            // 
            pnlNavItem_Members.Controls.Add(pnlIndicator_Members);
            pnlNavItem_Members.Controls.Add(btnNav_Members);
            pnlNavItem_Members.Dock = DockStyle.Top;
            pnlNavItem_Members.Location = new Point(8, 147);
            pnlNavItem_Members.Name = "pnlNavItem_Members";
            pnlNavItem_Members.Size = new Size(159, 42);
            pnlNavItem_Members.TabIndex = 3;
            // 
            // pnlIndicator_Members
            // 
            pnlIndicator_Members.BackColor = Color.FromArgb(56, 139, 253);
            pnlIndicator_Members.Dock = DockStyle.Right;
            pnlIndicator_Members.Location = new Point(156, 0);
            pnlIndicator_Members.Name = "pnlIndicator_Members";
            pnlIndicator_Members.Size = new Size(3, 42);
            pnlIndicator_Members.TabIndex = 3;
            pnlIndicator_Members.Visible = false;
            // 
            // btnNav_Members
            // 
            btnNav_Members.BackColor = Color.Transparent;
            btnNav_Members.Cursor = Cursors.Hand;
            btnNav_Members.Dock = DockStyle.Fill;
            btnNav_Members.FlatAppearance.BorderSize = 0;
            btnNav_Members.FlatAppearance.MouseOverBackColor = Color.FromArgb(22, 27, 34);
            btnNav_Members.FlatStyle = FlatStyle.Flat;
            btnNav_Members.Font = new Font("Segoe UI", 10F);
            btnNav_Members.ForeColor = Color.FromArgb(139, 148, 158);
            btnNav_Members.Image = Resources.Members3_32;
            btnNav_Members.ImageAlign = ContentAlignment.MiddleLeft;
            btnNav_Members.Location = new Point(0, 0);
            btnNav_Members.Name = "btnNav_Members";
            btnNav_Members.Padding = new Padding(14, 0, 16, 0);
            btnNav_Members.Size = new Size(159, 42);
            btnNav_Members.TabIndex = 2;
            btnNav_Members.Tag = "Members";
            btnNav_Members.Text = "الأعضاء";
            btnNav_Members.TextAlign = ContentAlignment.MiddleLeft;
            btnNav_Members.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnNav_Members.UseVisualStyleBackColor = false;
            // 
            // pnlNavItem_Rooms
            // 
            pnlNavItem_Rooms.Controls.Add(pnlIndicator_Rooms);
            pnlNavItem_Rooms.Controls.Add(btnNav_Rooms);
            pnlNavItem_Rooms.Dock = DockStyle.Top;
            pnlNavItem_Rooms.Location = new Point(8, 105);
            pnlNavItem_Rooms.Name = "pnlNavItem_Rooms";
            pnlNavItem_Rooms.Size = new Size(159, 42);
            pnlNavItem_Rooms.TabIndex = 3;
            // 
            // pnlIndicator_Rooms
            // 
            pnlIndicator_Rooms.BackColor = Color.FromArgb(56, 139, 253);
            pnlIndicator_Rooms.Dock = DockStyle.Right;
            pnlIndicator_Rooms.Location = new Point(156, 0);
            pnlIndicator_Rooms.Name = "pnlIndicator_Rooms";
            pnlIndicator_Rooms.Size = new Size(3, 42);
            pnlIndicator_Rooms.TabIndex = 3;
            pnlIndicator_Rooms.Visible = false;
            // 
            // btnNav_Rooms
            // 
            btnNav_Rooms.BackColor = Color.Transparent;
            btnNav_Rooms.Cursor = Cursors.Hand;
            btnNav_Rooms.Dock = DockStyle.Fill;
            btnNav_Rooms.FlatAppearance.BorderSize = 0;
            btnNav_Rooms.FlatAppearance.MouseOverBackColor = Color.FromArgb(22, 27, 34);
            btnNav_Rooms.FlatStyle = FlatStyle.Flat;
            btnNav_Rooms.Font = new Font("Segoe UI", 10F);
            btnNav_Rooms.ForeColor = Color.FromArgb(139, 148, 158);
            btnNav_Rooms.Image = Resources.start_32;
            btnNav_Rooms.ImageAlign = ContentAlignment.MiddleLeft;
            btnNav_Rooms.Location = new Point(0, 0);
            btnNav_Rooms.Name = "btnNav_Rooms";
            btnNav_Rooms.Padding = new Padding(14, 0, 16, 0);
            btnNav_Rooms.Size = new Size(159, 42);
            btnNav_Rooms.TabIndex = 2;
            btnNav_Rooms.Tag = "Rooms";
            btnNav_Rooms.Text = "غرف اللعب";
            btnNav_Rooms.TextAlign = ContentAlignment.MiddleLeft;
            btnNav_Rooms.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnNav_Rooms.UseVisualStyleBackColor = false;
            // 
            // pnlNavItem_Games
            // 
            pnlNavItem_Games.Controls.Add(pnlIndicator_Games);
            pnlNavItem_Games.Controls.Add(btnNav_Games);
            pnlNavItem_Games.Dock = DockStyle.Top;
            pnlNavItem_Games.Location = new Point(8, 63);
            pnlNavItem_Games.Name = "pnlNavItem_Games";
            pnlNavItem_Games.Size = new Size(159, 42);
            pnlNavItem_Games.TabIndex = 3;
            // 
            // pnlIndicator_Games
            // 
            pnlIndicator_Games.BackColor = Color.FromArgb(56, 139, 253);
            pnlIndicator_Games.Dock = DockStyle.Right;
            pnlIndicator_Games.Location = new Point(156, 0);
            pnlIndicator_Games.Name = "pnlIndicator_Games";
            pnlIndicator_Games.Size = new Size(3, 42);
            pnlIndicator_Games.TabIndex = 3;
            pnlIndicator_Games.Visible = false;
            // 
            // btnNav_Games
            // 
            btnNav_Games.BackColor = Color.Transparent;
            btnNav_Games.Cursor = Cursors.Hand;
            btnNav_Games.Dock = DockStyle.Fill;
            btnNav_Games.FlatAppearance.BorderSize = 0;
            btnNav_Games.FlatAppearance.MouseOverBackColor = Color.FromArgb(22, 27, 34);
            btnNav_Games.FlatStyle = FlatStyle.Flat;
            btnNav_Games.Font = new Font("Segoe UI", 10F);
            btnNav_Games.ForeColor = Color.FromArgb(139, 148, 158);
            btnNav_Games.Image = Resources.games_32;
            btnNav_Games.ImageAlign = ContentAlignment.MiddleLeft;
            btnNav_Games.Location = new Point(0, 0);
            btnNav_Games.Name = "btnNav_Games";
            btnNav_Games.Padding = new Padding(14, 0, 16, 0);
            btnNav_Games.Size = new Size(159, 42);
            btnNav_Games.TabIndex = 2;
            btnNav_Games.Tag = "Games";
            btnNav_Games.Text = "الألعاب";
            btnNav_Games.TextAlign = ContentAlignment.MiddleLeft;
            btnNav_Games.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnNav_Games.UseVisualStyleBackColor = false;
            // 
            // pnlNavItem_ControlPanel
            // 
            pnlNavItem_ControlPanel.Controls.Add(pnlIndicator_ControlPanel);
            pnlNavItem_ControlPanel.Controls.Add(btnNav_Dashboard);
            pnlNavItem_ControlPanel.Dock = DockStyle.Top;
            pnlNavItem_ControlPanel.Location = new Point(8, 21);
            pnlNavItem_ControlPanel.Name = "pnlNavItem_ControlPanel";
            pnlNavItem_ControlPanel.Size = new Size(159, 42);
            pnlNavItem_ControlPanel.TabIndex = 3;
            // 
            // pnlIndicator_ControlPanel
            // 
            pnlIndicator_ControlPanel.BackColor = Color.FromArgb(56, 139, 253);
            pnlIndicator_ControlPanel.Dock = DockStyle.Right;
            pnlIndicator_ControlPanel.Location = new Point(156, 0);
            pnlIndicator_ControlPanel.Name = "pnlIndicator_ControlPanel";
            pnlIndicator_ControlPanel.Size = new Size(3, 42);
            pnlIndicator_ControlPanel.TabIndex = 3;
            pnlIndicator_ControlPanel.Visible = false;
            // 
            // btnNav_Dashboard
            // 
            btnNav_Dashboard.BackColor = Color.Transparent;
            btnNav_Dashboard.Cursor = Cursors.Hand;
            btnNav_Dashboard.Dock = DockStyle.Fill;
            btnNav_Dashboard.FlatAppearance.BorderSize = 0;
            btnNav_Dashboard.FlatAppearance.MouseOverBackColor = Color.FromArgb(22, 27, 34);
            btnNav_Dashboard.FlatStyle = FlatStyle.Flat;
            btnNav_Dashboard.Font = new Font("Segoe UI", 10F);
            btnNav_Dashboard.ForeColor = Color.FromArgb(139, 148, 158);
            btnNav_Dashboard.Image = Resources.start_32;
            btnNav_Dashboard.ImageAlign = ContentAlignment.MiddleLeft;
            btnNav_Dashboard.Location = new Point(0, 0);
            btnNav_Dashboard.Name = "btnNav_Dashboard";
            btnNav_Dashboard.Padding = new Padding(14, 0, 16, 0);
            btnNav_Dashboard.Size = new Size(159, 42);
            btnNav_Dashboard.TabIndex = 2;
            btnNav_Dashboard.Tag = "Dashboard";
            btnNav_Dashboard.Text = "لوحة التحكم";
            btnNav_Dashboard.TextAlign = ContentAlignment.MiddleLeft;
            btnNav_Dashboard.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnNav_Dashboard.UseVisualStyleBackColor = false;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(33, 38, 45);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(8, 20);
            panel1.Name = "panel1";
            panel1.Size = new Size(159, 1);
            panel1.TabIndex = 1;
            // 
            // pnlContent
            // 
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(175, 52);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(1089, 709);
            pnlContent.TabIndex = 3;
            // 
            // tmrClock
            // 
            tmrClock.Enabled = true;
            tmrClock.Interval = 1000;
            tmrClock.Tick += tmrClock_Tick;
            // 
            // frmDashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(13, 17, 23);
            ClientSize = new Size(1264, 761);
            Controls.Add(pnlContent);
            Controls.Add(pnlSidebar);
            Controls.Add(pnlTopbar);
            Font = new Font("Segoe UI", 9F);
            ForeColor = Color.FromArgb(230, 237, 243);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            KeyPreview = true;
            MaximizeBox = false;
            Name = "frmDashboard";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            ShowIcon = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "نادي الألعاب - لوحة التحكم";
            Load += frmDashboard_Load;
            pnlBroadcast.ResumeLayout(false);
            pnlBroadcast.PerformLayout();
            pnlTopbar.ResumeLayout(false);
            pnlTopbar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            pnlSidebar.ResumeLayout(false);
            panel14.ResumeLayout(false);
            pnlNavItem_Settings.ResumeLayout(false);
            pnlNavItem_Reports.ResumeLayout(false);
            pnlNavItem_Members.ResumeLayout(false);
            pnlNavItem_Rooms.ResumeLayout(false);
            pnlNavItem_Games.ResumeLayout(false);
            pnlNavItem_ControlPanel.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label lblServerStatus;
        private Label lblConnected;
        private TextBox txtbMessage;
        private Label lblTitle;
        private Panel pnlBroadcast;
        private Button btnStopAll;
        private Button btnBroadcast;
        private Panel pnlTopbar;
        private Label lblAppTitle;
        private Label lblUserName;
        private Panel pnlUserDot;
        private Button btnBack;
        private Panel pnlSidebar;
        private Label lblPageTitle;
        private PictureBox pictureBox1;
        private Panel panel1;
        private Button btnNav_Dashboard;
        private Panel pnlNavItem_ControlPanel;
        private Panel pnlIndicator_ControlPanel;
        private Panel pnlNavItem_Games;
        private Panel pnlIndicator_Games;
        private Button btnNav_Games;
        private Panel panel14;
        private Panel panel15;
        private Button btnNav_Logout;
        private Panel pnlNavItem_Settings;
        private Panel pnlIndicator_Settings;
        private Button btnNav_Settings;
        private Panel pnlNavItem_Reports;
        private Panel pnlIndicator_Reports;
        private Button btnNav_Reports;
        private Panel pnlNavItem_Members;
        private Panel pnlIndicator_Members;
        private Button btnNav_Members;
        private Panel pnlNavItem_Rooms;
        private Panel pnlIndicator_Rooms;
        private Button btnNav_Rooms;
        private Panel pnlContent;
        private Label lblClock;
        private System.Windows.Forms.Timer tmrClock;
    }
}