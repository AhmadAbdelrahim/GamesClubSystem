namespace GamesClub.UserControls.Cards
{
    partial class ucAddMember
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
            components = new System.ComponentModel.Container();
            uiLabel1 = new Sunny.UI.UILabel();
            txtbPlayerName = new Sunny.UI.UITextBox();
            txtbPhone = new Sunny.UI.UITextBox();
            txtbEmail = new Sunny.UI.UITextBox();
            cmbGameType = new Sunny.UI.UIComboBox();
            uiLabel2 = new Sunny.UI.UILabel();
            uiLabel3 = new Sunny.UI.UILabel();
            uiLabel5 = new Sunny.UI.UILabel();
            pnlAvatar = new Sunny.UI.UIPanel();
            picProfile = new PictureBox();
            uiLabel7 = new Sunny.UI.UILabel();
            uiLabel6 = new Sunny.UI.UILabel();
            uiPanel1 = new Sunny.UI.UIPanel();
            tableLayoutPanel1 = new TableLayoutPanel();
            uiLabel8 = new Sunny.UI.UILabel();
            uiPanel2 = new Sunny.UI.UIPanel();
            tableLayoutPanel2 = new TableLayoutPanel();
            tableLayoutPanel3 = new TableLayoutPanel();
            uiPanel3 = new Sunny.UI.UIPanel();
            tableLayoutPanel4 = new TableLayoutPanel();
            uiLabel9 = new Sunny.UI.UILabel();
            tableLayoutPanel5 = new TableLayoutPanel();
            uiLabel10 = new Sunny.UI.UILabel();
            uiLabel11 = new Sunny.UI.UILabel();
            tableLayoutPanel6 = new TableLayoutPanel();
            cmbMembershipType = new Sunny.UI.UIComboBox();
            uiPanel5 = new Sunny.UI.UIPanel();
            dtpJoinDate = new DateTimePicker();
            uiLabel4 = new Sunny.UI.UILabel();
            tableLayoutPanel8 = new TableLayoutPanel();
            uiLabel13 = new Sunny.UI.UILabel();
            schActive = new Sunny.UI.UISwitch();
            tableLayoutPanel7 = new TableLayoutPanel();
            btnSave = new Sunny.UI.UIButton();
            btnCancel = new Sunny.UI.UIButton();
            uiPanel4 = new Sunny.UI.UIPanel();
            tableLayoutPanel9 = new TableLayoutPanel();
            uiLabel14 = new Sunny.UI.UILabel();
            txtbNotes = new Sunny.UI.UITextBox();
            errorProvider1 = new ErrorProvider(components);
            pnlAvatar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picProfile).BeginInit();
            uiPanel1.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            uiPanel2.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            tableLayoutPanel3.SuspendLayout();
            uiPanel3.SuspendLayout();
            tableLayoutPanel4.SuspendLayout();
            tableLayoutPanel5.SuspendLayout();
            tableLayoutPanel6.SuspendLayout();
            uiPanel5.SuspendLayout();
            tableLayoutPanel8.SuspendLayout();
            tableLayoutPanel7.SuspendLayout();
            uiPanel4.SuspendLayout();
            tableLayoutPanel9.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // uiLabel1
            // 
            uiLabel1.Dock = DockStyle.Bottom;
            uiLabel1.Font = new Font("Segoe UI", 10F);
            uiLabel1.ForeColor = Color.FromArgb(139, 148, 158);
            uiLabel1.Location = new Point(3, 33);
            uiLabel1.Name = "uiLabel1";
            uiLabel1.Size = new Size(344, 23);
            uiLabel1.TabIndex = 0;
            uiLabel1.Text = "اسم اللاعب *";
            // 
            // txtbPlayerName
            // 
            txtbPlayerName.Dock = DockStyle.Fill;
            txtbPlayerName.FillColor = Color.FromArgb(22, 27, 34);
            txtbPlayerName.FillColor2 = Color.FromArgb(22, 27, 34);
            txtbPlayerName.Font = new Font("Segoe UI", 10F);
            txtbPlayerName.ForeColor = Color.FromArgb(226, 232, 240);
            txtbPlayerName.Location = new Point(0, 56);
            txtbPlayerName.Margin = new Padding(0);
            txtbPlayerName.Maximum = 100D;
            txtbPlayerName.MaxLength = 100;
            txtbPlayerName.Minimum = 0D;
            txtbPlayerName.MinimumSize = new Size(1, 16);
            txtbPlayerName.Name = "txtbPlayerName";
            txtbPlayerName.Padding = new Padding(5);
            txtbPlayerName.Radius = 7;
            txtbPlayerName.RectColor = Color.FromArgb(33, 38, 45);
            txtbPlayerName.RightToLeft = RightToLeft.Yes;
            txtbPlayerName.ShowText = false;
            txtbPlayerName.Size = new Size(350, 28);
            txtbPlayerName.Style = Sunny.UI.UIStyle.Custom;
            txtbPlayerName.TabIndex = 1;
            txtbPlayerName.TextAlignment = ContentAlignment.MiddleLeft;
            txtbPlayerName.Watermark = "ادخل الاسم كامل";
            txtbPlayerName.WatermarkColor = Color.FromArgb(71, 85, 105);
            // 
            // txtbPhone
            // 
            txtbPhone.Dock = DockStyle.Fill;
            txtbPhone.FillColor = Color.FromArgb(22, 27, 34);
            txtbPhone.FillColor2 = Color.FromArgb(22, 27, 34);
            txtbPhone.Font = new Font("Segoe UI", 10F);
            txtbPhone.ForeColor = Color.FromArgb(226, 232, 240);
            txtbPhone.Location = new Point(0, 112);
            txtbPhone.Margin = new Padding(0);
            txtbPhone.Maximum = 50D;
            txtbPhone.MaxLength = 11;
            txtbPhone.Minimum = 0D;
            txtbPhone.MinimumSize = new Size(1, 16);
            txtbPhone.Name = "txtbPhone";
            txtbPhone.Padding = new Padding(5);
            txtbPhone.Radius = 7;
            txtbPhone.RectColor = Color.FromArgb(33, 38, 45);
            txtbPhone.ShowText = false;
            txtbPhone.Size = new Size(350, 28);
            txtbPhone.Style = Sunny.UI.UIStyle.Custom;
            txtbPhone.TabIndex = 1;
            txtbPhone.TextAlignment = ContentAlignment.MiddleLeft;
            txtbPhone.Watermark = "XXXXXXXXXXX";
            txtbPhone.WatermarkColor = Color.FromArgb(71, 85, 105);
            // 
            // txtbEmail
            // 
            txtbEmail.Dock = DockStyle.Fill;
            txtbEmail.FillColor = Color.FromArgb(22, 27, 34);
            txtbEmail.FillColor2 = Color.FromArgb(22, 27, 34);
            txtbEmail.Font = new Font("Segoe UI", 10F);
            txtbEmail.ForeColor = Color.FromArgb(226, 232, 240);
            txtbEmail.Location = new Point(0, 168);
            txtbEmail.Margin = new Padding(0);
            txtbEmail.Maximum = 100D;
            txtbEmail.MaxLength = 100;
            txtbEmail.Minimum = 0D;
            txtbEmail.MinimumSize = new Size(1, 16);
            txtbEmail.Name = "txtbEmail";
            txtbEmail.Padding = new Padding(5);
            txtbEmail.Radius = 7;
            txtbEmail.RectColor = Color.FromArgb(33, 38, 45);
            txtbEmail.ShowText = false;
            txtbEmail.Size = new Size(350, 28);
            txtbEmail.Style = Sunny.UI.UIStyle.Custom;
            txtbEmail.TabIndex = 1;
            txtbEmail.TextAlignment = ContentAlignment.MiddleLeft;
            txtbEmail.Watermark = "example@email.com";
            txtbEmail.WatermarkColor = Color.FromArgb(71, 85, 105);
            // 
            // cmbGameType
            // 
            cmbGameType.DataSource = null;
            cmbGameType.Dock = DockStyle.Fill;
            cmbGameType.DropDownStyle = Sunny.UI.UIDropDownStyle.DropDownList;
            cmbGameType.FillColor = Color.FromArgb(22, 27, 34);
            cmbGameType.FillColor2 = Color.FromArgb(22, 27, 34);
            cmbGameType.FilterIgnoreCase = true;
            cmbGameType.Font = new Font("Segoe UI", 10F);
            cmbGameType.ForeColor = Color.FromArgb(226, 232, 240);
            cmbGameType.ItemHoverColor = Color.FromArgb(155, 200, 255);
            cmbGameType.Items.AddRange(new object[] { "اختر لعبة", "بلاي ستيشن", "بلياردو", "تنس طاولة", "شطرنج" });
            cmbGameType.ItemSelectForeColor = Color.White;
            cmbGameType.Location = new Point(0, 120);
            cmbGameType.Margin = new Padding(0);
            cmbGameType.MinimumSize = new Size(63, 0);
            cmbGameType.Name = "cmbGameType";
            cmbGameType.Padding = new Padding(0, 0, 30, 2);
            cmbGameType.Radius = 1;
            cmbGameType.RectColor = Color.FromArgb(33, 38, 45);
            cmbGameType.Size = new Size(350, 38);
            cmbGameType.Sorted = true;
            cmbGameType.Style = Sunny.UI.UIStyle.Custom;
            cmbGameType.SymbolSize = 24;
            cmbGameType.TabIndex = 2;
            cmbGameType.TextAlignment = ContentAlignment.MiddleLeft;
            cmbGameType.Watermark = "اختر لعبة";
            cmbGameType.WatermarkColor = Color.White;
            // 
            // uiLabel2
            // 
            uiLabel2.Dock = DockStyle.Bottom;
            uiLabel2.Font = new Font("Segoe UI", 10F);
            uiLabel2.ForeColor = Color.FromArgb(139, 148, 158);
            uiLabel2.Location = new Point(3, 89);
            uiLabel2.Name = "uiLabel2";
            uiLabel2.Size = new Size(344, 23);
            uiLabel2.TabIndex = 0;
            uiLabel2.Text = "رقم الهاتف";
            // 
            // uiLabel3
            // 
            uiLabel3.Dock = DockStyle.Bottom;
            uiLabel3.Font = new Font("Segoe UI", 10F);
            uiLabel3.ForeColor = Color.FromArgb(139, 148, 158);
            uiLabel3.Location = new Point(3, 145);
            uiLabel3.Name = "uiLabel3";
            uiLabel3.Size = new Size(344, 23);
            uiLabel3.TabIndex = 0;
            uiLabel3.Text = "البريد الإلكتروني";
            // 
            // uiLabel5
            // 
            uiLabel5.AutoSize = true;
            uiLabel5.Dock = DockStyle.Fill;
            uiLabel5.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            uiLabel5.ForeColor = Color.FromArgb(139, 148, 158);
            uiLabel5.Location = new Point(3, 0);
            uiLabel5.Name = "uiLabel5";
            uiLabel5.Size = new Size(364, 52);
            uiLabel5.TabIndex = 0;
            uiLabel5.Text = "بيانات العضو الجديد";
            uiLabel5.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlAvatar
            // 
            pnlAvatar.Anchor = AnchorStyles.None;
            pnlAvatar.Controls.Add(picProfile);
            pnlAvatar.Controls.Add(uiLabel7);
            pnlAvatar.Controls.Add(uiLabel6);
            pnlAvatar.Cursor = Cursors.Hand;
            pnlAvatar.FillColor = Color.FromArgb(28, 45, 64);
            pnlAvatar.FillColor2 = Color.FromArgb(28, 45, 64);
            pnlAvatar.Font = new Font("Microsoft Sans Serif", 12F);
            pnlAvatar.Location = new Point(141, 6);
            pnlAvatar.Margin = new Padding(0);
            pnlAvatar.MinimumSize = new Size(1, 1);
            pnlAvatar.Name = "pnlAvatar";
            pnlAvatar.Radius = 85;
            pnlAvatar.RectColor = Color.FromArgb(56, 139, 253);
            pnlAvatar.Size = new Size(90, 90);
            pnlAvatar.Style = Sunny.UI.UIStyle.Custom;
            pnlAvatar.TabIndex = 4;
            pnlAvatar.Text = null;
            pnlAvatar.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // picProfile
            // 
            picProfile.BackColor = Color.Transparent;
            picProfile.Location = new Point(0, 0);
            picProfile.Name = "picProfile";
            picProfile.Size = new Size(90, 90);
            picProfile.SizeMode = PictureBoxSizeMode.Zoom;
            picProfile.TabIndex = 5;
            picProfile.TabStop = false;
            picProfile.Click += picProfile_Click;
            // 
            // uiLabel7
            // 
            uiLabel7.BackColor = Color.Transparent;
            uiLabel7.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            uiLabel7.ForeColor = Color.FromArgb(56, 139, 253);
            uiLabel7.Location = new Point(10, 55);
            uiLabel7.Margin = new Padding(0);
            uiLabel7.Name = "uiLabel7";
            uiLabel7.Size = new Size(70, 18);
            uiLabel7.TabIndex = 5;
            uiLabel7.Text = "صورة العضو";
            uiLabel7.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // uiLabel6
            // 
            uiLabel6.AutoSize = true;
            uiLabel6.BackColor = Color.Transparent;
            uiLabel6.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            uiLabel6.ForeColor = Color.FromArgb(56, 139, 253);
            uiLabel6.Location = new Point(22, 18);
            uiLabel6.Margin = new Padding(0);
            uiLabel6.Name = "uiLabel6";
            uiLabel6.Size = new Size(47, 32);
            uiLabel6.TabIndex = 5;
            uiLabel6.Text = "📷";
            uiLabel6.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // uiPanel1
            // 
            uiPanel1.Controls.Add(tableLayoutPanel1);
            uiPanel1.Dock = DockStyle.Fill;
            uiPanel1.FillColor = Color.FromArgb(13, 17, 23);
            uiPanel1.FillColor2 = Color.FromArgb(13, 17, 23);
            uiPanel1.Font = new Font("Microsoft Sans Serif", 12F);
            uiPanel1.Location = new Point(0, 154);
            uiPanel1.Margin = new Padding(0);
            uiPanel1.MinimumSize = new Size(1, 1);
            uiPanel1.Name = "uiPanel1";
            uiPanel1.Padding = new Padding(10);
            uiPanel1.Radius = 10;
            uiPanel1.RectColor = Color.FromArgb(33, 38, 45);
            uiPanel1.Size = new Size(370, 216);
            uiPanel1.TabIndex = 6;
            uiPanel1.Text = null;
            uiPanel1.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.BackColor = Color.Transparent;
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(uiLabel8, 0, 0);
            tableLayoutPanel1.Controls.Add(uiLabel1, 0, 1);
            tableLayoutPanel1.Controls.Add(txtbPlayerName, 0, 2);
            tableLayoutPanel1.Controls.Add(uiLabel2, 0, 3);
            tableLayoutPanel1.Controls.Add(txtbPhone, 0, 4);
            tableLayoutPanel1.Controls.Add(uiLabel3, 0, 5);
            tableLayoutPanel1.Controls.Add(txtbEmail, 0, 6);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(10, 10);
            tableLayoutPanel1.Margin = new Padding(0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 7;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 12.5F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 12.5F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 12.5F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 12.5F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 12.5F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 12.5F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 12.5F));
            tableLayoutPanel1.Size = new Size(350, 196);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // uiLabel8
            // 
            uiLabel8.BackColor = Color.Transparent;
            uiLabel8.Dock = DockStyle.Fill;
            uiLabel8.Font = new Font("Segoe UI", 10F);
            uiLabel8.ForeColor = Color.FromArgb(139, 148, 158);
            uiLabel8.Location = new Point(3, 0);
            uiLabel8.Name = "uiLabel8";
            uiLabel8.Size = new Size(344, 28);
            uiLabel8.TabIndex = 0;
            uiLabel8.Text = "المعلومات الأساسية";
            // 
            // uiPanel2
            // 
            uiPanel2.Controls.Add(tableLayoutPanel2);
            uiPanel2.Dock = DockStyle.Fill;
            uiPanel2.FillColor = Color.Transparent;
            uiPanel2.FillColor2 = Color.Transparent;
            uiPanel2.Font = new Font("Microsoft Sans Serif", 12F);
            uiPanel2.Location = new Point(0, 0);
            uiPanel2.Margin = new Padding(4, 5, 4, 5);
            uiPanel2.MinimumSize = new Size(1, 1);
            uiPanel2.Name = "uiPanel2";
            uiPanel2.Padding = new Padding(10);
            uiPanel2.Radius = 20;
            uiPanel2.RectColor = Color.FromArgb(33, 38, 45);
            uiPanel2.Size = new Size(390, 823);
            uiPanel2.TabIndex = 7;
            uiPanel2.Text = null;
            uiPanel2.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 1;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel2.Controls.Add(uiLabel5, 0, 0);
            tableLayoutPanel2.Controls.Add(uiPanel1, 0, 2);
            tableLayoutPanel2.Controls.Add(tableLayoutPanel3, 0, 1);
            tableLayoutPanel2.Controls.Add(uiPanel3, 0, 4);
            tableLayoutPanel2.Controls.Add(tableLayoutPanel7, 0, 8);
            tableLayoutPanel2.Controls.Add(uiPanel4, 0, 6);
            tableLayoutPanel2.Dock = DockStyle.Fill;
            tableLayoutPanel2.Location = new Point(10, 10);
            tableLayoutPanel2.Margin = new Padding(0);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 9;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 102F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 216F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 8F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 217F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 8F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 153F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 8F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            tableLayoutPanel2.Size = new Size(370, 803);
            tableLayoutPanel2.TabIndex = 7;
            // 
            // tableLayoutPanel3
            // 
            tableLayoutPanel3.ColumnCount = 3;
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35.92152F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28.1569557F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35.92152F));
            tableLayoutPanel3.Controls.Add(pnlAvatar, 1, 0);
            tableLayoutPanel3.Dock = DockStyle.Fill;
            tableLayoutPanel3.Location = new Point(0, 52);
            tableLayoutPanel3.Margin = new Padding(0);
            tableLayoutPanel3.Name = "tableLayoutPanel3";
            tableLayoutPanel3.RowCount = 1;
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel3.Size = new Size(370, 102);
            tableLayoutPanel3.TabIndex = 8;
            // 
            // uiPanel3
            // 
            uiPanel3.Controls.Add(tableLayoutPanel4);
            uiPanel3.Dock = DockStyle.Fill;
            uiPanel3.FillColor = Color.FromArgb(13, 17, 23);
            uiPanel3.FillColor2 = Color.FromArgb(13, 17, 23);
            uiPanel3.Font = new Font("Microsoft Sans Serif", 12F);
            uiPanel3.Location = new Point(0, 378);
            uiPanel3.Margin = new Padding(0);
            uiPanel3.MinimumSize = new Size(1, 1);
            uiPanel3.Name = "uiPanel3";
            uiPanel3.Padding = new Padding(10);
            uiPanel3.Radius = 10;
            uiPanel3.RectColor = Color.FromArgb(33, 38, 45);
            uiPanel3.Size = new Size(370, 217);
            uiPanel3.TabIndex = 7;
            uiPanel3.Text = null;
            uiPanel3.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // tableLayoutPanel4
            // 
            tableLayoutPanel4.ColumnCount = 1;
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel4.Controls.Add(uiLabel9, 0, 0);
            tableLayoutPanel4.Controls.Add(tableLayoutPanel5, 0, 1);
            tableLayoutPanel4.Controls.Add(tableLayoutPanel6, 0, 2);
            tableLayoutPanel4.Controls.Add(uiLabel4, 0, 3);
            tableLayoutPanel4.Controls.Add(cmbGameType, 0, 4);
            tableLayoutPanel4.Controls.Add(tableLayoutPanel8, 0, 5);
            tableLayoutPanel4.Dock = DockStyle.Fill;
            tableLayoutPanel4.Location = new Point(10, 10);
            tableLayoutPanel4.Margin = new Padding(0);
            tableLayoutPanel4.Name = "tableLayoutPanel4";
            tableLayoutPanel4.RowCount = 6;
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tableLayoutPanel4.Size = new Size(350, 197);
            tableLayoutPanel4.TabIndex = 0;
            // 
            // uiLabel9
            // 
            uiLabel9.BackColor = Color.FromArgb(13, 17, 23);
            uiLabel9.Dock = DockStyle.Top;
            uiLabel9.Font = new Font("Segoe UI", 10F);
            uiLabel9.ForeColor = Color.FromArgb(139, 148, 158);
            uiLabel9.Location = new Point(0, 0);
            uiLabel9.Margin = new Padding(0);
            uiLabel9.Name = "uiLabel9";
            uiLabel9.Size = new Size(350, 22);
            uiLabel9.TabIndex = 2;
            uiLabel9.Text = "تفاصيل العضوية";
            // 
            // tableLayoutPanel5
            // 
            tableLayoutPanel5.BackColor = Color.FromArgb(13, 17, 23);
            tableLayoutPanel5.ColumnCount = 3;
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48.70901F));
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 2.581978F));
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48.70901F));
            tableLayoutPanel5.Controls.Add(uiLabel10, 0, 0);
            tableLayoutPanel5.Controls.Add(uiLabel11, 2, 0);
            tableLayoutPanel5.Dock = DockStyle.Fill;
            tableLayoutPanel5.Location = new Point(0, 34);
            tableLayoutPanel5.Margin = new Padding(0);
            tableLayoutPanel5.Name = "tableLayoutPanel5";
            tableLayoutPanel5.RowCount = 1;
            tableLayoutPanel5.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel5.Size = new Size(350, 24);
            tableLayoutPanel5.TabIndex = 3;
            // 
            // uiLabel10
            // 
            uiLabel10.BackColor = Color.FromArgb(13, 17, 23);
            uiLabel10.Dock = DockStyle.Bottom;
            uiLabel10.Font = new Font("Segoe UI", 9F);
            uiLabel10.ForeColor = Color.FromArgb(139, 148, 158);
            uiLabel10.Location = new Point(180, 0);
            uiLabel10.Margin = new Padding(0, 0, 0, 5);
            uiLabel10.Name = "uiLabel10";
            uiLabel10.Size = new Size(170, 19);
            uiLabel10.TabIndex = 2;
            uiLabel10.Text = "نوع العضوية";
            uiLabel10.TextAlign = ContentAlignment.BottomLeft;
            // 
            // uiLabel11
            // 
            uiLabel11.BackColor = Color.FromArgb(13, 17, 23);
            uiLabel11.Dock = DockStyle.Bottom;
            uiLabel11.Font = new Font("Segoe UI", 9F);
            uiLabel11.ForeColor = Color.FromArgb(139, 148, 158);
            uiLabel11.Location = new Point(0, 0);
            uiLabel11.Margin = new Padding(0, 0, 0, 5);
            uiLabel11.Name = "uiLabel11";
            uiLabel11.Size = new Size(171, 19);
            uiLabel11.TabIndex = 2;
            uiLabel11.Text = "تاريخ الانضمام";
            uiLabel11.TextAlign = ContentAlignment.BottomLeft;
            // 
            // tableLayoutPanel6
            // 
            tableLayoutPanel6.BackColor = Color.FromArgb(13, 17, 23);
            tableLayoutPanel6.ColumnCount = 3;
            tableLayoutPanel6.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48.55686F));
            tableLayoutPanel6.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 2.88628125F));
            tableLayoutPanel6.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48.55686F));
            tableLayoutPanel6.Controls.Add(cmbMembershipType, 0, 0);
            tableLayoutPanel6.Controls.Add(uiPanel5, 2, 0);
            tableLayoutPanel6.Dock = DockStyle.Fill;
            tableLayoutPanel6.Location = new Point(0, 58);
            tableLayoutPanel6.Margin = new Padding(0);
            tableLayoutPanel6.Name = "tableLayoutPanel6";
            tableLayoutPanel6.RowCount = 1;
            tableLayoutPanel6.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel6.Size = new Size(350, 38);
            tableLayoutPanel6.TabIndex = 4;
            // 
            // cmbMembershipType
            // 
            cmbMembershipType.DataSource = null;
            cmbMembershipType.Dock = DockStyle.Fill;
            cmbMembershipType.DropDownStyle = Sunny.UI.UIDropDownStyle.DropDownList;
            cmbMembershipType.FillColor = Color.FromArgb(22, 27, 34);
            cmbMembershipType.FillColor2 = Color.FromArgb(22, 27, 34);
            cmbMembershipType.FilterIgnoreCase = true;
            cmbMembershipType.Font = new Font("Segoe UI", 10F);
            cmbMembershipType.ForeColor = Color.FromArgb(226, 232, 240);
            cmbMembershipType.ItemHoverColor = Color.FromArgb(155, 200, 255);
            cmbMembershipType.Items.AddRange(new object[] { "شهري", "عادي", "VIP" });
            cmbMembershipType.ItemSelectForeColor = Color.White;
            cmbMembershipType.Location = new Point(181, 0);
            cmbMembershipType.Margin = new Padding(0);
            cmbMembershipType.MinimumSize = new Size(63, 0);
            cmbMembershipType.Name = "cmbMembershipType";
            cmbMembershipType.Padding = new Padding(0, 0, 30, 2);
            cmbMembershipType.Radius = 1;
            cmbMembershipType.RectColor = Color.FromArgb(33, 38, 45);
            cmbMembershipType.Size = new Size(169, 38);
            cmbMembershipType.Sorted = true;
            cmbMembershipType.Style = Sunny.UI.UIStyle.Custom;
            cmbMembershipType.SymbolSize = 24;
            cmbMembershipType.TabIndex = 6;
            cmbMembershipType.TextAlignment = ContentAlignment.MiddleLeft;
            cmbMembershipType.Watermark = "عادي";
            cmbMembershipType.WatermarkColor = Color.White;
            // 
            // uiPanel5
            // 
            uiPanel5.BackColor = Color.FromArgb(22, 27, 34);
            uiPanel5.Controls.Add(dtpJoinDate);
            uiPanel5.Dock = DockStyle.Fill;
            uiPanel5.FillColor = Color.FromArgb(22, 27, 34);
            uiPanel5.FillColor2 = Color.FromArgb(22, 27, 34);
            uiPanel5.Font = new Font("Microsoft Sans Serif", 12F);
            uiPanel5.Location = new Point(0, 0);
            uiPanel5.Margin = new Padding(0);
            uiPanel5.MinimumSize = new Size(1, 1);
            uiPanel5.Name = "uiPanel5";
            uiPanel5.Radius = 10;
            uiPanel5.RectColor = Color.FromArgb(33, 38, 45);
            uiPanel5.Size = new Size(171, 38);
            uiPanel5.TabIndex = 7;
            uiPanel5.Text = null;
            uiPanel5.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // dtpJoinDate
            // 
            dtpJoinDate.CustomFormat = "dd/MM/yyyy";
            dtpJoinDate.Dock = DockStyle.Fill;
            dtpJoinDate.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpJoinDate.Format = DateTimePickerFormat.Short;
            dtpJoinDate.Location = new Point(0, 0);
            dtpJoinDate.Margin = new Padding(0);
            dtpJoinDate.MaxDate = new DateTime(2100, 12, 31, 0, 0, 0, 0);
            dtpJoinDate.MinDate = new DateTime(2026, 1, 1, 0, 0, 0, 0);
            dtpJoinDate.Name = "dtpJoinDate";
            dtpJoinDate.Size = new Size(171, 25);
            dtpJoinDate.TabIndex = 0;
            dtpJoinDate.Value = new DateTime(2026, 8, 15, 19, 58, 0, 0);
            // 
            // uiLabel4
            // 
            uiLabel4.BackColor = Color.FromArgb(13, 17, 23);
            uiLabel4.Dock = DockStyle.Bottom;
            uiLabel4.Font = new Font("Segoe UI", 9F);
            uiLabel4.ForeColor = Color.FromArgb(139, 148, 158);
            uiLabel4.Location = new Point(0, 96);
            uiLabel4.Margin = new Padding(0, 0, 0, 5);
            uiLabel4.Name = "uiLabel4";
            uiLabel4.Size = new Size(350, 19);
            uiLabel4.TabIndex = 2;
            uiLabel4.Text = "اللعبة المفضلة";
            uiLabel4.TextAlign = ContentAlignment.BottomLeft;
            // 
            // tableLayoutPanel8
            // 
            tableLayoutPanel8.BackColor = Color.FromArgb(13, 17, 23);
            tableLayoutPanel8.ColumnCount = 3;
            tableLayoutPanel8.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel8.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel8.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 64F));
            tableLayoutPanel8.Controls.Add(uiLabel13, 0, 0);
            tableLayoutPanel8.Controls.Add(schActive, 2, 0);
            tableLayoutPanel8.Dock = DockStyle.Fill;
            tableLayoutPanel8.Location = new Point(0, 158);
            tableLayoutPanel8.Margin = new Padding(0);
            tableLayoutPanel8.Name = "tableLayoutPanel8";
            tableLayoutPanel8.RowCount = 1;
            tableLayoutPanel8.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel8.Size = new Size(350, 39);
            tableLayoutPanel8.TabIndex = 6;
            // 
            // uiLabel13
            // 
            uiLabel13.BackColor = Color.FromArgb(13, 17, 23);
            uiLabel13.Dock = DockStyle.Fill;
            uiLabel13.Font = new Font("Segoe UI", 9F);
            uiLabel13.ForeColor = Color.FromArgb(139, 148, 158);
            uiLabel13.Location = new Point(207, 0);
            uiLabel13.Margin = new Padding(0);
            uiLabel13.Name = "uiLabel13";
            uiLabel13.Size = new Size(143, 39);
            uiLabel13.TabIndex = 3;
            uiLabel13.Text = "عضوية نشطة";
            uiLabel13.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // schActive
            // 
            schActive.Active = true;
            schActive.ActiveColor = Color.Green;
            schActive.ActiveText = "";
            schActive.ButtonColor = Color.GreenYellow;
            schActive.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            schActive.InActiveColor = Color.FromArgb(30, 41, 59);
            schActive.InActiveText = "";
            schActive.Location = new Point(5, 3);
            schActive.MinimumSize = new Size(1, 1);
            schActive.Name = "schActive";
            schActive.RightToLeft = RightToLeft.Yes;
            schActive.Size = new Size(56, 28);
            schActive.Style = Sunny.UI.UIStyle.Custom;
            schActive.TabIndex = 35;
            // 
            // tableLayoutPanel7
            // 
            tableLayoutPanel7.ColumnCount = 5;
            tableLayoutPanel7.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 3F));
            tableLayoutPanel7.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 44F));
            tableLayoutPanel7.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 6F));
            tableLayoutPanel7.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 44F));
            tableLayoutPanel7.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 3F));
            tableLayoutPanel7.Controls.Add(btnSave, 1, 0);
            tableLayoutPanel7.Controls.Add(btnCancel, 3, 0);
            tableLayoutPanel7.Dock = DockStyle.Fill;
            tableLayoutPanel7.Location = new Point(0, 764);
            tableLayoutPanel7.Margin = new Padding(0);
            tableLayoutPanel7.Name = "tableLayoutPanel7";
            tableLayoutPanel7.RowCount = 1;
            tableLayoutPanel7.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel7.Size = new Size(370, 39);
            tableLayoutPanel7.TabIndex = 11;
            // 
            // btnSave
            // 
            btnSave.Cursor = Cursors.Hand;
            btnSave.Dock = DockStyle.Fill;
            btnSave.FillColor = Color.FromArgb(29, 78, 216);
            btnSave.FillColor2 = Color.FromArgb(29, 78, 216);
            btnSave.FillHoverColor = Color.FromArgb(37, 99, 235);
            btnSave.FillPressColor = Color.FromArgb(30, 64, 175);
            btnSave.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSave.Location = new Point(197, 0);
            btnSave.Margin = new Padding(0);
            btnSave.MinimumSize = new Size(1, 1);
            btnSave.Name = "btnSave";
            btnSave.Radius = 10;
            btnSave.RectColor = Color.FromArgb(29, 78, 216);
            btnSave.RectHoverColor = Color.FromArgb(37, 99, 235);
            btnSave.Size = new Size(162, 39);
            btnSave.Style = Sunny.UI.UIStyle.Custom;
            btnSave.TabIndex = 3;
            btnSave.Text = "\tحفظ العضو";
            btnSave.TipsFont = new Font("Microsoft Sans Serif", 9F);
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.Dock = DockStyle.Fill;
            btnCancel.FillColor = Color.FromArgb(30, 41, 59);
            btnCancel.FillColor2 = Color.FromArgb(30, 41, 59);
            btnCancel.FillHoverColor = Color.FromArgb(38, 51, 71);
            btnCancel.Font = new Font("Segoe UI", 10F);
            btnCancel.ForeColor = Color.FromArgb(148, 163, 184);
            btnCancel.Location = new Point(13, 0);
            btnCancel.Margin = new Padding(0);
            btnCancel.MinimumSize = new Size(1, 1);
            btnCancel.Name = "btnCancel";
            btnCancel.Radius = 10;
            btnCancel.RectColor = Color.FromArgb(51, 65, 85);
            btnCancel.RectHoverColor = Color.FromArgb(56, 139, 253);
            btnCancel.Size = new Size(162, 39);
            btnCancel.Style = Sunny.UI.UIStyle.Custom;
            btnCancel.TabIndex = 4;
            btnCancel.Text = "إلغاء";
            btnCancel.TipsFont = new Font("Microsoft Sans Serif", 9F);
            btnCancel.Click += btnCancel_Click;
            // 
            // uiPanel4
            // 
            uiPanel4.Controls.Add(tableLayoutPanel9);
            uiPanel4.Dock = DockStyle.Fill;
            uiPanel4.FillColor = Color.FromArgb(13, 17, 23);
            uiPanel4.FillColor2 = Color.FromArgb(13, 17, 23);
            uiPanel4.FillColorGradientDirection = FlowDirection.LeftToRight;
            uiPanel4.Font = new Font("Microsoft Sans Serif", 12F);
            uiPanel4.Location = new Point(0, 603);
            uiPanel4.Margin = new Padding(0);
            uiPanel4.MinimumSize = new Size(1, 1);
            uiPanel4.Name = "uiPanel4";
            uiPanel4.Padding = new Padding(10);
            uiPanel4.Radius = 8;
            uiPanel4.RectColor = Color.FromArgb(33, 38, 45);
            uiPanel4.Size = new Size(370, 153);
            uiPanel4.Style = Sunny.UI.UIStyle.Custom;
            uiPanel4.TabIndex = 12;
            uiPanel4.Text = null;
            uiPanel4.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // tableLayoutPanel9
            // 
            tableLayoutPanel9.ColumnCount = 1;
            tableLayoutPanel9.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel9.Controls.Add(uiLabel14, 0, 0);
            tableLayoutPanel9.Controls.Add(txtbNotes, 0, 1);
            tableLayoutPanel9.Dock = DockStyle.Fill;
            tableLayoutPanel9.Location = new Point(10, 10);
            tableLayoutPanel9.Margin = new Padding(0);
            tableLayoutPanel9.Name = "tableLayoutPanel9";
            tableLayoutPanel9.RowCount = 2;
            tableLayoutPanel9.RowStyles.Add(new RowStyle(SizeType.Percent, 20.1834869F));
            tableLayoutPanel9.RowStyles.Add(new RowStyle(SizeType.Percent, 79.81651F));
            tableLayoutPanel9.Size = new Size(350, 133);
            tableLayoutPanel9.TabIndex = 11;
            // 
            // uiLabel14
            // 
            uiLabel14.Dock = DockStyle.Top;
            uiLabel14.Font = new Font("Segoe UI", 10F);
            uiLabel14.ForeColor = Color.FromArgb(139, 148, 158);
            uiLabel14.Location = new Point(3, 0);
            uiLabel14.Name = "uiLabel14";
            uiLabel14.Size = new Size(344, 22);
            uiLabel14.TabIndex = 3;
            uiLabel14.Text = "📝 ملاحظات";
            // 
            // txtbNotes
            // 
            txtbNotes.Dock = DockStyle.Fill;
            txtbNotes.FillColor = Color.FromArgb(22, 27, 34);
            txtbNotes.FillColor2 = Color.FromArgb(22, 27, 34);
            txtbNotes.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtbNotes.ForeColor = Color.White;
            txtbNotes.Location = new Point(0, 26);
            txtbNotes.Margin = new Padding(0);
            txtbNotes.MinimumSize = new Size(1, 16);
            txtbNotes.Multiline = true;
            txtbNotes.Name = "txtbNotes";
            txtbNotes.Padding = new Padding(5);
            txtbNotes.Radius = 10;
            txtbNotes.RectColor = Color.FromArgb(33, 38, 45);
            txtbNotes.ShowText = false;
            txtbNotes.Size = new Size(350, 107);
            txtbNotes.Style = Sunny.UI.UIStyle.Custom;
            txtbNotes.TabIndex = 4;
            txtbNotes.TextAlignment = ContentAlignment.MiddleLeft;
            txtbNotes.Watermark = "ملاحظات اختيارية عن العضو...";
            txtbNotes.WatermarkColor = Color.FromArgb(71, 85, 105);
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // ucAddMember
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(13, 17, 23);
            Controls.Add(uiPanel2);
            DoubleBuffered = true;
            Margin = new Padding(0);
            Name = "ucAddMember";
            RightToLeft = RightToLeft.Yes;
            Size = new Size(390, 823);
            pnlAvatar.ResumeLayout(false);
            pnlAvatar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picProfile).EndInit();
            uiPanel1.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            uiPanel2.ResumeLayout(false);
            tableLayoutPanel2.ResumeLayout(false);
            tableLayoutPanel2.PerformLayout();
            tableLayoutPanel3.ResumeLayout(false);
            uiPanel3.ResumeLayout(false);
            tableLayoutPanel4.ResumeLayout(false);
            tableLayoutPanel5.ResumeLayout(false);
            tableLayoutPanel6.ResumeLayout(false);
            uiPanel5.ResumeLayout(false);
            tableLayoutPanel8.ResumeLayout(false);
            tableLayoutPanel7.ResumeLayout(false);
            uiPanel4.ResumeLayout(false);
            tableLayoutPanel9.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Sunny.UI.UILabel uiLabel1;
        private Sunny.UI.UITextBox txtbPlayerName;
        private Sunny.UI.UITextBox txtbPhone;
        private Sunny.UI.UITextBox txtbEmail;
        private Sunny.UI.UIComboBox cmbGameType;
        private Sunny.UI.UILabel uiLabel2;
        private Sunny.UI.UILabel uiLabel3;
        private Sunny.UI.UILabel uiLabel5;
        private Sunny.UI.UIPanel pnlAvatar;
        private Sunny.UI.UILabel uiLabel6;
        private Sunny.UI.UILabel uiLabel7;
        private PictureBox picProfile;
        private Sunny.UI.UIPanel uiPanel1;
        private TableLayoutPanel tableLayoutPanel1;
        private Sunny.UI.UILabel uiLabel8;
        private Sunny.UI.UIPanel uiPanel2;
        private TableLayoutPanel tableLayoutPanel2;
        private Sunny.UI.UIPanel uiPanel3;
        private TableLayoutPanel tableLayoutPanel3;
        private TableLayoutPanel tableLayoutPanel4;
        private Sunny.UI.UILabel uiLabel4;
        private Sunny.UI.UILabel uiLabel9;
        private TableLayoutPanel tableLayoutPanel5;
        private TableLayoutPanel tableLayoutPanel6;
        private Sunny.UI.UILabel uiLabel10;
        private Sunny.UI.UILabel uiLabel11;
        private TableLayoutPanel tableLayoutPanel8;
        private Sunny.UI.UILabel uiLabel13;
        private Sunny.UI.UISwitch schActive;
        private Sunny.UI.UIComboBox cmbMembershipType;
        private TableLayoutPanel tableLayoutPanel7;
        private Sunny.UI.UIButton btnSave;
        private Sunny.UI.UIPanel uiPanel4;
        private TableLayoutPanel tableLayoutPanel9;
        private Sunny.UI.UILabel uiLabel14;
        private Sunny.UI.UITextBox txtbNotes;
        private Sunny.UI.UIPanel uiPanel5;
        private DateTimePicker dtpJoinDate;
        private Sunny.UI.UIButton btnCancel;
        private ErrorProvider errorProvider1;
    }
}
