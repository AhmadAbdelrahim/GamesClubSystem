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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmDashboard));
            lblServerStatus = new Label();
            lblConnected = new Label();
            txtbMessage = new TextBox();
            lblTitle = new Label();
            pnlBroadcast = new Panel();
            btnStopAll = new Button();
            btnBroadcast = new Button();
            lblPageTitle = new Label();
            btnBack = new Button();
            pnlUserDot = new Panel();
            lblUserName = new Label();
            tmrClock = new System.Windows.Forms.Timer(components);
            uiTableLayoutPanel1 = new Sunny.UI.UITableLayoutPanel();
            uiTableLayoutPanel2 = new Sunny.UI.UITableLayoutPanel();
            pnlContent = new Sunny.UI.UIPanel();
            uiTableLayoutPanel5 = new Sunny.UI.UITableLayoutPanel();
            uiTableLayoutPanel6 = new Sunny.UI.UITableLayoutPanel();
            uiFlowLayoutPanel1 = new Sunny.UI.UIFlowLayoutPanel();
            lblClock = new Label();
            uiTableLayoutPanel3 = new Sunny.UI.UITableLayoutPanel();
            pnlSidebar = new Sunny.UI.UIPanel();
            uiTableLayoutPanel4 = new Sunny.UI.UITableLayoutPanel();
            uiPanel15 = new Sunny.UI.UIPanel();
            pnlNavItem_Logout = new Sunny.UI.UITableLayoutPanel();
            pnlIndicator_Logout = new Sunny.UI.UIPanel();
            btnNav_Logout = new Button();
            uiPanel13 = new Sunny.UI.UIPanel();
            pnlNavItem_Settings = new Sunny.UI.UITableLayoutPanel();
            pnlIndicator_Settings = new Sunny.UI.UIPanel();
            btnNav_Settings = new Button();
            uiPanel9 = new Sunny.UI.UIPanel();
            pnlNavItem_Reports = new Sunny.UI.UITableLayoutPanel();
            pnlIndicator_Reports = new Sunny.UI.UIPanel();
            btnNav_Reports = new Button();
            uiPanel7 = new Sunny.UI.UIPanel();
            pnlNavItem_Members = new Sunny.UI.UITableLayoutPanel();
            pnlIndicator_Members = new Sunny.UI.UIPanel();
            btnNav_Members = new Button();
            uiPanel5 = new Sunny.UI.UIPanel();
            pnlNavItem_Rooms = new Sunny.UI.UITableLayoutPanel();
            pnlIndicator_Rooms = new Sunny.UI.UIPanel();
            btnNav_Rooms = new Button();
            uiPanel4 = new Sunny.UI.UIPanel();
            pnlNavItem_Games = new Sunny.UI.UITableLayoutPanel();
            pnlIndicator_Games = new Sunny.UI.UIPanel();
            btnNav_Games = new Button();
            uiPanel3 = new Sunny.UI.UIPanel();
            pnlNavItem_ControlPanel = new Sunny.UI.UITableLayoutPanel();
            pnlIndicator_ControlPanel = new Sunny.UI.UIPanel();
            btnNav_Dashboard = new Button();
            uiPanel2 = new Sunny.UI.UIPanel();
            uiLabel2 = new Sunny.UI.UILabel();
            uiLabel1 = new Sunny.UI.UILabel();
            pnlBroadcast.SuspendLayout();
            uiTableLayoutPanel1.SuspendLayout();
            uiTableLayoutPanel2.SuspendLayout();
            uiTableLayoutPanel5.SuspendLayout();
            uiTableLayoutPanel6.SuspendLayout();
            uiFlowLayoutPanel1.SuspendLayout();
            uiTableLayoutPanel3.SuspendLayout();
            pnlSidebar.SuspendLayout();
            uiTableLayoutPanel4.SuspendLayout();
            uiPanel15.SuspendLayout();
            pnlNavItem_Logout.SuspendLayout();
            uiPanel13.SuspendLayout();
            pnlNavItem_Settings.SuspendLayout();
            uiPanel9.SuspendLayout();
            pnlNavItem_Reports.SuspendLayout();
            uiPanel7.SuspendLayout();
            pnlNavItem_Members.SuspendLayout();
            uiPanel5.SuspendLayout();
            pnlNavItem_Rooms.SuspendLayout();
            uiPanel4.SuspendLayout();
            pnlNavItem_Games.SuspendLayout();
            uiPanel3.SuspendLayout();
            pnlNavItem_ControlPanel.SuspendLayout();
            uiPanel2.SuspendLayout();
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
            // 
            // btnBroadcast
            // 
            btnBroadcast.Location = new Point(817, 5);
            btnBroadcast.Name = "btnBroadcast";
            btnBroadcast.Size = new Size(116, 40);
            btnBroadcast.TabIndex = 5;
            btnBroadcast.Text = "📢 Send All";
            btnBroadcast.UseVisualStyleBackColor = true;
            // 
            // lblPageTitle
            // 
            lblPageTitle.AutoSize = true;
            lblPageTitle.BackColor = Color.Transparent;
            lblPageTitle.Dock = DockStyle.Left;
            lblPageTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblPageTitle.ForeColor = Color.White;
            lblPageTitle.Location = new Point(969, 0);
            lblPageTitle.Margin = new Padding(0);
            lblPageTitle.Name = "lblPageTitle";
            lblPageTitle.Size = new Size(86, 60);
            lblPageTitle.TabIndex = 1;
            lblPageTitle.Text = "نادي الألعاب";
            lblPageTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnBack
            // 
            btnBack.AutoSize = true;
            btnBack.BackColor = Color.Transparent;
            btnBack.Cursor = Cursors.Hand;
            btnBack.Dock = DockStyle.Fill;
            btnBack.FlatAppearance.BorderColor = Color.FromArgb(48, 54, 61);
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.FlatAppearance.MouseOverBackColor = Color.FromArgb(33, 38, 45);
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Segoe UI", 10F);
            btnBack.ForeColor = Color.White;
            btnBack.Image = Resources.Arrow_big_right_24;
            btnBack.Location = new Point(1058, 3);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(26, 54);
            btnBack.TabIndex = 3;
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Visible = false;
            // 
            // pnlUserDot
            // 
            pnlUserDot.BackColor = Color.FromArgb(63, 185, 80);
            pnlUserDot.Dock = DockStyle.Top;
            pnlUserDot.Location = new Point(133, 7);
            pnlUserDot.Margin = new Padding(3, 7, 3, 7);
            pnlUserDot.Name = "pnlUserDot";
            pnlUserDot.Size = new Size(9, 12);
            pnlUserDot.TabIndex = 2;
            // 
            // lblUserName
            // 
            lblUserName.BackColor = Color.Transparent;
            lblUserName.Dock = DockStyle.Top;
            lblUserName.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblUserName.ForeColor = Color.Gray;
            lblUserName.Location = new Point(2, 2);
            lblUserName.Margin = new Padding(0);
            lblUserName.Name = "lblUserName";
            lblUserName.Size = new Size(126, 26);
            lblUserName.TabIndex = 1;
            lblUserName.Text = "admin";
            lblUserName.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tmrClock
            // 
            tmrClock.Enabled = true;
            tmrClock.Interval = 1000;
            // 
            // uiTableLayoutPanel1
            // 
            uiTableLayoutPanel1.ColumnCount = 2;
            uiTableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 17.0967751F));
            uiTableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 82.90323F));
            uiTableLayoutPanel1.Controls.Add(uiTableLayoutPanel2, 1, 0);
            uiTableLayoutPanel1.Controls.Add(uiTableLayoutPanel3, 0, 0);
            uiTableLayoutPanel1.Dock = DockStyle.Fill;
            uiTableLayoutPanel1.Location = new Point(0, 0);
            uiTableLayoutPanel1.Margin = new Padding(0);
            uiTableLayoutPanel1.Name = "uiTableLayoutPanel1";
            uiTableLayoutPanel1.RowCount = 1;
            uiTableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            uiTableLayoutPanel1.Size = new Size(1311, 736);
            uiTableLayoutPanel1.TabIndex = 4;
            uiTableLayoutPanel1.TagString = null;
            // 
            // uiTableLayoutPanel2
            // 
            uiTableLayoutPanel2.ColumnCount = 1;
            uiTableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            uiTableLayoutPanel2.Controls.Add(pnlContent, 0, 1);
            uiTableLayoutPanel2.Controls.Add(uiTableLayoutPanel5, 0, 0);
            uiTableLayoutPanel2.Dock = DockStyle.Fill;
            uiTableLayoutPanel2.Location = new Point(0, 0);
            uiTableLayoutPanel2.Margin = new Padding(0);
            uiTableLayoutPanel2.Name = "uiTableLayoutPanel2";
            uiTableLayoutPanel2.RowCount = 2;
            uiTableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 8.152174F));
            uiTableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 91.8478241F));
            uiTableLayoutPanel2.Size = new Size(1087, 736);
            uiTableLayoutPanel2.TabIndex = 0;
            uiTableLayoutPanel2.TagString = null;
            // 
            // pnlContent
            // 
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.FillColor = Color.FromArgb(22, 27, 34);
            pnlContent.Font = new Font("Microsoft Sans Serif", 12F);
            pnlContent.Location = new Point(0, 60);
            pnlContent.Margin = new Padding(0);
            pnlContent.MinimumSize = new Size(1, 1);
            pnlContent.Name = "pnlContent";
            pnlContent.Radius = 20;
            pnlContent.RectColor = Color.Transparent;
            pnlContent.Size = new Size(1087, 676);
            pnlContent.TabIndex = 5;
            pnlContent.Text = null;
            pnlContent.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // uiTableLayoutPanel5
            // 
            uiTableLayoutPanel5.ColumnCount = 3;
            uiTableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 6.15384626F));
            uiTableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 93.84615F));
            uiTableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 567F));
            uiTableLayoutPanel5.Controls.Add(btnBack, 0, 0);
            uiTableLayoutPanel5.Controls.Add(lblPageTitle, 1, 0);
            uiTableLayoutPanel5.Controls.Add(uiTableLayoutPanel6, 2, 0);
            uiTableLayoutPanel5.Dock = DockStyle.Fill;
            uiTableLayoutPanel5.Location = new Point(0, 0);
            uiTableLayoutPanel5.Margin = new Padding(0);
            uiTableLayoutPanel5.Name = "uiTableLayoutPanel5";
            uiTableLayoutPanel5.RowCount = 1;
            uiTableLayoutPanel5.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            uiTableLayoutPanel5.Size = new Size(1087, 60);
            uiTableLayoutPanel5.TabIndex = 6;
            uiTableLayoutPanel5.TagString = null;
            // 
            // uiTableLayoutPanel6
            // 
            uiTableLayoutPanel6.ColumnCount = 3;
            uiTableLayoutPanel6.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 96.5675049F));
            uiTableLayoutPanel6.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 3.43249416F));
            uiTableLayoutPanel6.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 129F));
            uiTableLayoutPanel6.Controls.Add(pnlUserDot, 1, 0);
            uiTableLayoutPanel6.Controls.Add(uiFlowLayoutPanel1, 2, 0);
            uiTableLayoutPanel6.Dock = DockStyle.Fill;
            uiTableLayoutPanel6.Location = new Point(0, 0);
            uiTableLayoutPanel6.Margin = new Padding(0);
            uiTableLayoutPanel6.Name = "uiTableLayoutPanel6";
            uiTableLayoutPanel6.RowCount = 1;
            uiTableLayoutPanel6.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            uiTableLayoutPanel6.Size = new Size(567, 60);
            uiTableLayoutPanel6.TabIndex = 4;
            uiTableLayoutPanel6.TagString = null;
            // 
            // uiFlowLayoutPanel1
            // 
            uiFlowLayoutPanel1.Controls.Add(lblClock);
            uiFlowLayoutPanel1.Controls.Add(lblUserName);
            uiFlowLayoutPanel1.Dock = DockStyle.Fill;
            uiFlowLayoutPanel1.FillColor = Color.Transparent;
            uiFlowLayoutPanel1.FlowDirection = FlowDirection.BottomUp;
            uiFlowLayoutPanel1.Font = new Font("Microsoft Sans Serif", 12F);
            uiFlowLayoutPanel1.Location = new Point(0, 0);
            uiFlowLayoutPanel1.Margin = new Padding(0);
            uiFlowLayoutPanel1.MinimumSize = new Size(1, 1);
            uiFlowLayoutPanel1.Name = "uiFlowLayoutPanel1";
            uiFlowLayoutPanel1.Padding = new Padding(2);
            uiFlowLayoutPanel1.RectColor = Color.Transparent;
            uiFlowLayoutPanel1.ShowText = false;
            uiFlowLayoutPanel1.Size = new Size(130, 60);
            uiFlowLayoutPanel1.TabIndex = 3;
            uiFlowLayoutPanel1.Text = "uiFlowLayoutPanel1";
            uiFlowLayoutPanel1.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // lblClock
            // 
            lblClock.AutoSize = true;
            lblClock.BackColor = Color.Transparent;
            lblClock.Dock = DockStyle.Top;
            lblClock.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblClock.ForeColor = Color.Gray;
            lblClock.Location = new Point(2, 28);
            lblClock.Margin = new Padding(0);
            lblClock.Name = "lblClock";
            lblClock.Size = new Size(77, 17);
            lblClock.TabIndex = 5;
            lblClock.Text = "10:10:03 ص";
            lblClock.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // uiTableLayoutPanel3
            // 
            uiTableLayoutPanel3.ColumnCount = 1;
            uiTableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            uiTableLayoutPanel3.Controls.Add(pnlSidebar, 0, 1);
            uiTableLayoutPanel3.Controls.Add(uiPanel2, 0, 0);
            uiTableLayoutPanel3.Dock = DockStyle.Fill;
            uiTableLayoutPanel3.Location = new Point(1090, 3);
            uiTableLayoutPanel3.Name = "uiTableLayoutPanel3";
            uiTableLayoutPanel3.RowCount = 2;
            uiTableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 7.68211937F));
            uiTableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 92.31788F));
            uiTableLayoutPanel3.Size = new Size(218, 730);
            uiTableLayoutPanel3.TabIndex = 1;
            uiTableLayoutPanel3.TagString = null;
            // 
            // pnlSidebar
            // 
            pnlSidebar.Controls.Add(uiTableLayoutPanel4);
            pnlSidebar.Dock = DockStyle.Fill;
            pnlSidebar.FillColor = Color.FromArgb(22, 26, 33);
            pnlSidebar.Font = new Font("Microsoft Sans Serif", 12F);
            pnlSidebar.Location = new Point(4, 61);
            pnlSidebar.Margin = new Padding(4, 5, 4, 5);
            pnlSidebar.MinimumSize = new Size(1, 1);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Padding = new Padding(10);
            pnlSidebar.Radius = 20;
            pnlSidebar.RectColor = Color.Transparent;
            pnlSidebar.Size = new Size(210, 664);
            pnlSidebar.TabIndex = 6;
            pnlSidebar.Text = null;
            pnlSidebar.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // uiTableLayoutPanel4
            // 
            uiTableLayoutPanel4.BackColor = Color.Transparent;
            uiTableLayoutPanel4.ColumnCount = 1;
            uiTableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            uiTableLayoutPanel4.Controls.Add(uiPanel15, 0, 6);
            uiTableLayoutPanel4.Controls.Add(uiPanel13, 0, 5);
            uiTableLayoutPanel4.Controls.Add(uiPanel9, 0, 4);
            uiTableLayoutPanel4.Controls.Add(uiPanel7, 0, 3);
            uiTableLayoutPanel4.Controls.Add(uiPanel5, 0, 2);
            uiTableLayoutPanel4.Controls.Add(uiPanel4, 0, 1);
            uiTableLayoutPanel4.Controls.Add(uiPanel3, 0, 0);
            uiTableLayoutPanel4.Dock = DockStyle.Fill;
            uiTableLayoutPanel4.Location = new Point(10, 10);
            uiTableLayoutPanel4.Margin = new Padding(0);
            uiTableLayoutPanel4.Name = "uiTableLayoutPanel4";
            uiTableLayoutPanel4.RowCount = 8;
            uiTableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
            uiTableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
            uiTableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
            uiTableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
            uiTableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
            uiTableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
            uiTableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
            uiTableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 30F));
            uiTableLayoutPanel4.Size = new Size(190, 644);
            uiTableLayoutPanel4.TabIndex = 0;
            uiTableLayoutPanel4.TagString = null;
            // 
            // uiPanel15
            // 
            uiPanel15.BackColor = Color.Transparent;
            uiPanel15.Controls.Add(pnlNavItem_Logout);
            uiPanel15.Dock = DockStyle.Fill;
            uiPanel15.FillColor = Color.Transparent;
            uiPanel15.Font = new Font("Microsoft Sans Serif", 12F);
            uiPanel15.Location = new Point(0, 384);
            uiPanel15.Margin = new Padding(0);
            uiPanel15.MinimumSize = new Size(1, 1);
            uiPanel15.Name = "uiPanel15";
            uiPanel15.Radius = 1;
            uiPanel15.RectColor = Color.Transparent;
            uiPanel15.Size = new Size(190, 64);
            uiPanel15.TabIndex = 11;
            uiPanel15.Text = null;
            uiPanel15.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // pnlNavItem_Logout
            // 
            pnlNavItem_Logout.ColumnCount = 2;
            pnlNavItem_Logout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 5.64102554F));
            pnlNavItem_Logout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 94.35897F));
            pnlNavItem_Logout.Controls.Add(pnlIndicator_Logout, 0, 0);
            pnlNavItem_Logout.Controls.Add(btnNav_Logout, 1, 0);
            pnlNavItem_Logout.Dock = DockStyle.Fill;
            pnlNavItem_Logout.Location = new Point(0, 0);
            pnlNavItem_Logout.Name = "pnlNavItem_Logout";
            pnlNavItem_Logout.RowCount = 1;
            pnlNavItem_Logout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            pnlNavItem_Logout.Size = new Size(190, 64);
            pnlNavItem_Logout.TabIndex = 0;
            pnlNavItem_Logout.TagString = null;
            // 
            // pnlIndicator_Logout
            // 
            pnlIndicator_Logout.BackColor = Color.FromArgb(56, 139, 253);
            pnlIndicator_Logout.Dock = DockStyle.Fill;
            pnlIndicator_Logout.FillColor = Color.FromArgb(56, 139, 253);
            pnlIndicator_Logout.Font = new Font("Microsoft Sans Serif", 12F);
            pnlIndicator_Logout.Location = new Point(182, 2);
            pnlIndicator_Logout.Margin = new Padding(2);
            pnlIndicator_Logout.MinimumSize = new Size(1, 1);
            pnlIndicator_Logout.Name = "pnlIndicator_Logout";
            pnlIndicator_Logout.Radius = 1;
            pnlIndicator_Logout.Size = new Size(6, 60);
            pnlIndicator_Logout.TabIndex = 5;
            pnlIndicator_Logout.Text = null;
            pnlIndicator_Logout.TextAlignment = ContentAlignment.MiddleCenter;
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
            btnNav_Logout.Location = new Point(3, 3);
            btnNav_Logout.Name = "btnNav_Logout";
            btnNav_Logout.Padding = new Padding(14, 0, 16, 0);
            btnNav_Logout.Size = new Size(174, 58);
            btnNav_Logout.TabIndex = 2;
            btnNav_Logout.Tag = "Exit";
            btnNav_Logout.Text = "خروج";
            btnNav_Logout.TextAlign = ContentAlignment.MiddleLeft;
            btnNav_Logout.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnNav_Logout.UseVisualStyleBackColor = false;
            // 
            // uiPanel13
            // 
            uiPanel13.BackColor = Color.Transparent;
            uiPanel13.Controls.Add(pnlNavItem_Settings);
            uiPanel13.Dock = DockStyle.Fill;
            uiPanel13.FillColor = Color.Transparent;
            uiPanel13.Font = new Font("Microsoft Sans Serif", 12F);
            uiPanel13.Location = new Point(0, 320);
            uiPanel13.Margin = new Padding(0);
            uiPanel13.MinimumSize = new Size(1, 1);
            uiPanel13.Name = "uiPanel13";
            uiPanel13.Radius = 1;
            uiPanel13.RectColor = Color.Transparent;
            uiPanel13.Size = new Size(190, 64);
            uiPanel13.TabIndex = 10;
            uiPanel13.Text = null;
            uiPanel13.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // pnlNavItem_Settings
            // 
            pnlNavItem_Settings.ColumnCount = 2;
            pnlNavItem_Settings.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 5.64102554F));
            pnlNavItem_Settings.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 94.35897F));
            pnlNavItem_Settings.Controls.Add(pnlIndicator_Settings, 0, 0);
            pnlNavItem_Settings.Controls.Add(btnNav_Settings, 1, 0);
            pnlNavItem_Settings.Dock = DockStyle.Fill;
            pnlNavItem_Settings.Location = new Point(0, 0);
            pnlNavItem_Settings.Name = "pnlNavItem_Settings";
            pnlNavItem_Settings.RowCount = 1;
            pnlNavItem_Settings.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            pnlNavItem_Settings.Size = new Size(190, 64);
            pnlNavItem_Settings.TabIndex = 0;
            pnlNavItem_Settings.TagString = null;
            // 
            // pnlIndicator_Settings
            // 
            pnlIndicator_Settings.BackColor = Color.FromArgb(56, 139, 253);
            pnlIndicator_Settings.Dock = DockStyle.Fill;
            pnlIndicator_Settings.FillColor = Color.FromArgb(56, 139, 253);
            pnlIndicator_Settings.Font = new Font("Microsoft Sans Serif", 12F);
            pnlIndicator_Settings.Location = new Point(182, 2);
            pnlIndicator_Settings.Margin = new Padding(2);
            pnlIndicator_Settings.MinimumSize = new Size(1, 1);
            pnlIndicator_Settings.Name = "pnlIndicator_Settings";
            pnlIndicator_Settings.Radius = 1;
            pnlIndicator_Settings.Size = new Size(6, 60);
            pnlIndicator_Settings.TabIndex = 5;
            pnlIndicator_Settings.Text = null;
            pnlIndicator_Settings.TextAlignment = ContentAlignment.MiddleCenter;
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
            btnNav_Settings.Location = new Point(3, 3);
            btnNav_Settings.Name = "btnNav_Settings";
            btnNav_Settings.Padding = new Padding(14, 0, 16, 0);
            btnNav_Settings.Size = new Size(174, 58);
            btnNav_Settings.TabIndex = 2;
            btnNav_Settings.Tag = "Settings";
            btnNav_Settings.Text = "الإعدادات";
            btnNav_Settings.TextAlign = ContentAlignment.MiddleLeft;
            btnNav_Settings.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnNav_Settings.UseVisualStyleBackColor = false;
            // 
            // uiPanel9
            // 
            uiPanel9.BackColor = Color.Transparent;
            uiPanel9.Controls.Add(pnlNavItem_Reports);
            uiPanel9.Dock = DockStyle.Fill;
            uiPanel9.FillColor = Color.Transparent;
            uiPanel9.Font = new Font("Microsoft Sans Serif", 12F);
            uiPanel9.Location = new Point(0, 256);
            uiPanel9.Margin = new Padding(0);
            uiPanel9.MinimumSize = new Size(1, 1);
            uiPanel9.Name = "uiPanel9";
            uiPanel9.Radius = 1;
            uiPanel9.RectColor = Color.Transparent;
            uiPanel9.Size = new Size(190, 64);
            uiPanel9.TabIndex = 9;
            uiPanel9.Text = null;
            uiPanel9.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // pnlNavItem_Reports
            // 
            pnlNavItem_Reports.ColumnCount = 2;
            pnlNavItem_Reports.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 5.64102554F));
            pnlNavItem_Reports.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 94.35897F));
            pnlNavItem_Reports.Controls.Add(pnlIndicator_Reports, 0, 0);
            pnlNavItem_Reports.Controls.Add(btnNav_Reports, 1, 0);
            pnlNavItem_Reports.Dock = DockStyle.Fill;
            pnlNavItem_Reports.Location = new Point(0, 0);
            pnlNavItem_Reports.Name = "pnlNavItem_Reports";
            pnlNavItem_Reports.RowCount = 1;
            pnlNavItem_Reports.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            pnlNavItem_Reports.Size = new Size(190, 64);
            pnlNavItem_Reports.TabIndex = 0;
            pnlNavItem_Reports.TagString = null;
            // 
            // pnlIndicator_Reports
            // 
            pnlIndicator_Reports.BackColor = Color.FromArgb(56, 139, 253);
            pnlIndicator_Reports.Dock = DockStyle.Fill;
            pnlIndicator_Reports.FillColor = Color.FromArgb(56, 139, 253);
            pnlIndicator_Reports.Font = new Font("Microsoft Sans Serif", 12F);
            pnlIndicator_Reports.Location = new Point(182, 2);
            pnlIndicator_Reports.Margin = new Padding(2);
            pnlIndicator_Reports.MinimumSize = new Size(1, 1);
            pnlIndicator_Reports.Name = "pnlIndicator_Reports";
            pnlIndicator_Reports.Radius = 1;
            pnlIndicator_Reports.Size = new Size(6, 60);
            pnlIndicator_Reports.TabIndex = 5;
            pnlIndicator_Reports.Text = null;
            pnlIndicator_Reports.TextAlignment = ContentAlignment.MiddleCenter;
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
            btnNav_Reports.Location = new Point(3, 3);
            btnNav_Reports.Name = "btnNav_Reports";
            btnNav_Reports.Padding = new Padding(14, 0, 16, 0);
            btnNav_Reports.Size = new Size(174, 58);
            btnNav_Reports.TabIndex = 2;
            btnNav_Reports.Tag = "Reports";
            btnNav_Reports.Text = "التقارير";
            btnNav_Reports.TextAlign = ContentAlignment.MiddleLeft;
            btnNav_Reports.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnNav_Reports.UseVisualStyleBackColor = false;
            // 
            // uiPanel7
            // 
            uiPanel7.BackColor = Color.Transparent;
            uiPanel7.Controls.Add(pnlNavItem_Members);
            uiPanel7.Dock = DockStyle.Fill;
            uiPanel7.FillColor = Color.Transparent;
            uiPanel7.Font = new Font("Microsoft Sans Serif", 12F);
            uiPanel7.Location = new Point(0, 192);
            uiPanel7.Margin = new Padding(0);
            uiPanel7.MinimumSize = new Size(1, 1);
            uiPanel7.Name = "uiPanel7";
            uiPanel7.Radius = 1;
            uiPanel7.RectColor = Color.Transparent;
            uiPanel7.Size = new Size(190, 64);
            uiPanel7.TabIndex = 8;
            uiPanel7.Text = null;
            uiPanel7.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // pnlNavItem_Members
            // 
            pnlNavItem_Members.ColumnCount = 2;
            pnlNavItem_Members.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 5.64102554F));
            pnlNavItem_Members.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 94.35897F));
            pnlNavItem_Members.Controls.Add(pnlIndicator_Members, 0, 0);
            pnlNavItem_Members.Controls.Add(btnNav_Members, 1, 0);
            pnlNavItem_Members.Dock = DockStyle.Fill;
            pnlNavItem_Members.Location = new Point(0, 0);
            pnlNavItem_Members.Name = "pnlNavItem_Members";
            pnlNavItem_Members.RowCount = 1;
            pnlNavItem_Members.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            pnlNavItem_Members.Size = new Size(190, 64);
            pnlNavItem_Members.TabIndex = 0;
            pnlNavItem_Members.TagString = null;
            // 
            // pnlIndicator_Members
            // 
            pnlIndicator_Members.BackColor = Color.FromArgb(56, 139, 253);
            pnlIndicator_Members.Dock = DockStyle.Fill;
            pnlIndicator_Members.FillColor = Color.FromArgb(56, 139, 253);
            pnlIndicator_Members.Font = new Font("Microsoft Sans Serif", 12F);
            pnlIndicator_Members.Location = new Point(182, 2);
            pnlIndicator_Members.Margin = new Padding(2);
            pnlIndicator_Members.MinimumSize = new Size(1, 1);
            pnlIndicator_Members.Name = "pnlIndicator_Members";
            pnlIndicator_Members.Radius = 1;
            pnlIndicator_Members.Size = new Size(6, 60);
            pnlIndicator_Members.TabIndex = 5;
            pnlIndicator_Members.Text = null;
            pnlIndicator_Members.TextAlignment = ContentAlignment.MiddleCenter;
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
            btnNav_Members.Location = new Point(3, 3);
            btnNav_Members.Name = "btnNav_Members";
            btnNav_Members.Padding = new Padding(14, 0, 16, 0);
            btnNav_Members.Size = new Size(174, 58);
            btnNav_Members.TabIndex = 2;
            btnNav_Members.Tag = "Members";
            btnNav_Members.Text = "الأعضاء";
            btnNav_Members.TextAlign = ContentAlignment.MiddleLeft;
            btnNav_Members.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnNav_Members.UseVisualStyleBackColor = false;
            // 
            // uiPanel5
            // 
            uiPanel5.BackColor = Color.Transparent;
            uiPanel5.Controls.Add(pnlNavItem_Rooms);
            uiPanel5.Dock = DockStyle.Fill;
            uiPanel5.FillColor = Color.Transparent;
            uiPanel5.Font = new Font("Microsoft Sans Serif", 12F);
            uiPanel5.Location = new Point(0, 128);
            uiPanel5.Margin = new Padding(0);
            uiPanel5.MinimumSize = new Size(1, 1);
            uiPanel5.Name = "uiPanel5";
            uiPanel5.Radius = 1;
            uiPanel5.RectColor = Color.Transparent;
            uiPanel5.Size = new Size(190, 64);
            uiPanel5.TabIndex = 7;
            uiPanel5.Text = null;
            uiPanel5.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // pnlNavItem_Rooms
            // 
            pnlNavItem_Rooms.ColumnCount = 2;
            pnlNavItem_Rooms.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 5.64102554F));
            pnlNavItem_Rooms.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 94.35897F));
            pnlNavItem_Rooms.Controls.Add(pnlIndicator_Rooms, 0, 0);
            pnlNavItem_Rooms.Controls.Add(btnNav_Rooms, 1, 0);
            pnlNavItem_Rooms.Dock = DockStyle.Fill;
            pnlNavItem_Rooms.Location = new Point(0, 0);
            pnlNavItem_Rooms.Name = "pnlNavItem_Rooms";
            pnlNavItem_Rooms.RowCount = 1;
            pnlNavItem_Rooms.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            pnlNavItem_Rooms.Size = new Size(190, 64);
            pnlNavItem_Rooms.TabIndex = 0;
            pnlNavItem_Rooms.TagString = null;
            // 
            // pnlIndicator_Rooms
            // 
            pnlIndicator_Rooms.BackColor = Color.FromArgb(56, 139, 253);
            pnlIndicator_Rooms.Dock = DockStyle.Fill;
            pnlIndicator_Rooms.FillColor = Color.FromArgb(56, 139, 253);
            pnlIndicator_Rooms.Font = new Font("Microsoft Sans Serif", 12F);
            pnlIndicator_Rooms.Location = new Point(182, 2);
            pnlIndicator_Rooms.Margin = new Padding(2);
            pnlIndicator_Rooms.MinimumSize = new Size(1, 1);
            pnlIndicator_Rooms.Name = "pnlIndicator_Rooms";
            pnlIndicator_Rooms.Radius = 1;
            pnlIndicator_Rooms.Size = new Size(6, 60);
            pnlIndicator_Rooms.TabIndex = 5;
            pnlIndicator_Rooms.Text = null;
            pnlIndicator_Rooms.TextAlignment = ContentAlignment.MiddleCenter;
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
            btnNav_Rooms.Location = new Point(3, 3);
            btnNav_Rooms.Name = "btnNav_Rooms";
            btnNav_Rooms.Padding = new Padding(14, 0, 16, 0);
            btnNav_Rooms.Size = new Size(174, 58);
            btnNav_Rooms.TabIndex = 2;
            btnNav_Rooms.Tag = "Rooms";
            btnNav_Rooms.Text = "غرف اللعب";
            btnNav_Rooms.TextAlign = ContentAlignment.MiddleLeft;
            btnNav_Rooms.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnNav_Rooms.UseVisualStyleBackColor = false;
            // 
            // uiPanel4
            // 
            uiPanel4.BackColor = Color.Transparent;
            uiPanel4.Controls.Add(pnlNavItem_Games);
            uiPanel4.Dock = DockStyle.Fill;
            uiPanel4.FillColor = Color.Transparent;
            uiPanel4.Font = new Font("Microsoft Sans Serif", 12F);
            uiPanel4.Location = new Point(0, 64);
            uiPanel4.Margin = new Padding(0);
            uiPanel4.MinimumSize = new Size(1, 1);
            uiPanel4.Name = "uiPanel4";
            uiPanel4.Radius = 1;
            uiPanel4.RectColor = Color.Transparent;
            uiPanel4.Size = new Size(190, 64);
            uiPanel4.TabIndex = 6;
            uiPanel4.Text = null;
            uiPanel4.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // pnlNavItem_Games
            // 
            pnlNavItem_Games.ColumnCount = 2;
            pnlNavItem_Games.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 5.64102554F));
            pnlNavItem_Games.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 94.35897F));
            pnlNavItem_Games.Controls.Add(pnlIndicator_Games, 0, 0);
            pnlNavItem_Games.Controls.Add(btnNav_Games, 1, 0);
            pnlNavItem_Games.Dock = DockStyle.Fill;
            pnlNavItem_Games.Location = new Point(0, 0);
            pnlNavItem_Games.Name = "pnlNavItem_Games";
            pnlNavItem_Games.RowCount = 1;
            pnlNavItem_Games.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            pnlNavItem_Games.Size = new Size(190, 64);
            pnlNavItem_Games.TabIndex = 0;
            pnlNavItem_Games.TagString = null;
            // 
            // pnlIndicator_Games
            // 
            pnlIndicator_Games.BackColor = Color.FromArgb(56, 139, 253);
            pnlIndicator_Games.Dock = DockStyle.Fill;
            pnlIndicator_Games.FillColor = Color.FromArgb(56, 139, 253);
            pnlIndicator_Games.Font = new Font("Microsoft Sans Serif", 12F);
            pnlIndicator_Games.Location = new Point(182, 2);
            pnlIndicator_Games.Margin = new Padding(2);
            pnlIndicator_Games.MinimumSize = new Size(1, 1);
            pnlIndicator_Games.Name = "pnlIndicator_Games";
            pnlIndicator_Games.Radius = 1;
            pnlIndicator_Games.Size = new Size(6, 60);
            pnlIndicator_Games.TabIndex = 5;
            pnlIndicator_Games.Text = null;
            pnlIndicator_Games.TextAlignment = ContentAlignment.MiddleCenter;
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
            btnNav_Games.Location = new Point(3, 3);
            btnNav_Games.Name = "btnNav_Games";
            btnNav_Games.Padding = new Padding(14, 0, 16, 0);
            btnNav_Games.Size = new Size(174, 58);
            btnNav_Games.TabIndex = 2;
            btnNav_Games.Tag = "Games";
            btnNav_Games.Text = "الألعاب";
            btnNav_Games.TextAlign = ContentAlignment.MiddleLeft;
            btnNav_Games.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnNav_Games.UseVisualStyleBackColor = false;
            // 
            // uiPanel3
            // 
            uiPanel3.BackColor = Color.Transparent;
            uiPanel3.Controls.Add(pnlNavItem_ControlPanel);
            uiPanel3.Dock = DockStyle.Fill;
            uiPanel3.FillColor = Color.Transparent;
            uiPanel3.Font = new Font("Microsoft Sans Serif", 12F);
            uiPanel3.Location = new Point(0, 0);
            uiPanel3.Margin = new Padding(0);
            uiPanel3.MinimumSize = new Size(1, 1);
            uiPanel3.Name = "uiPanel3";
            uiPanel3.Radius = 1;
            uiPanel3.RectColor = Color.Transparent;
            uiPanel3.Size = new Size(190, 64);
            uiPanel3.TabIndex = 5;
            uiPanel3.Text = null;
            uiPanel3.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // pnlNavItem_ControlPanel
            // 
            pnlNavItem_ControlPanel.ColumnCount = 2;
            pnlNavItem_ControlPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 5.64102554F));
            pnlNavItem_ControlPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 94.35897F));
            pnlNavItem_ControlPanel.Controls.Add(pnlIndicator_ControlPanel, 0, 0);
            pnlNavItem_ControlPanel.Controls.Add(btnNav_Dashboard, 1, 0);
            pnlNavItem_ControlPanel.Dock = DockStyle.Fill;
            pnlNavItem_ControlPanel.Location = new Point(0, 0);
            pnlNavItem_ControlPanel.Name = "pnlNavItem_ControlPanel";
            pnlNavItem_ControlPanel.RowCount = 1;
            pnlNavItem_ControlPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            pnlNavItem_ControlPanel.Size = new Size(190, 64);
            pnlNavItem_ControlPanel.TabIndex = 0;
            pnlNavItem_ControlPanel.TagString = null;
            // 
            // pnlIndicator_ControlPanel
            // 
            pnlIndicator_ControlPanel.BackColor = Color.FromArgb(56, 139, 253);
            pnlIndicator_ControlPanel.Dock = DockStyle.Fill;
            pnlIndicator_ControlPanel.FillColor = Color.FromArgb(56, 139, 253);
            pnlIndicator_ControlPanel.Font = new Font("Microsoft Sans Serif", 12F);
            pnlIndicator_ControlPanel.Location = new Point(182, 2);
            pnlIndicator_ControlPanel.Margin = new Padding(2);
            pnlIndicator_ControlPanel.MinimumSize = new Size(1, 1);
            pnlIndicator_ControlPanel.Name = "pnlIndicator_ControlPanel";
            pnlIndicator_ControlPanel.Radius = 1;
            pnlIndicator_ControlPanel.Size = new Size(6, 60);
            pnlIndicator_ControlPanel.TabIndex = 5;
            pnlIndicator_ControlPanel.Text = null;
            pnlIndicator_ControlPanel.TextAlignment = ContentAlignment.MiddleCenter;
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
            btnNav_Dashboard.Location = new Point(3, 3);
            btnNav_Dashboard.Name = "btnNav_Dashboard";
            btnNav_Dashboard.Padding = new Padding(14, 0, 16, 0);
            btnNav_Dashboard.Size = new Size(174, 58);
            btnNav_Dashboard.TabIndex = 2;
            btnNav_Dashboard.Tag = "Dashboard";
            btnNav_Dashboard.Text = "لوحة التحكم";
            btnNav_Dashboard.TextAlign = ContentAlignment.MiddleLeft;
            btnNav_Dashboard.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnNav_Dashboard.UseVisualStyleBackColor = false;
            // 
            // uiPanel2
            // 
            uiPanel2.Controls.Add(uiLabel2);
            uiPanel2.Controls.Add(uiLabel1);
            uiPanel2.Dock = DockStyle.Fill;
            uiPanel2.FillColor = Color.Transparent;
            uiPanel2.Font = new Font("Microsoft Sans Serif", 12F);
            uiPanel2.Location = new Point(4, 5);
            uiPanel2.Margin = new Padding(4, 5, 4, 5);
            uiPanel2.MinimumSize = new Size(1, 1);
            uiPanel2.Name = "uiPanel2";
            uiPanel2.RectColor = Color.Transparent;
            uiPanel2.Size = new Size(210, 46);
            uiPanel2.TabIndex = 7;
            uiPanel2.Text = null;
            uiPanel2.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // uiLabel2
            // 
            uiLabel2.Dock = DockStyle.Top;
            uiLabel2.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            uiLabel2.ForeColor = Color.Gray;
            uiLabel2.Location = new Point(0, 23);
            uiLabel2.Name = "uiLabel2";
            uiLabel2.Size = new Size(210, 23);
            uiLabel2.TabIndex = 0;
            uiLabel2.Text = "لوحة الإدارة";
            uiLabel2.TextAlign = ContentAlignment.TopCenter;
            // 
            // uiLabel1
            // 
            uiLabel1.Dock = DockStyle.Top;
            uiLabel1.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            uiLabel1.ForeColor = Color.Silver;
            uiLabel1.Location = new Point(0, 0);
            uiLabel1.Name = "uiLabel1";
            uiLabel1.Size = new Size(210, 23);
            uiLabel1.TabIndex = 0;
            uiLabel1.Text = "نادي الألعاب";
            uiLabel1.TextAlign = ContentAlignment.TopCenter;
            // 
            // frmDashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(13, 17, 23);
            ClientSize = new Size(1311, 736);
            Controls.Add(uiTableLayoutPanel1);
            DoubleBuffered = true;
            Font = new Font("Segoe UI", 9F);
            ForeColor = Color.FromArgb(230, 237, 243);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            Icon = (Icon)resources.GetObject("$this.Icon");
            KeyPreview = true;
            Name = "frmDashboard";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "نادي الألعاب - لوحة التحكم";
            Load += frmDashboard_Load;
            pnlBroadcast.ResumeLayout(false);
            pnlBroadcast.PerformLayout();
            uiTableLayoutPanel1.ResumeLayout(false);
            uiTableLayoutPanel2.ResumeLayout(false);
            uiTableLayoutPanel5.ResumeLayout(false);
            uiTableLayoutPanel5.PerformLayout();
            uiTableLayoutPanel6.ResumeLayout(false);
            uiFlowLayoutPanel1.ResumeLayout(false);
            uiFlowLayoutPanel1.PerformLayout();
            uiTableLayoutPanel3.ResumeLayout(false);
            pnlSidebar.ResumeLayout(false);
            uiTableLayoutPanel4.ResumeLayout(false);
            uiPanel15.ResumeLayout(false);
            pnlNavItem_Logout.ResumeLayout(false);
            uiPanel13.ResumeLayout(false);
            pnlNavItem_Settings.ResumeLayout(false);
            uiPanel9.ResumeLayout(false);
            pnlNavItem_Reports.ResumeLayout(false);
            uiPanel7.ResumeLayout(false);
            pnlNavItem_Members.ResumeLayout(false);
            uiPanel5.ResumeLayout(false);
            pnlNavItem_Rooms.ResumeLayout(false);
            uiPanel4.ResumeLayout(false);
            pnlNavItem_Games.ResumeLayout(false);
            uiPanel3.ResumeLayout(false);
            pnlNavItem_ControlPanel.ResumeLayout(false);
            uiPanel2.ResumeLayout(false);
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
        private Label lblUserName;
        private Panel pnlUserDot;
        private Button btnBack;
        private Label lblPageTitle;
        private System.Windows.Forms.Timer tmrClock;
        private Sunny.UI.UITableLayoutPanel uiTableLayoutPanel1;
        private Sunny.UI.UITableLayoutPanel uiTableLayoutPanel2;
        private Sunny.UI.UIPanel pnlContent;
        private Sunny.UI.UITableLayoutPanel uiTableLayoutPanel3;
        private Sunny.UI.UIPanel pnlSidebar;
        private Sunny.UI.UITableLayoutPanel uiTableLayoutPanel4;
        private Sunny.UI.UIPanel uiPanel15;
        private Sunny.UI.UITableLayoutPanel pnlNavItem_Logout;
        private Sunny.UI.UIPanel pnlIndicator_Logout;
        private Button btnNav_Logout;
        private Sunny.UI.UIPanel uiPanel13;
        private Sunny.UI.UITableLayoutPanel pnlNavItem_Settings;
        private Sunny.UI.UIPanel pnlIndicator_Settings;
        private Button btnNav_Settings;
        private Sunny.UI.UIPanel uiPanel9;
        private Sunny.UI.UITableLayoutPanel pnlNavItem_Reports;
        private Sunny.UI.UIPanel pnlIndicator_Reports;
        private Button btnNav_Reports;
        private Sunny.UI.UIPanel uiPanel7;
        private Sunny.UI.UITableLayoutPanel pnlNavItem_Members;
        private Sunny.UI.UIPanel pnlIndicator_Members;
        private Button btnNav_Members;
        private Sunny.UI.UIPanel uiPanel5;
        private Sunny.UI.UITableLayoutPanel pnlNavItem_Rooms;
        private Sunny.UI.UIPanel pnlIndicator_Rooms;
        private Button btnNav_Rooms;
        private Sunny.UI.UIPanel uiPanel4;
        private Sunny.UI.UITableLayoutPanel pnlNavItem_Games;
        private Sunny.UI.UIPanel pnlIndicator_Games;
        private Button btnNav_Games;
        private Sunny.UI.UIPanel uiPanel3;
        private Sunny.UI.UITableLayoutPanel pnlNavItem_ControlPanel;
        private Sunny.UI.UIPanel pnlIndicator_ControlPanel;
        private Button btnNav_Dashboard;      
        private Sunny.UI.UITableLayoutPanel uiTableLayoutPanel10;
        private Sunny.UI.UIPanel uiPanel2;
        private Sunny.UI.UILabel uiLabel2;
        private Sunny.UI.UILabel uiLabel1;
        private Sunny.UI.UITableLayoutPanel uiTableLayoutPanel5;
        private Sunny.UI.UITableLayoutPanel uiTableLayoutPanel6;
        private Sunny.UI.UIFlowLayoutPanel uiFlowLayoutPanel1;
        private Label lblClock;
    }
}