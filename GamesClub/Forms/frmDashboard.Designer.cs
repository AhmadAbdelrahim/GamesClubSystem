
using GamesClub.Properties;

namespace GamesClub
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
            lblTitle = new Label();
            lblPageTitle = new Label();
            btnBack = new Button();
            tmrClock = new System.Windows.Forms.Timer(components);
            uiTableLayoutPanel1 = new Sunny.UI.UITableLayoutPanel();
            uiTableLayoutPanel2 = new Sunny.UI.UITableLayoutPanel();
            pnlBroadcast = new Panel();
            uiTableLayoutPanel8 = new Sunny.UI.UITableLayoutPanel();
            txtbMessage = new Sunny.UI.UITextBox();
            btnBroadcast = new Sunny.UI.UIButton();
            btnStopAll = new Sunny.UI.UIButton();
            uiTableLayoutPanel5 = new Sunny.UI.UITableLayoutPanel();
            uiTableLayoutPanel6 = new Sunny.UI.UITableLayoutPanel();
            pnlUserDot = new Panel();
            lblUserName = new Label();
            lblClock = new Label();
            uiTableLayoutPanel7 = new Sunny.UI.UITableLayoutPanel();
            separator9 = new ReaLTaiizor.Controls.Separator();
            pnlContent = new Panel();
            uiTableLayoutPanel3 = new Sunny.UI.UITableLayoutPanel();
            pnlSidebar = new Sunny.UI.UIPanel();
            uiTableLayoutPanel4 = new Sunny.UI.UITableLayoutPanel();
            pnlNavItem_ControlPanel = new Sunny.UI.UITableLayoutPanel();
            pnlIndicator_ControlPanel = new Sunny.UI.UIPanel();
            btnNav_Dashboard = new Button();
            pnlNavItem_Logout = new Sunny.UI.UITableLayoutPanel();
            pnlIndicator_Logout = new Sunny.UI.UIPanel();
            btnNav_Logout = new Button();
            pnlNavItem_Settings = new Sunny.UI.UITableLayoutPanel();
            pnlIndicator_Settings = new Sunny.UI.UIPanel();
            btnNav_Settings = new Button();
            pnlNavItem_Reports = new Sunny.UI.UITableLayoutPanel();
            pnlIndicator_Reports = new Sunny.UI.UIPanel();
            btnNav_Reports = new Button();
            pnlNavItem_Members = new Sunny.UI.UITableLayoutPanel();
            pnlIndicator_Members = new Sunny.UI.UIPanel();
            btnNav_Members = new Button();
            pnlNavItem_Rooms = new Sunny.UI.UITableLayoutPanel();
            pnlIndicator_Rooms = new Sunny.UI.UIPanel();
            btnNav_Rooms = new Button();
            pnlNavItem_Games = new Sunny.UI.UITableLayoutPanel();
            pnlIndicator_Games = new Sunny.UI.UIPanel();
            btnNav_Games = new Button();
            uiPanel2 = new Sunny.UI.UIPanel();
            uiLabel2 = new Sunny.UI.UILabel();
            uiLabel1 = new Sunny.UI.UILabel();
            uiTableLayoutPanel1.SuspendLayout();
            uiTableLayoutPanel2.SuspendLayout();
            pnlBroadcast.SuspendLayout();
            uiTableLayoutPanel8.SuspendLayout();
            uiTableLayoutPanel5.SuspendLayout();
            uiTableLayoutPanel6.SuspendLayout();
            uiTableLayoutPanel7.SuspendLayout();
            uiTableLayoutPanel3.SuspendLayout();
            pnlSidebar.SuspendLayout();
            uiTableLayoutPanel4.SuspendLayout();
            pnlNavItem_ControlPanel.SuspendLayout();
            pnlNavItem_Logout.SuspendLayout();
            pnlNavItem_Settings.SuspendLayout();
            pnlNavItem_Reports.SuspendLayout();
            pnlNavItem_Members.SuspendLayout();
            pnlNavItem_Rooms.SuspendLayout();
            pnlNavItem_Games.SuspendLayout();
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
            // lblPageTitle
            // 
            lblPageTitle.AutoSize = true;
            lblPageTitle.BackColor = Color.Transparent;
            lblPageTitle.Dock = DockStyle.Left;
            lblPageTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblPageTitle.ForeColor = Color.White;
            lblPageTitle.Location = new Point(966, 0);
            lblPageTitle.Margin = new Padding(0);
            lblPageTitle.Name = "lblPageTitle";
            lblPageTitle.Size = new Size(86, 55);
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
            btnBack.Image = Resources.Arrow_big_right_241;
            btnBack.Location = new Point(1055, 3);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(29, 49);
            btnBack.TabIndex = 3;
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Visible = false;
            // 
            // tmrClock
            // 
            tmrClock.Enabled = true;
            tmrClock.Interval = 1000;
            tmrClock.Tick += tmrClock_Tick;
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
            uiTableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            uiTableLayoutPanel2.Controls.Add(uiTableLayoutPanel5, 0, 0);
            uiTableLayoutPanel2.Controls.Add(uiTableLayoutPanel7, 0, 1);
            uiTableLayoutPanel2.Controls.Add(pnlBroadcast, 0, 3);
            uiTableLayoutPanel2.Dock = DockStyle.Fill;
            uiTableLayoutPanel2.Location = new Point(0, 0);
            uiTableLayoutPanel2.Margin = new Padding(0);
            uiTableLayoutPanel2.Name = "uiTableLayoutPanel2";
            uiTableLayoutPanel2.RowCount = 4;
            uiTableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));
            uiTableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            uiTableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 10F));
            uiTableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 55F));
            uiTableLayoutPanel2.Size = new Size(1087, 736);
            uiTableLayoutPanel2.TabIndex = 0;
            uiTableLayoutPanel2.TagString = null;
            // 
            // pnlBroadcast
            // 
            pnlBroadcast.Controls.Add(uiTableLayoutPanel8);
            pnlBroadcast.Dock = DockStyle.Fill;
            pnlBroadcast.Location = new Point(3, 684);
            pnlBroadcast.Name = "pnlBroadcast";
            pnlBroadcast.Size = new Size(1081, 49);
            pnlBroadcast.TabIndex = 8;
            // 
            // uiTableLayoutPanel8
            // 
            uiTableLayoutPanel8.ColumnCount = 3;
            uiTableLayoutPanel8.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120F));
            uiTableLayoutPanel8.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120F));
            uiTableLayoutPanel8.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            uiTableLayoutPanel8.Controls.Add(txtbMessage, 2, 0);
            uiTableLayoutPanel8.Controls.Add(btnBroadcast, 0, 0);
            uiTableLayoutPanel8.Controls.Add(btnStopAll, 1, 0);
            uiTableLayoutPanel8.Dock = DockStyle.Fill;
            uiTableLayoutPanel8.Location = new Point(0, 0);
            uiTableLayoutPanel8.Name = "uiTableLayoutPanel8";
            uiTableLayoutPanel8.RowCount = 1;
            uiTableLayoutPanel8.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            uiTableLayoutPanel8.Size = new Size(1081, 49);
            uiTableLayoutPanel8.TabIndex = 0;
            uiTableLayoutPanel8.TagString = null;
            // 
            // txtbMessage
            // 
            txtbMessage.Dock = DockStyle.Fill;
            txtbMessage.FillColor = Color.FromArgb(22, 27, 34);
            txtbMessage.Font = new Font("Segoe UI", 10F);
            txtbMessage.ForeColor = Color.FromArgb(230, 237, 243);
            txtbMessage.Location = new Point(5, 5);
            txtbMessage.Margin = new Padding(5);
            txtbMessage.MinimumSize = new Size(1, 16);
            txtbMessage.Name = "txtbMessage";
            txtbMessage.Padding = new Padding(5);
            txtbMessage.Radius = 15;
            txtbMessage.ShowText = false;
            txtbMessage.Size = new Size(831, 39);
            txtbMessage.TabIndex = 0;
            txtbMessage.TextAlignment = ContentAlignment.MiddleLeft;
            txtbMessage.Watermark = "";
            // 
            // btnBroadcast
            // 
            btnBroadcast.Cursor = Cursors.Hand;
            btnBroadcast.Dock = DockStyle.Fill;
            btnBroadcast.FillColor = Color.FromArgb(37, 99, 235);
            btnBroadcast.FillHoverColor = Color.FromArgb(59, 130, 246);
            btnBroadcast.FillPressColor = Color.FromArgb(29, 78, 216);
            btnBroadcast.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnBroadcast.Location = new Point(966, 5);
            btnBroadcast.Margin = new Padding(5);
            btnBroadcast.MinimumSize = new Size(1, 1);
            btnBroadcast.Name = "btnBroadcast";
            btnBroadcast.Radius = 4;
            btnBroadcast.Size = new Size(110, 39);
            btnBroadcast.TabIndex = 3;
            btnBroadcast.Text = "📢 إرسال الكل";
            btnBroadcast.TipsFont = new Font("Microsoft Sans Serif", 9F);
            // 
            // btnStopAll
            // 
            btnStopAll.Cursor = Cursors.Hand;
            btnStopAll.Dock = DockStyle.Fill;
            btnStopAll.FillColor = Color.FromArgb(185, 28, 28);
            btnStopAll.FillHoverColor = Color.FromArgb(220, 38, 38);
            btnStopAll.FillPressColor = Color.FromArgb(153, 27, 27);
            btnStopAll.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnStopAll.Location = new Point(846, 5);
            btnStopAll.Margin = new Padding(5);
            btnStopAll.MinimumSize = new Size(1, 1);
            btnStopAll.Name = "btnStopAll";
            btnStopAll.Radius = 4;
            btnStopAll.Size = new Size(110, 39);
            btnStopAll.TabIndex = 3;
            btnStopAll.Text = "⏹ إيقاف الكل";
            btnStopAll.TipsFont = new Font("Microsoft Sans Serif", 9F);
            // 
            // uiTableLayoutPanel5
            // 
            uiTableLayoutPanel5.ColumnCount = 3;
            uiTableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 6.730769F));
            uiTableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 93.26923F));
            uiTableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 567F));
            uiTableLayoutPanel5.Controls.Add(btnBack, 0, 0);
            uiTableLayoutPanel5.Controls.Add(lblPageTitle, 1, 0);
            uiTableLayoutPanel5.Controls.Add(uiTableLayoutPanel6, 2, 0);
            uiTableLayoutPanel5.Dock = DockStyle.Top;
            uiTableLayoutPanel5.Location = new Point(0, 0);
            uiTableLayoutPanel5.Margin = new Padding(0);
            uiTableLayoutPanel5.Name = "uiTableLayoutPanel5";
            uiTableLayoutPanel5.RowCount = 1;
            uiTableLayoutPanel5.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            uiTableLayoutPanel5.Size = new Size(1087, 55);
            uiTableLayoutPanel5.TabIndex = 6;
            uiTableLayoutPanel5.TagString = null;
            // 
            // uiTableLayoutPanel6
            // 
            uiTableLayoutPanel6.ColumnCount = 3;
            uiTableLayoutPanel6.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 95.2646255F));
            uiTableLayoutPanel6.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 4.735376F));
            uiTableLayoutPanel6.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 207F));
            uiTableLayoutPanel6.Controls.Add(pnlUserDot, 1, 1);
            uiTableLayoutPanel6.Controls.Add(lblUserName, 2, 1);
            uiTableLayoutPanel6.Controls.Add(lblClock, 2, 2);
            uiTableLayoutPanel6.Dock = DockStyle.Top;
            uiTableLayoutPanel6.Location = new Point(0, 0);
            uiTableLayoutPanel6.Margin = new Padding(0);
            uiTableLayoutPanel6.Name = "uiTableLayoutPanel6";
            uiTableLayoutPanel6.RowCount = 3;
            uiTableLayoutPanel6.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333321F));
            uiTableLayoutPanel6.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333321F));
            uiTableLayoutPanel6.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333321F));
            uiTableLayoutPanel6.Size = new Size(567, 55);
            uiTableLayoutPanel6.TabIndex = 4;
            uiTableLayoutPanel6.TagString = null;
            // 
            // pnlUserDot
            // 
            pnlUserDot.BackColor = Color.FromArgb(63, 185, 80);
            pnlUserDot.Dock = DockStyle.Top;
            pnlUserDot.Location = new Point(212, 22);
            pnlUserDot.Margin = new Padding(4);
            pnlUserDot.Name = "pnlUserDot";
            pnlUserDot.Size = new Size(9, 10);
            pnlUserDot.TabIndex = 47;
            // 
            // lblUserName
            // 
            lblUserName.BackColor = Color.Transparent;
            lblUserName.Dock = DockStyle.Top;
            lblUserName.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblUserName.ForeColor = Color.Gray;
            lblUserName.Location = new Point(0, 18);
            lblUserName.Margin = new Padding(0);
            lblUserName.Name = "lblUserName";
            lblUserName.Size = new Size(208, 18);
            lblUserName.TabIndex = 48;
            lblUserName.Text = "admin";
            lblUserName.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblClock
            // 
            lblClock.AutoSize = true;
            lblClock.BackColor = Color.Transparent;
            lblClock.Dock = DockStyle.Top;
            lblClock.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblClock.ForeColor = Color.Gray;
            lblClock.Location = new Point(0, 36);
            lblClock.Margin = new Padding(0);
            lblClock.Name = "lblClock";
            lblClock.Size = new Size(208, 17);
            lblClock.TabIndex = 49;
            lblClock.Text = "10:10:03 ص";
            lblClock.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // uiTableLayoutPanel7
            // 
            uiTableLayoutPanel7.ColumnCount = 1;
            uiTableLayoutPanel7.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            uiTableLayoutPanel7.Controls.Add(separator9, 0, 0);
            uiTableLayoutPanel7.Controls.Add(pnlContent, 0, 1);
            uiTableLayoutPanel7.Dock = DockStyle.Fill;
            uiTableLayoutPanel7.Location = new Point(0, 60);
            uiTableLayoutPanel7.Margin = new Padding(0);
            uiTableLayoutPanel7.Name = "uiTableLayoutPanel7";
            uiTableLayoutPanel7.RowCount = 2;
            uiTableLayoutPanel7.RowStyles.Add(new RowStyle(SizeType.Percent, 1.77514791F));
            uiTableLayoutPanel7.RowStyles.Add(new RowStyle(SizeType.Percent, 98.22485F));
            uiTableLayoutPanel7.Size = new Size(1087, 611);
            uiTableLayoutPanel7.TabIndex = 7;
            uiTableLayoutPanel7.TagString = null;
            // 
            // separator9
            // 
            separator9.Dock = DockStyle.Top;
            separator9.LineColor = Color.FromArgb(48, 54, 61);
            separator9.Location = new Point(0, 0);
            separator9.Margin = new Padding(0);
            separator9.Name = "separator9";
            separator9.Size = new Size(1087, 7);
            separator9.TabIndex = 48;
            // 
            // pnlContent
            // 
            pnlContent.AutoScroll = true;
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(3, 13);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(1081, 595);
            pnlContent.TabIndex = 49;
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
            uiTableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 7.94520569F));
            uiTableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 92.0547943F));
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
            pnlSidebar.Location = new Point(4, 63);
            pnlSidebar.Margin = new Padding(4, 5, 4, 5);
            pnlSidebar.MinimumSize = new Size(1, 1);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Padding = new Padding(10);
            pnlSidebar.Radius = 0;
            pnlSidebar.RectColor = Color.Transparent;
            pnlSidebar.Size = new Size(210, 662);
            pnlSidebar.TabIndex = 6;
            pnlSidebar.Text = null;
            pnlSidebar.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // uiTableLayoutPanel4
            // 
            uiTableLayoutPanel4.BackColor = Color.Transparent;
            uiTableLayoutPanel4.ColumnCount = 1;
            uiTableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            uiTableLayoutPanel4.Controls.Add(pnlNavItem_ControlPanel, 0, 0);
            uiTableLayoutPanel4.Controls.Add(pnlNavItem_Logout, 0, 6);
            uiTableLayoutPanel4.Controls.Add(pnlNavItem_Settings, 0, 5);
            uiTableLayoutPanel4.Controls.Add(pnlNavItem_Reports, 0, 4);
            uiTableLayoutPanel4.Controls.Add(pnlNavItem_Members, 0, 3);
            uiTableLayoutPanel4.Controls.Add(pnlNavItem_Rooms, 0, 2);
            uiTableLayoutPanel4.Controls.Add(pnlNavItem_Games, 0, 1);
            uiTableLayoutPanel4.Dock = DockStyle.Fill;
            uiTableLayoutPanel4.Location = new Point(10, 10);
            uiTableLayoutPanel4.Margin = new Padding(0);
            uiTableLayoutPanel4.Name = "uiTableLayoutPanel4";
            uiTableLayoutPanel4.Padding = new Padding(0, 0, 10, 0);
            uiTableLayoutPanel4.RowCount = 8;
            uiTableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Absolute, 45F));
            uiTableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Absolute, 45F));
            uiTableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Absolute, 45F));
            uiTableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Absolute, 45F));
            uiTableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Absolute, 45F));
            uiTableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Absolute, 45F));
            uiTableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Absolute, 45F));
            uiTableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            uiTableLayoutPanel4.Size = new Size(190, 642);
            uiTableLayoutPanel4.TabIndex = 0;
            uiTableLayoutPanel4.TagString = null;
            // 
            // pnlNavItem_ControlPanel
            // 
            pnlNavItem_ControlPanel.ColumnCount = 2;
            pnlNavItem_ControlPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 5.64102554F));
            pnlNavItem_ControlPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 94.35897F));
            pnlNavItem_ControlPanel.Controls.Add(pnlIndicator_ControlPanel, 0, 0);
            pnlNavItem_ControlPanel.Controls.Add(btnNav_Dashboard, 1, 0);
            pnlNavItem_ControlPanel.Dock = DockStyle.Top;
            pnlNavItem_ControlPanel.Location = new Point(0, 0);
            pnlNavItem_ControlPanel.Margin = new Padding(0);
            pnlNavItem_ControlPanel.Name = "pnlNavItem_ControlPanel";
            pnlNavItem_ControlPanel.RowCount = 1;
            pnlNavItem_ControlPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            pnlNavItem_ControlPanel.Size = new Size(180, 38);
            pnlNavItem_ControlPanel.TabIndex = 1;
            pnlNavItem_ControlPanel.TagString = null;
            // 
            // pnlIndicator_ControlPanel
            // 
            pnlIndicator_ControlPanel.BackColor = Color.FromArgb(56, 139, 253);
            pnlIndicator_ControlPanel.Dock = DockStyle.Top;
            pnlIndicator_ControlPanel.FillColor = Color.FromArgb(56, 139, 253);
            pnlIndicator_ControlPanel.Font = new Font("Microsoft Sans Serif", 12F);
            pnlIndicator_ControlPanel.Location = new Point(174, 5);
            pnlIndicator_ControlPanel.Margin = new Padding(4, 5, 4, 5);
            pnlIndicator_ControlPanel.MinimumSize = new Size(1, 1);
            pnlIndicator_ControlPanel.Name = "pnlIndicator_ControlPanel";
            pnlIndicator_ControlPanel.Radius = 1;
            pnlIndicator_ControlPanel.Size = new Size(2, 28);
            pnlIndicator_ControlPanel.TabIndex = 5;
            pnlIndicator_ControlPanel.Text = null;
            pnlIndicator_ControlPanel.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // btnNav_Dashboard
            // 
            btnNav_Dashboard.BackColor = Color.Transparent;
            btnNav_Dashboard.Cursor = Cursors.Hand;
            btnNav_Dashboard.Dock = DockStyle.Top;
            btnNav_Dashboard.FlatAppearance.BorderColor = Color.FromArgb(0, 5, 20);
            btnNav_Dashboard.FlatAppearance.BorderSize = 0;
            btnNav_Dashboard.FlatAppearance.MouseDownBackColor = Color.FromArgb(0, 5, 20);
            btnNav_Dashboard.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 5, 20);
            btnNav_Dashboard.FlatStyle = FlatStyle.Flat;
            btnNav_Dashboard.Font = new Font("Segoe UI", 10F);
            btnNav_Dashboard.ForeColor = Color.FromArgb(139, 148, 158);
            btnNav_Dashboard.Image = Resources.start_32;
            btnNav_Dashboard.ImageAlign = ContentAlignment.MiddleLeft;
            btnNav_Dashboard.Location = new Point(3, 3);
            btnNav_Dashboard.Name = "btnNav_Dashboard";
            btnNav_Dashboard.Padding = new Padding(14, 0, 16, 0);
            btnNav_Dashboard.Size = new Size(164, 32);
            btnNav_Dashboard.TabIndex = 2;
            btnNav_Dashboard.Tag = "Dashboard";
            btnNav_Dashboard.Text = "لوحة التحكم";
            btnNav_Dashboard.TextAlign = ContentAlignment.MiddleLeft;
            btnNav_Dashboard.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnNav_Dashboard.UseVisualStyleBackColor = false;
            // 
            // pnlNavItem_Logout
            // 
            pnlNavItem_Logout.ColumnCount = 2;
            pnlNavItem_Logout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 5.64102554F));
            pnlNavItem_Logout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 94.35897F));
            pnlNavItem_Logout.Controls.Add(pnlIndicator_Logout, 0, 0);
            pnlNavItem_Logout.Controls.Add(btnNav_Logout, 1, 0);
            pnlNavItem_Logout.Dock = DockStyle.Top;
            pnlNavItem_Logout.Location = new Point(0, 270);
            pnlNavItem_Logout.Margin = new Padding(0);
            pnlNavItem_Logout.Name = "pnlNavItem_Logout";
            pnlNavItem_Logout.RowCount = 1;
            pnlNavItem_Logout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            pnlNavItem_Logout.Size = new Size(180, 38);
            pnlNavItem_Logout.TabIndex = 52;
            pnlNavItem_Logout.TagString = null;
            // 
            // pnlIndicator_Logout
            // 
            pnlIndicator_Logout.BackColor = Color.Red;
            pnlIndicator_Logout.Dock = DockStyle.Top;
            pnlIndicator_Logout.FillColor = Color.Red;
            pnlIndicator_Logout.Font = new Font("Microsoft Sans Serif", 12F);
            pnlIndicator_Logout.Location = new Point(174, 5);
            pnlIndicator_Logout.Margin = new Padding(4, 5, 4, 5);
            pnlIndicator_Logout.MinimumSize = new Size(1, 1);
            pnlIndicator_Logout.Name = "pnlIndicator_Logout";
            pnlIndicator_Logout.Radius = 1;
            pnlIndicator_Logout.RectColor = Color.Red;
            pnlIndicator_Logout.Size = new Size(2, 28);
            pnlIndicator_Logout.TabIndex = 5;
            pnlIndicator_Logout.Text = null;
            pnlIndicator_Logout.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // btnNav_Logout
            // 
            btnNav_Logout.BackColor = Color.Transparent;
            btnNav_Logout.Cursor = Cursors.Hand;
            btnNav_Logout.Dock = DockStyle.Top;
            btnNav_Logout.FlatAppearance.BorderSize = 0;
            btnNav_Logout.FlatAppearance.MouseDownBackColor = Color.FromArgb(80, 0, 3);
            btnNav_Logout.FlatAppearance.MouseOverBackColor = Color.FromArgb(50, 0, 3);
            btnNav_Logout.FlatStyle = FlatStyle.Flat;
            btnNav_Logout.Font = new Font("Segoe UI", 10F);
            btnNav_Logout.ForeColor = Color.Red;
            btnNav_Logout.Image = Resources.Logout2_32;
            btnNav_Logout.ImageAlign = ContentAlignment.MiddleLeft;
            btnNav_Logout.Location = new Point(3, 3);
            btnNav_Logout.Name = "btnNav_Logout";
            btnNav_Logout.Padding = new Padding(14, 0, 16, 0);
            btnNav_Logout.Size = new Size(164, 32);
            btnNav_Logout.TabIndex = 2;
            btnNav_Logout.Tag = "Exit";
            btnNav_Logout.Text = "خروج";
            btnNav_Logout.TextAlign = ContentAlignment.MiddleLeft;
            btnNav_Logout.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnNav_Logout.UseVisualStyleBackColor = false;
            // 
            // pnlNavItem_Settings
            // 
            pnlNavItem_Settings.ColumnCount = 2;
            pnlNavItem_Settings.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 5.64102554F));
            pnlNavItem_Settings.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 94.35897F));
            pnlNavItem_Settings.Controls.Add(pnlIndicator_Settings, 0, 0);
            pnlNavItem_Settings.Controls.Add(btnNav_Settings, 1, 0);
            pnlNavItem_Settings.Dock = DockStyle.Top;
            pnlNavItem_Settings.Location = new Point(0, 225);
            pnlNavItem_Settings.Margin = new Padding(0);
            pnlNavItem_Settings.Name = "pnlNavItem_Settings";
            pnlNavItem_Settings.RowCount = 1;
            pnlNavItem_Settings.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            pnlNavItem_Settings.Size = new Size(180, 38);
            pnlNavItem_Settings.TabIndex = 6;
            pnlNavItem_Settings.TagString = null;
            // 
            // pnlIndicator_Settings
            // 
            pnlIndicator_Settings.BackColor = Color.FromArgb(56, 139, 253);
            pnlIndicator_Settings.Dock = DockStyle.Top;
            pnlIndicator_Settings.FillColor = Color.FromArgb(56, 139, 253);
            pnlIndicator_Settings.Font = new Font("Microsoft Sans Serif", 12F);
            pnlIndicator_Settings.Location = new Point(174, 5);
            pnlIndicator_Settings.Margin = new Padding(4, 5, 4, 5);
            pnlIndicator_Settings.MinimumSize = new Size(1, 1);
            pnlIndicator_Settings.Name = "pnlIndicator_Settings";
            pnlIndicator_Settings.Radius = 1;
            pnlIndicator_Settings.Size = new Size(2, 28);
            pnlIndicator_Settings.TabIndex = 5;
            pnlIndicator_Settings.Text = null;
            pnlIndicator_Settings.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // btnNav_Settings
            // 
            btnNav_Settings.BackColor = Color.Transparent;
            btnNav_Settings.Cursor = Cursors.Hand;
            btnNav_Settings.Dock = DockStyle.Top;
            btnNav_Settings.FlatAppearance.BorderColor = Color.FromArgb(0, 5, 20);
            btnNav_Settings.FlatAppearance.BorderSize = 0;
            btnNav_Settings.FlatAppearance.MouseDownBackColor = Color.FromArgb(0, 5, 20);
            btnNav_Settings.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 5, 20);
            btnNav_Settings.FlatStyle = FlatStyle.Flat;
            btnNav_Settings.Font = new Font("Segoe UI", 10F);
            btnNav_Settings.ForeColor = Color.FromArgb(139, 148, 158);
            btnNav_Settings.Image = Resources.Settings5_32;
            btnNav_Settings.ImageAlign = ContentAlignment.MiddleLeft;
            btnNav_Settings.Location = new Point(3, 3);
            btnNav_Settings.Name = "btnNav_Settings";
            btnNav_Settings.Padding = new Padding(14, 0, 16, 0);
            btnNav_Settings.Size = new Size(164, 32);
            btnNav_Settings.TabIndex = 2;
            btnNav_Settings.Tag = "Settings";
            btnNav_Settings.Text = "الإعدادات";
            btnNav_Settings.TextAlign = ContentAlignment.MiddleLeft;
            btnNav_Settings.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnNav_Settings.UseVisualStyleBackColor = false;
            // 
            // pnlNavItem_Reports
            // 
            pnlNavItem_Reports.ColumnCount = 2;
            pnlNavItem_Reports.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 5.64102554F));
            pnlNavItem_Reports.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 94.35897F));
            pnlNavItem_Reports.Controls.Add(pnlIndicator_Reports, 0, 0);
            pnlNavItem_Reports.Controls.Add(btnNav_Reports, 1, 0);
            pnlNavItem_Reports.Dock = DockStyle.Top;
            pnlNavItem_Reports.Location = new Point(0, 180);
            pnlNavItem_Reports.Margin = new Padding(0);
            pnlNavItem_Reports.Name = "pnlNavItem_Reports";
            pnlNavItem_Reports.RowCount = 1;
            pnlNavItem_Reports.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            pnlNavItem_Reports.Size = new Size(180, 38);
            pnlNavItem_Reports.TabIndex = 5;
            pnlNavItem_Reports.TagString = null;
            // 
            // pnlIndicator_Reports
            // 
            pnlIndicator_Reports.BackColor = Color.FromArgb(56, 139, 253);
            pnlIndicator_Reports.Dock = DockStyle.Top;
            pnlIndicator_Reports.FillColor = Color.FromArgb(56, 139, 253);
            pnlIndicator_Reports.Font = new Font("Microsoft Sans Serif", 12F);
            pnlIndicator_Reports.Location = new Point(174, 5);
            pnlIndicator_Reports.Margin = new Padding(4, 5, 4, 5);
            pnlIndicator_Reports.MinimumSize = new Size(1, 1);
            pnlIndicator_Reports.Name = "pnlIndicator_Reports";
            pnlIndicator_Reports.Radius = 1;
            pnlIndicator_Reports.Size = new Size(2, 28);
            pnlIndicator_Reports.TabIndex = 5;
            pnlIndicator_Reports.Text = null;
            pnlIndicator_Reports.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // btnNav_Reports
            // 
            btnNav_Reports.BackColor = Color.Transparent;
            btnNav_Reports.Cursor = Cursors.Hand;
            btnNav_Reports.Dock = DockStyle.Top;
            btnNav_Reports.FlatAppearance.BorderColor = Color.FromArgb(0, 5, 20);
            btnNav_Reports.FlatAppearance.BorderSize = 0;
            btnNav_Reports.FlatAppearance.MouseDownBackColor = Color.FromArgb(0, 5, 20);
            btnNav_Reports.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 5, 20);
            btnNav_Reports.FlatStyle = FlatStyle.Flat;
            btnNav_Reports.Font = new Font("Segoe UI", 10F);
            btnNav_Reports.ForeColor = Color.FromArgb(139, 148, 158);
            btnNav_Reports.Image = Resources.Report1_32;
            btnNav_Reports.ImageAlign = ContentAlignment.MiddleLeft;
            btnNav_Reports.Location = new Point(3, 3);
            btnNav_Reports.Name = "btnNav_Reports";
            btnNav_Reports.Padding = new Padding(14, 0, 16, 0);
            btnNav_Reports.Size = new Size(164, 32);
            btnNav_Reports.TabIndex = 2;
            btnNav_Reports.Tag = "Reports";
            btnNav_Reports.Text = "التقارير";
            btnNav_Reports.TextAlign = ContentAlignment.MiddleLeft;
            btnNav_Reports.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnNav_Reports.UseVisualStyleBackColor = false;
            // 
            // pnlNavItem_Members
            // 
            pnlNavItem_Members.ColumnCount = 2;
            pnlNavItem_Members.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 5.64102554F));
            pnlNavItem_Members.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 94.35897F));
            pnlNavItem_Members.Controls.Add(pnlIndicator_Members, 0, 0);
            pnlNavItem_Members.Controls.Add(btnNav_Members, 1, 0);
            pnlNavItem_Members.Dock = DockStyle.Top;
            pnlNavItem_Members.Location = new Point(0, 135);
            pnlNavItem_Members.Margin = new Padding(0);
            pnlNavItem_Members.Name = "pnlNavItem_Members";
            pnlNavItem_Members.RowCount = 1;
            pnlNavItem_Members.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            pnlNavItem_Members.Size = new Size(180, 38);
            pnlNavItem_Members.TabIndex = 4;
            pnlNavItem_Members.TagString = null;
            // 
            // pnlIndicator_Members
            // 
            pnlIndicator_Members.BackColor = Color.FromArgb(56, 139, 253);
            pnlIndicator_Members.Dock = DockStyle.Top;
            pnlIndicator_Members.FillColor = Color.FromArgb(56, 139, 253);
            pnlIndicator_Members.Font = new Font("Microsoft Sans Serif", 12F);
            pnlIndicator_Members.Location = new Point(174, 5);
            pnlIndicator_Members.Margin = new Padding(4, 5, 4, 5);
            pnlIndicator_Members.MinimumSize = new Size(1, 1);
            pnlIndicator_Members.Name = "pnlIndicator_Members";
            pnlIndicator_Members.Radius = 1;
            pnlIndicator_Members.Size = new Size(2, 28);
            pnlIndicator_Members.TabIndex = 5;
            pnlIndicator_Members.Text = null;
            pnlIndicator_Members.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // btnNav_Members
            // 
            btnNav_Members.BackColor = Color.Transparent;
            btnNav_Members.Cursor = Cursors.Hand;
            btnNav_Members.Dock = DockStyle.Top;
            btnNav_Members.FlatAppearance.BorderColor = Color.FromArgb(0, 5, 20);
            btnNav_Members.FlatAppearance.BorderSize = 0;
            btnNav_Members.FlatAppearance.MouseDownBackColor = Color.FromArgb(0, 5, 20);
            btnNav_Members.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 5, 20);
            btnNav_Members.FlatStyle = FlatStyle.Flat;
            btnNav_Members.Font = new Font("Segoe UI", 10F);
            btnNav_Members.ForeColor = Color.FromArgb(139, 148, 158);
            btnNav_Members.Image = Resources.Members3_32;
            btnNav_Members.ImageAlign = ContentAlignment.MiddleLeft;
            btnNav_Members.Location = new Point(3, 3);
            btnNav_Members.Name = "btnNav_Members";
            btnNav_Members.Padding = new Padding(14, 0, 16, 0);
            btnNav_Members.Size = new Size(164, 32);
            btnNav_Members.TabIndex = 2;
            btnNav_Members.Tag = "Members";
            btnNav_Members.Text = "الأعضاء";
            btnNav_Members.TextAlign = ContentAlignment.MiddleLeft;
            btnNav_Members.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnNav_Members.UseVisualStyleBackColor = false;
            // 
            // pnlNavItem_Rooms
            // 
            pnlNavItem_Rooms.ColumnCount = 2;
            pnlNavItem_Rooms.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 5.64102554F));
            pnlNavItem_Rooms.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 94.35897F));
            pnlNavItem_Rooms.Controls.Add(pnlIndicator_Rooms, 0, 0);
            pnlNavItem_Rooms.Controls.Add(btnNav_Rooms, 1, 0);
            pnlNavItem_Rooms.Dock = DockStyle.Top;
            pnlNavItem_Rooms.Location = new Point(0, 90);
            pnlNavItem_Rooms.Margin = new Padding(0);
            pnlNavItem_Rooms.Name = "pnlNavItem_Rooms";
            pnlNavItem_Rooms.RowCount = 1;
            pnlNavItem_Rooms.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            pnlNavItem_Rooms.Size = new Size(180, 38);
            pnlNavItem_Rooms.TabIndex = 3;
            pnlNavItem_Rooms.TagString = null;
            // 
            // pnlIndicator_Rooms
            // 
            pnlIndicator_Rooms.BackColor = Color.FromArgb(56, 139, 253);
            pnlIndicator_Rooms.Dock = DockStyle.Top;
            pnlIndicator_Rooms.FillColor = Color.FromArgb(56, 139, 253);
            pnlIndicator_Rooms.Font = new Font("Microsoft Sans Serif", 12F);
            pnlIndicator_Rooms.Location = new Point(174, 5);
            pnlIndicator_Rooms.Margin = new Padding(4, 5, 4, 5);
            pnlIndicator_Rooms.MinimumSize = new Size(1, 1);
            pnlIndicator_Rooms.Name = "pnlIndicator_Rooms";
            pnlIndicator_Rooms.Radius = 1;
            pnlIndicator_Rooms.Size = new Size(2, 28);
            pnlIndicator_Rooms.TabIndex = 5;
            pnlIndicator_Rooms.Text = null;
            pnlIndicator_Rooms.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // btnNav_Rooms
            // 
            btnNav_Rooms.BackColor = Color.Transparent;
            btnNav_Rooms.Cursor = Cursors.Hand;
            btnNav_Rooms.Dock = DockStyle.Top;
            btnNav_Rooms.FlatAppearance.BorderColor = Color.FromArgb(0, 5, 20);
            btnNav_Rooms.FlatAppearance.BorderSize = 0;
            btnNav_Rooms.FlatAppearance.MouseDownBackColor = Color.FromArgb(0, 5, 20);
            btnNav_Rooms.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 5, 20);
            btnNav_Rooms.FlatStyle = FlatStyle.Flat;
            btnNav_Rooms.Font = new Font("Segoe UI", 10F);
            btnNav_Rooms.ForeColor = Color.FromArgb(139, 148, 158);
            btnNav_Rooms.Image = Resources.GamesRoom3_32;
            btnNav_Rooms.ImageAlign = ContentAlignment.MiddleLeft;
            btnNav_Rooms.Location = new Point(3, 3);
            btnNav_Rooms.Name = "btnNav_Rooms";
            btnNav_Rooms.Padding = new Padding(14, 0, 16, 0);
            btnNav_Rooms.Size = new Size(164, 32);
            btnNav_Rooms.TabIndex = 2;
            btnNav_Rooms.Tag = "Rooms";
            btnNav_Rooms.Text = "غرف اللعب";
            btnNav_Rooms.TextAlign = ContentAlignment.MiddleLeft;
            btnNav_Rooms.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnNav_Rooms.UseVisualStyleBackColor = false;
            // 
            // pnlNavItem_Games
            // 
            pnlNavItem_Games.ColumnCount = 2;
            pnlNavItem_Games.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 5.64102554F));
            pnlNavItem_Games.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 94.35897F));
            pnlNavItem_Games.Controls.Add(pnlIndicator_Games, 0, 0);
            pnlNavItem_Games.Controls.Add(btnNav_Games, 1, 0);
            pnlNavItem_Games.Dock = DockStyle.Top;
            pnlNavItem_Games.Location = new Point(0, 45);
            pnlNavItem_Games.Margin = new Padding(0);
            pnlNavItem_Games.Name = "pnlNavItem_Games";
            pnlNavItem_Games.RowCount = 1;
            pnlNavItem_Games.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            pnlNavItem_Games.Size = new Size(180, 38);
            pnlNavItem_Games.TabIndex = 2;
            pnlNavItem_Games.TagString = null;
            // 
            // pnlIndicator_Games
            // 
            pnlIndicator_Games.BackColor = Color.FromArgb(56, 139, 253);
            pnlIndicator_Games.Dock = DockStyle.Top;
            pnlIndicator_Games.FillColor = Color.FromArgb(56, 139, 253);
            pnlIndicator_Games.Font = new Font("Microsoft Sans Serif", 12F);
            pnlIndicator_Games.Location = new Point(174, 5);
            pnlIndicator_Games.Margin = new Padding(4, 5, 4, 5);
            pnlIndicator_Games.MinimumSize = new Size(1, 1);
            pnlIndicator_Games.Name = "pnlIndicator_Games";
            pnlIndicator_Games.Radius = 1;
            pnlIndicator_Games.Size = new Size(2, 28);
            pnlIndicator_Games.TabIndex = 5;
            pnlIndicator_Games.Text = null;
            pnlIndicator_Games.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // btnNav_Games
            // 
            btnNav_Games.BackColor = Color.Transparent;
            btnNav_Games.Cursor = Cursors.Hand;
            btnNav_Games.Dock = DockStyle.Top;
            btnNav_Games.FlatAppearance.BorderColor = Color.FromArgb(0, 5, 20);
            btnNav_Games.FlatAppearance.BorderSize = 0;
            btnNav_Games.FlatAppearance.MouseDownBackColor = Color.FromArgb(0, 5, 20);
            btnNav_Games.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 5, 20);
            btnNav_Games.FlatStyle = FlatStyle.Flat;
            btnNav_Games.Font = new Font("Segoe UI", 10F);
            btnNav_Games.ForeColor = Color.FromArgb(139, 148, 158);
            btnNav_Games.Image = Resources.games_32;
            btnNav_Games.ImageAlign = ContentAlignment.MiddleLeft;
            btnNav_Games.Location = new Point(3, 3);
            btnNav_Games.Name = "btnNav_Games";
            btnNav_Games.Padding = new Padding(14, 0, 16, 0);
            btnNav_Games.Size = new Size(164, 32);
            btnNav_Games.TabIndex = 2;
            btnNav_Games.Tag = "Games";
            btnNav_Games.Text = "الألعاب";
            btnNav_Games.TextAlign = ContentAlignment.MiddleLeft;
            btnNav_Games.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnNav_Games.UseVisualStyleBackColor = false;
            // 
            // uiPanel2
            // 
            uiPanel2.Controls.Add(uiLabel2);
            uiPanel2.Controls.Add(uiLabel1);
            uiPanel2.Dock = DockStyle.Top;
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
            uiLabel2.BackColor = Color.Transparent;
            uiLabel2.Dock = DockStyle.Top;
            uiLabel2.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            uiLabel2.ForeColor = Color.Gray;
            uiLabel2.Location = new Point(0, 30);
            uiLabel2.Margin = new Padding(0);
            uiLabel2.Name = "uiLabel2";
            uiLabel2.Size = new Size(210, 32);
            uiLabel2.TabIndex = 0;
            uiLabel2.Text = "لوحة الإدارة";
            uiLabel2.TextAlign = ContentAlignment.TopCenter;
            // 
            // uiLabel1
            // 
            uiLabel1.BackColor = Color.Transparent;
            uiLabel1.Dock = DockStyle.Top;
            uiLabel1.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            uiLabel1.ForeColor = Color.Silver;
            uiLabel1.Location = new Point(0, 0);
            uiLabel1.Name = "uiLabel1";
            uiLabel1.Padding = new Padding(0, 4, 0, 0);
            uiLabel1.Size = new Size(210, 30);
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
            MinimumSize = new Size(1150, 760);
            Name = "frmDashboard";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "نادي الألعاب - لوحة التحكم";
            Load += frmDashboard_Load;
            uiTableLayoutPanel1.ResumeLayout(false);
            uiTableLayoutPanel2.ResumeLayout(false);
            pnlBroadcast.ResumeLayout(false);
            uiTableLayoutPanel8.ResumeLayout(false);
            uiTableLayoutPanel5.ResumeLayout(false);
            uiTableLayoutPanel5.PerformLayout();
            uiTableLayoutPanel6.ResumeLayout(false);
            uiTableLayoutPanel6.PerformLayout();
            uiTableLayoutPanel7.ResumeLayout(false);
            uiTableLayoutPanel3.ResumeLayout(false);
            pnlSidebar.ResumeLayout(false);
            uiTableLayoutPanel4.ResumeLayout(false);
            pnlNavItem_ControlPanel.ResumeLayout(false);
            pnlNavItem_Logout.ResumeLayout(false);
            pnlNavItem_Settings.ResumeLayout(false);
            pnlNavItem_Reports.ResumeLayout(false);
            pnlNavItem_Members.ResumeLayout(false);
            pnlNavItem_Rooms.ResumeLayout(false);
            pnlNavItem_Games.ResumeLayout(false);
            uiPanel2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label lblServerStatus;
        private Label lblConnected;
        private Label lblTitle;
        private Button btnBack;
        private Label lblPageTitle;
        private System.Windows.Forms.Timer tmrClock;
        private Sunny.UI.UITableLayoutPanel uiTableLayoutPanel1;
        private Sunny.UI.UITableLayoutPanel uiTableLayoutPanel2;
        private Sunny.UI.UITableLayoutPanel uiTableLayoutPanel3;
        private Sunny.UI.UIPanel pnlSidebar;
        private Sunny.UI.UITableLayoutPanel uiTableLayoutPanel10;
        private Sunny.UI.UIPanel uiPanel2;
        private Sunny.UI.UILabel uiLabel2;
        private Sunny.UI.UILabel uiLabel1;
        private Sunny.UI.UITableLayoutPanel uiTableLayoutPanel5;
        private Sunny.UI.UITableLayoutPanel uiTableLayoutPanel6;
        private Panel pnlUserDot;
        private Label lblUserName;
        private Label lblClock;
        private Sunny.UI.UITableLayoutPanel uiTableLayoutPanel4;
        private Sunny.UI.UITableLayoutPanel pnlNavItem_Games;
        private Sunny.UI.UIPanel pnlIndicator_Games;
        private Button btnNav_Games;
        private Sunny.UI.UITableLayoutPanel pnlNavItem_Rooms;
        private Sunny.UI.UIPanel pnlIndicator_Rooms;
        private Button btnNav_Rooms;
        private Sunny.UI.UITableLayoutPanel pnlNavItem_Members;
        private Sunny.UI.UIPanel pnlIndicator_Members;
        private Button btnNav_Members;
        private Sunny.UI.UITableLayoutPanel pnlNavItem_Reports;
        private Sunny.UI.UIPanel pnlIndicator_Reports;
        private Button btnNav_Reports;
        private Sunny.UI.UITableLayoutPanel pnlNavItem_Settings;
        private Sunny.UI.UIPanel pnlIndicator_Settings;
        private Button btnNav_Settings;
        private Sunny.UI.UITableLayoutPanel pnlNavItem_Logout;
        private Sunny.UI.UIPanel pnlIndicator_Logout;
        private Button btnNav_Logout;
        private Sunny.UI.UITableLayoutPanel uiTableLayoutPanel7;
        private ReaLTaiizor.Controls.Separator separator9;
        private Sunny.UI.UITableLayoutPanel pnlNavItem_ControlPanel;
        private Sunny.UI.UIPanel pnlIndicator_ControlPanel;
        private Button btnNav_Dashboard;
        private Panel pnlContent;
        private Panel pnlBroadcast;
        private Sunny.UI.UITableLayoutPanel uiTableLayoutPanel8;
        private Sunny.UI.UIButton btnBroadcast;
        private Sunny.UI.UIButton btnStopAll;
        private Sunny.UI.UITextBox txtbMessage;
    }
}