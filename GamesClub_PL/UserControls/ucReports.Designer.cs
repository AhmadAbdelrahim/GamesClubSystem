using System.Globalization;

namespace GamesClub_PL
{
    partial class ucReports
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle9 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle10 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle11 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle12 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle13 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle14 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle15 = new DataGridViewCellStyle();
            btnFilter = new Sunny.UI.UIButton();
            btnExcel = new Sunny.UI.UIButton();
            btnPrint = new Sunny.UI.UIButton();
            lblFooter = new Sunny.UI.UILabel();
            uiLabel1 = new Sunny.UI.UILabel();
            uiLabel2 = new Sunny.UI.UILabel();
            uiPanel1 = new Sunny.UI.UIPanel();
            dgvByGame = new Sunny.UI.UIDataGridView();
            dtpFrom = new DateTimePicker();
            uiPanel2 = new Sunny.UI.UIPanel();
            dgvDaily = new Sunny.UI.UIDataGridView();
            uiDatePicker1 = new Sunny.UI.UIDatePicker();
            uiLabel4 = new Sunny.UI.UILabel();
            uiLabel11 = new Sunny.UI.UILabel();
            lbl4 = new Sunny.UI.UILabel();
            lblAvgSession = new Sunny.UI.UILabel();
            uiLabel8 = new Sunny.UI.UILabel();
            lbl3 = new Sunny.UI.UILabel();
            lblSessionsCount = new Sunny.UI.UILabel();
            uiLabel5 = new Sunny.UI.UILabel();
            lbl2 = new Sunny.UI.UILabel();
            lblTotalRevenue = new Sunny.UI.UILabel();
            pnlTotalCount = new Sunny.UI.UIPanel();
            uiTableLayoutPanel5 = new Sunny.UI.UITableLayoutPanel();
            uiLabel3 = new Sunny.UI.UILabel();
            lbl1 = new Sunny.UI.UILabel();
            lblTodayRevenue = new Sunny.UI.UILabel();
            uiTableLayoutPanel1 = new Sunny.UI.UITableLayoutPanel();
            uiTableLayoutPanel2 = new Sunny.UI.UITableLayoutPanel();
            uiPanel3 = new Sunny.UI.UIPanel();
            uiTableLayoutPanel6 = new Sunny.UI.UITableLayoutPanel();
            uiPanel4 = new Sunny.UI.UIPanel();
            uiTableLayoutPanel7 = new Sunny.UI.UITableLayoutPanel();
            uiPanel5 = new Sunny.UI.UIPanel();
            uiTableLayoutPanel8 = new Sunny.UI.UITableLayoutPanel();
            uiTableLayoutPanel3 = new Sunny.UI.UITableLayoutPanel();
            dtpTo = new DateTimePicker();
            uiTableLayoutPanel4 = new Sunny.UI.UITableLayoutPanel();
            uiPanel6 = new Sunny.UI.UIPanel();
            dgvSessions = new Sunny.UI.UIDataGridView();
            uiPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvByGame).BeginInit();
            uiPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDaily).BeginInit();
            pnlTotalCount.SuspendLayout();
            uiTableLayoutPanel5.SuspendLayout();
            uiTableLayoutPanel1.SuspendLayout();
            uiTableLayoutPanel2.SuspendLayout();
            uiPanel3.SuspendLayout();
            uiTableLayoutPanel6.SuspendLayout();
            uiPanel4.SuspendLayout();
            uiTableLayoutPanel7.SuspendLayout();
            uiPanel5.SuspendLayout();
            uiTableLayoutPanel8.SuspendLayout();
            uiTableLayoutPanel3.SuspendLayout();
            uiTableLayoutPanel4.SuspendLayout();
            uiPanel6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSessions).BeginInit();
            SuspendLayout();
            // 
            // btnFilter
            // 
            btnFilter.Dock = DockStyle.Fill;
            btnFilter.FillColor = Color.FromArgb(12, 45, 107);
            btnFilter.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnFilter.ForeColor = Color.FromArgb(88, 166, 255);
            btnFilter.Location = new Point(508, 7);
            btnFilter.MinimumSize = new Size(1, 1);
            btnFilter.Name = "btnFilter";
            btnFilter.Radius = 20;
            btnFilter.RightToLeft = RightToLeft.Yes;
            btnFilter.Size = new Size(131, 33);
            btnFilter.TabIndex = 14;
            btnFilter.Text = "تطبيق الفلتر 🔍";
            btnFilter.TipsFont = new Font("Microsoft Sans Serif", 9F);
            // 
            // btnExcel
            // 
            btnExcel.Dock = DockStyle.Fill;
            btnExcel.FillColor = Color.FromArgb(15, 45, 27);
            btnExcel.Font = new Font("Segoe UI", 11F);
            btnExcel.ForeColor = Color.FromArgb(63, 185, 80);
            btnExcel.Location = new Point(167, 7);
            btnExcel.MinimumSize = new Size(1, 1);
            btnExcel.Name = "btnExcel";
            btnExcel.Radius = 20;
            btnExcel.Size = new Size(124, 33);
            btnExcel.TabIndex = 14;
            btnExcel.Text = "Excel تصدير 📊";
            btnExcel.TipsFont = new Font("Microsoft Sans Serif", 9F);
            btnExcel.Click += btnExcel_Click;
            // 
            // btnPrint
            // 
            btnPrint.Dock = DockStyle.Fill;
            btnPrint.FillColor = Color.FromArgb(33, 38, 45);
            btnPrint.Font = new Font("Segoe UI", 11F);
            btnPrint.Location = new Point(3, 7);
            btnPrint.MinimumSize = new Size(1, 1);
            btnPrint.Name = "btnPrint";
            btnPrint.Radius = 20;
            btnPrint.Size = new Size(112, 33);
            btnPrint.TabIndex = 14;
            btnPrint.Text = "طباعة 🖨️";
            btnPrint.TipsFont = new Font("Microsoft Sans Serif", 9F);
            // 
            // lblFooter
            // 
            lblFooter.BackColor = Color.Transparent;
            lblFooter.Dock = DockStyle.Fill;
            lblFooter.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblFooter.ForeColor = Color.White;
            lblFooter.Location = new Point(23, 685);
            lblFooter.Name = "lblFooter";
            lblFooter.Size = new Size(1043, 15);
            lblFooter.TabIndex = 0;
            lblFooter.Text = "إجمالي النطاق: 180.00 EGP — 3 جلسات";
            // 
            // uiLabel1
            // 
            uiLabel1.AutoSize = true;
            uiLabel1.BackColor = Color.Transparent;
            uiLabel1.Dock = DockStyle.Fill;
            uiLabel1.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            uiLabel1.ForeColor = Color.White;
            uiLabel1.Location = new Point(1018, 4);
            uiLabel1.Name = "uiLabel1";
            uiLabel1.Size = new Size(28, 39);
            uiLabel1.TabIndex = 0;
            uiLabel1.Text = "من";
            uiLabel1.TextAlign = ContentAlignment.TopCenter;
            // 
            // uiLabel2
            // 
            uiLabel2.AutoSize = true;
            uiLabel2.BackColor = Color.Transparent;
            uiLabel2.Dock = DockStyle.Fill;
            uiLabel2.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            uiLabel2.ForeColor = Color.White;
            uiLabel2.Location = new Point(822, 4);
            uiLabel2.Name = "uiLabel2";
            uiLabel2.Size = new Size(30, 39);
            uiLabel2.TabIndex = 0;
            uiLabel2.Text = "إلى";
            // 
            // uiPanel1
            // 
            uiPanel1.Controls.Add(dgvByGame);
            uiPanel1.Dock = DockStyle.Fill;
            uiPanel1.FillColor = Color.FromArgb(22, 26, 33);
            uiPanel1.Font = new Font("Microsoft Sans Serif", 12F);
            uiPanel1.Location = new Point(535, 0);
            uiPanel1.Margin = new Padding(0);
            uiPanel1.MinimumSize = new Size(1, 1);
            uiPanel1.Name = "uiPanel1";
            uiPanel1.Padding = new Padding(15);
            uiPanel1.Radius = 20;
            uiPanel1.RectColor = Color.FromArgb(48, 54, 61);
            uiPanel1.Size = new Size(514, 250);
            uiPanel1.TabIndex = 12;
            uiPanel1.Text = null;
            uiPanel1.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // dgvByGame
            // 
            dgvByGame.AllowUserToAddRows = false;
            dgvByGame.AllowUserToDeleteRows = false;
            dgvByGame.AllowUserToOrderColumns = true;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(235, 243, 255);
            dgvByGame.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvByGame.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvByGame.BackgroundColor = Color.FromArgb(22, 26, 33);
            dgvByGame.BorderStyle = BorderStyle.None;
            dgvByGame.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvByGame.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(80, 160, 255);
            dataGridViewCellStyle2.Font = new Font("Microsoft Sans Serif", 12F);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvByGame.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvByGame.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Window;
            dataGridViewCellStyle3.Font = new Font("Microsoft Sans Serif", 12F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(48, 48, 48);
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvByGame.DefaultCellStyle = dataGridViewCellStyle3;
            dgvByGame.Dock = DockStyle.Fill;
            dgvByGame.EnableHeadersVisualStyles = false;
            dgvByGame.Font = new Font("Microsoft Sans Serif", 12F);
            dgvByGame.GridColor = Color.FromArgb(48, 54, 61);
            dgvByGame.Location = new Point(15, 15);
            dgvByGame.Name = "dgvByGame";
            dgvByGame.ReadOnly = true;
            dgvByGame.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = Color.FromArgb(235, 243, 255);
            dataGridViewCellStyle4.Font = new Font("Microsoft Sans Serif", 12F);
            dataGridViewCellStyle4.ForeColor = Color.FromArgb(48, 48, 48);
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(80, 160, 255);
            dataGridViewCellStyle4.SelectionForeColor = Color.White;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
            dgvByGame.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            dgvByGame.RowHeadersVisible = false;
            dgvByGame.RowHeadersWidth = 40;
            dataGridViewCellStyle5.BackColor = Color.White;
            dataGridViewCellStyle5.Font = new Font("Microsoft Sans Serif", 12F);
            dgvByGame.RowsDefaultCellStyle = dataGridViewCellStyle5;
            dgvByGame.SelectedIndex = -1;
            dgvByGame.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvByGame.Size = new Size(484, 220);
            dgvByGame.StripeOddColor = Color.FromArgb(235, 243, 255);
            dgvByGame.TabIndex = 0;
            // 
            // dtpFrom
            // 
            dtpFrom.Dock = DockStyle.Fill;
            dtpFrom.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpFrom.Format = DateTimePickerFormat.Short;
            dtpFrom.Location = new Point(858, 7);
            dtpFrom.Name = "dtpFrom";
            dtpFrom.RightToLeft = RightToLeft.Yes;
            dtpFrom.RightToLeftLayout = true;
            dtpFrom.Size = new Size(154, 29);
            dtpFrom.TabIndex = 1;
            // 
            // uiPanel2
            // 
            uiPanel2.Controls.Add(dgvDaily);
            uiPanel2.Dock = DockStyle.Fill;
            uiPanel2.FillColor = Color.FromArgb(22, 26, 33);
            uiPanel2.Font = new Font("Microsoft Sans Serif", 12F);
            uiPanel2.Location = new Point(0, 0);
            uiPanel2.Margin = new Padding(0);
            uiPanel2.MinimumSize = new Size(1, 1);
            uiPanel2.Name = "uiPanel2";
            uiPanel2.Padding = new Padding(15);
            uiPanel2.Radius = 20;
            uiPanel2.RectColor = Color.FromArgb(48, 54, 61);
            uiPanel2.Size = new Size(514, 250);
            uiPanel2.TabIndex = 12;
            uiPanel2.Text = null;
            uiPanel2.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // dgvDaily
            // 
            dgvDaily.AllowUserToAddRows = false;
            dgvDaily.AllowUserToDeleteRows = false;
            dgvDaily.AllowUserToOrderColumns = true;
            dataGridViewCellStyle6.BackColor = Color.FromArgb(235, 243, 255);
            dgvDaily.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle6;
            dgvDaily.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDaily.BackgroundColor = Color.FromArgb(22, 26, 33);
            dgvDaily.BorderStyle = BorderStyle.None;
            dgvDaily.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvDaily.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle7.BackColor = Color.FromArgb(80, 160, 255);
            dataGridViewCellStyle7.Font = new Font("Microsoft Sans Serif", 12F);
            dataGridViewCellStyle7.ForeColor = Color.White;
            dataGridViewCellStyle7.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle7.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle7.WrapMode = DataGridViewTriState.True;
            dgvDaily.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
            dgvDaily.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle8.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = SystemColors.Window;
            dataGridViewCellStyle8.Font = new Font("Microsoft Sans Serif", 12F);
            dataGridViewCellStyle8.ForeColor = Color.FromArgb(48, 48, 48);
            dataGridViewCellStyle8.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle8.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle8.WrapMode = DataGridViewTriState.False;
            dgvDaily.DefaultCellStyle = dataGridViewCellStyle8;
            dgvDaily.Dock = DockStyle.Fill;
            dgvDaily.EnableHeadersVisualStyles = false;
            dgvDaily.Font = new Font("Microsoft Sans Serif", 12F);
            dgvDaily.GridColor = Color.FromArgb(80, 160, 255);
            dgvDaily.Location = new Point(15, 15);
            dgvDaily.Name = "dgvDaily";
            dgvDaily.ReadOnly = true;
            dgvDaily.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle9.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = Color.FromArgb(235, 243, 255);
            dataGridViewCellStyle9.Font = new Font("Microsoft Sans Serif", 12F);
            dataGridViewCellStyle9.ForeColor = Color.FromArgb(48, 48, 48);
            dataGridViewCellStyle9.SelectionBackColor = Color.FromArgb(80, 160, 255);
            dataGridViewCellStyle9.SelectionForeColor = Color.White;
            dataGridViewCellStyle9.WrapMode = DataGridViewTriState.True;
            dgvDaily.RowHeadersDefaultCellStyle = dataGridViewCellStyle9;
            dgvDaily.RowHeadersVisible = false;
            dgvDaily.RowHeadersWidth = 40;
            dataGridViewCellStyle10.BackColor = Color.White;
            dataGridViewCellStyle10.Font = new Font("Microsoft Sans Serif", 12F);
            dgvDaily.RowsDefaultCellStyle = dataGridViewCellStyle10;
            dgvDaily.SelectedIndex = -1;
            dgvDaily.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDaily.Size = new Size(484, 220);
            dgvDaily.StripeOddColor = Color.FromArgb(235, 243, 255);
            dgvDaily.TabIndex = 0;
            // 
            // uiDatePicker1
            // 
            uiDatePicker1.BackColor = Color.FromArgb(22, 26, 33);
            uiDatePicker1.DateCultureInfo = new CultureInfo("");
            uiDatePicker1.FillColor = Color.FromArgb(22, 26, 33);
            uiDatePicker1.Font = new Font("Tahoma", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            uiDatePicker1.ForeColor = Color.White;
            uiDatePicker1.Location = new Point(351, 9);
            uiDatePicker1.Margin = new Padding(4, 5, 4, 5);
            uiDatePicker1.MaxLength = 10;
            uiDatePicker1.MinimumSize = new Size(63, 0);
            uiDatePicker1.Name = "uiDatePicker1";
            uiDatePicker1.Padding = new Padding(0, 0, 30, 2);
            uiDatePicker1.Radius = 20;
            uiDatePicker1.Size = new Size(150, 29);
            uiDatePicker1.SymbolDropDown = 61555;
            uiDatePicker1.SymbolNormal = 61555;
            uiDatePicker1.SymbolSize = 24;
            uiDatePicker1.TabIndex = 9;
            uiDatePicker1.Text = "2026-07-13";
            uiDatePicker1.TextAlignment = ContentAlignment.MiddleLeft;
            uiDatePicker1.Value = new DateTime(2026, 7, 13, 5, 46, 13, 966);
            uiDatePicker1.Watermark = "";
            // 
            // uiLabel4
            // 
            uiLabel4.BackColor = Color.Transparent;
            uiLabel4.Dock = DockStyle.Fill;
            uiLabel4.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            uiLabel4.ForeColor = Color.White;
            uiLabel4.Location = new Point(23, 440);
            uiLabel4.Name = "uiLabel4";
            uiLabel4.Size = new Size(1043, 20);
            uiLabel4.TabIndex = 0;
            uiLabel4.Text = "آخر الجلسات";
            uiLabel4.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // uiLabel11
            // 
            uiLabel11.AutoSize = true;
            uiLabel11.BackColor = Color.Transparent;
            uiLabel11.Dock = DockStyle.Fill;
            uiLabel11.Font = new Font("Segoe UI", 8.25F);
            uiLabel11.ForeColor = Color.White;
            uiLabel11.Location = new Point(3, 58);
            uiLabel11.Name = "uiLabel11";
            uiLabel11.RightToLeft = RightToLeft.Yes;
            uiLabel11.Size = new Size(205, 16);
            uiLabel11.TabIndex = 0;
            uiLabel11.Text = "هذا الشهر";
            uiLabel11.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lbl4
            // 
            lbl4.AutoSize = true;
            lbl4.BackColor = Color.Transparent;
            lbl4.Dock = DockStyle.Fill;
            lbl4.Font = new Font("Segoe UI", 10F);
            lbl4.ForeColor = Color.FromArgb(210, 153, 34);
            lbl4.Location = new Point(3, 0);
            lbl4.Name = "lbl4";
            lbl4.Size = new Size(205, 24);
            lbl4.TabIndex = 0;
            lbl4.Text = "متوسط / جلسة";
            // 
            // lblAvgSession
            // 
            lblAvgSession.AutoSize = true;
            lblAvgSession.BackColor = Color.Transparent;
            lblAvgSession.Dock = DockStyle.Fill;
            lblAvgSession.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblAvgSession.ForeColor = Color.FromArgb(210, 153, 34);
            lblAvgSession.Location = new Point(3, 24);
            lblAvgSession.Name = "lblAvgSession";
            lblAvgSession.Size = new Size(205, 34);
            lblAvgSession.TabIndex = 0;
            // 
            // uiLabel8
            // 
            uiLabel8.AutoSize = true;
            uiLabel8.BackColor = Color.Transparent;
            uiLabel8.Dock = DockStyle.Fill;
            uiLabel8.Font = new Font("Segoe UI", 8.25F);
            uiLabel8.ForeColor = Color.White;
            uiLabel8.Location = new Point(3, 58);
            uiLabel8.Name = "uiLabel8";
            uiLabel8.RightToLeft = RightToLeft.Yes;
            uiLabel8.Size = new Size(203, 16);
            uiLabel8.TabIndex = 0;
            uiLabel8.Text = "متوسط 50 دقيقة";
            uiLabel8.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lbl3
            // 
            lbl3.AutoSize = true;
            lbl3.BackColor = Color.Transparent;
            lbl3.Dock = DockStyle.Fill;
            lbl3.Font = new Font("Segoe UI", 10F);
            lbl3.ForeColor = Color.FromArgb(230, 237, 243);
            lbl3.Location = new Point(3, 0);
            lbl3.Name = "lbl3";
            lbl3.Size = new Size(203, 24);
            lbl3.TabIndex = 0;
            lbl3.Text = "جلسات اليوم";
            // 
            // lblSessionsCount
            // 
            lblSessionsCount.AutoSize = true;
            lblSessionsCount.BackColor = Color.Transparent;
            lblSessionsCount.Dock = DockStyle.Fill;
            lblSessionsCount.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblSessionsCount.ForeColor = Color.FromArgb(230, 237, 243);
            lblSessionsCount.Location = new Point(3, 24);
            lblSessionsCount.Name = "lblSessionsCount";
            lblSessionsCount.Size = new Size(203, 34);
            lblSessionsCount.TabIndex = 0;
            // 
            // uiLabel5
            // 
            uiLabel5.AutoSize = true;
            uiLabel5.BackColor = Color.Transparent;
            uiLabel5.Dock = DockStyle.Fill;
            uiLabel5.Font = new Font("Segoe UI", 8.25F);
            uiLabel5.ForeColor = Color.White;
            uiLabel5.Location = new Point(3, 58);
            uiLabel5.Name = "uiLabel5";
            uiLabel5.RightToLeft = RightToLeft.Yes;
            uiLabel5.Size = new Size(203, 16);
            uiLabel5.Style = Sunny.UI.UIStyle.Custom;
            uiLabel5.TabIndex = 0;
            uiLabel5.Text = "منذ البداية";
            uiLabel5.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lbl2
            // 
            lbl2.AutoSize = true;
            lbl2.BackColor = Color.Transparent;
            lbl2.Dock = DockStyle.Fill;
            lbl2.Font = new Font("Segoe UI", 10F);
            lbl2.ForeColor = Color.FromArgb(88, 166, 255);
            lbl2.Location = new Point(3, 0);
            lbl2.Name = "lbl2";
            lbl2.Size = new Size(203, 24);
            lbl2.TabIndex = 0;
            lbl2.Text = "إجمالي الإيرادات";
            // 
            // lblTotalRevenue
            // 
            lblTotalRevenue.AutoSize = true;
            lblTotalRevenue.BackColor = Color.Transparent;
            lblTotalRevenue.Dock = DockStyle.Fill;
            lblTotalRevenue.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTotalRevenue.ForeColor = Color.FromArgb(88, 166, 255);
            lblTotalRevenue.Location = new Point(3, 24);
            lblTotalRevenue.Name = "lblTotalRevenue";
            lblTotalRevenue.RightToLeft = RightToLeft.Yes;
            lblTotalRevenue.Size = new Size(203, 34);
            lblTotalRevenue.Style = Sunny.UI.UIStyle.Custom;
            lblTotalRevenue.TabIndex = 0;
            lblTotalRevenue.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlTotalCount
            // 
            pnlTotalCount.Controls.Add(uiTableLayoutPanel5);
            pnlTotalCount.Dock = DockStyle.Fill;
            pnlTotalCount.FillColor = Color.FromArgb(22, 26, 33);
            pnlTotalCount.Font = new Font("Microsoft Sans Serif", 12F);
            pnlTotalCount.Location = new Point(794, 0);
            pnlTotalCount.Margin = new Padding(0);
            pnlTotalCount.MinimumSize = new Size(1, 1);
            pnlTotalCount.Name = "pnlTotalCount";
            pnlTotalCount.Padding = new Padding(20);
            pnlTotalCount.Radius = 15;
            pnlTotalCount.RectColor = Color.FromArgb(48, 54, 61);
            pnlTotalCount.Size = new Size(249, 114);
            pnlTotalCount.Style = Sunny.UI.UIStyle.Custom;
            pnlTotalCount.TabIndex = 16;
            pnlTotalCount.Text = null;
            pnlTotalCount.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // uiTableLayoutPanel5
            // 
            uiTableLayoutPanel5.BackColor = Color.FromArgb(22, 26, 33);
            uiTableLayoutPanel5.ColumnCount = 1;
            uiTableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            uiTableLayoutPanel5.Controls.Add(uiLabel3, 0, 2);
            uiTableLayoutPanel5.Controls.Add(lbl1, 0, 0);
            uiTableLayoutPanel5.Controls.Add(lblTodayRevenue, 0, 1);
            uiTableLayoutPanel5.Dock = DockStyle.Fill;
            uiTableLayoutPanel5.ForeColor = Color.FromArgb(48, 54, 61);
            uiTableLayoutPanel5.Location = new Point(20, 20);
            uiTableLayoutPanel5.Margin = new Padding(0);
            uiTableLayoutPanel5.Name = "uiTableLayoutPanel5";
            uiTableLayoutPanel5.RowCount = 3;
            uiTableLayoutPanel5.RowStyles.Add(new RowStyle(SizeType.Percent, 41.6666679F));
            uiTableLayoutPanel5.RowStyles.Add(new RowStyle(SizeType.Percent, 58.3333321F));
            uiTableLayoutPanel5.RowStyles.Add(new RowStyle(SizeType.Absolute, 15F));
            uiTableLayoutPanel5.Size = new Size(209, 74);
            uiTableLayoutPanel5.Style = Sunny.UI.UIStyle.Custom;
            uiTableLayoutPanel5.TabIndex = 0;
            uiTableLayoutPanel5.TagString = null;
            // 
            // uiLabel3
            // 
            uiLabel3.AutoSize = true;
            uiLabel3.BackColor = Color.Transparent;
            uiLabel3.Dock = DockStyle.Fill;
            uiLabel3.Font = new Font("Segoe UI", 8.25F);
            uiLabel3.ForeColor = Color.White;
            uiLabel3.Location = new Point(3, 58);
            uiLabel3.Name = "uiLabel3";
            uiLabel3.RightToLeft = RightToLeft.Yes;
            uiLabel3.Size = new Size(203, 16);
            uiLabel3.TabIndex = 0;
            uiLabel3.Text = "+12% عن أمس";
            uiLabel3.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lbl1
            // 
            lbl1.AutoSize = true;
            lbl1.BackColor = Color.Transparent;
            lbl1.Dock = DockStyle.Fill;
            lbl1.Font = new Font("Segoe UI", 10F);
            lbl1.ForeColor = Color.FromArgb(63, 185, 80);
            lbl1.Location = new Point(3, 0);
            lbl1.Name = "lbl1";
            lbl1.Size = new Size(203, 24);
            lbl1.TabIndex = 0;
            lbl1.Text = "إيرادات اليوم";
            // 
            // lblTodayRevenue
            // 
            lblTodayRevenue.AutoSize = true;
            lblTodayRevenue.BackColor = Color.Transparent;
            lblTodayRevenue.Dock = DockStyle.Fill;
            lblTodayRevenue.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTodayRevenue.ForeColor = Color.FromArgb(63, 185, 80);
            lblTodayRevenue.Location = new Point(3, 24);
            lblTodayRevenue.Name = "lblTodayRevenue";
            lblTodayRevenue.Size = new Size(203, 34);
            lblTodayRevenue.TabIndex = 0;
            // 
            // uiTableLayoutPanel1
            // 
            uiTableLayoutPanel1.ColumnCount = 1;
            uiTableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 48F));
            uiTableLayoutPanel1.Controls.Add(lblFooter, 0, 6);
            uiTableLayoutPanel1.Controls.Add(uiLabel4, 0, 4);
            uiTableLayoutPanel1.Controls.Add(uiTableLayoutPanel2, 0, 0);
            uiTableLayoutPanel1.Controls.Add(uiTableLayoutPanel3, 0, 2);
            uiTableLayoutPanel1.Controls.Add(uiTableLayoutPanel4, 0, 3);
            uiTableLayoutPanel1.Controls.Add(uiPanel6, 0, 5);
            uiTableLayoutPanel1.Dock = DockStyle.Fill;
            uiTableLayoutPanel1.Location = new Point(0, 0);
            uiTableLayoutPanel1.Name = "uiTableLayoutPanel1";
            uiTableLayoutPanel1.Padding = new Padding(20);
            uiTableLayoutPanel1.RowCount = 7;
            uiTableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 120F));
            uiTableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 2F));
            uiTableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            uiTableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 250F));
            uiTableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            uiTableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 225F));
            uiTableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 15F));
            uiTableLayoutPanel1.Size = new Size(1089, 709);
            uiTableLayoutPanel1.TabIndex = 18;
            uiTableLayoutPanel1.TagString = null;
            // 
            // uiTableLayoutPanel2
            // 
            uiTableLayoutPanel2.ColumnCount = 7;
            uiTableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 249F));
            uiTableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 15F));
            uiTableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 249F));
            uiTableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 15F));
            uiTableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 249F));
            uiTableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 15F));
            uiTableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 249F));
            uiTableLayoutPanel2.Controls.Add(pnlTotalCount, 0, 0);
            uiTableLayoutPanel2.Controls.Add(uiPanel3, 2, 0);
            uiTableLayoutPanel2.Controls.Add(uiPanel4, 4, 0);
            uiTableLayoutPanel2.Controls.Add(uiPanel5, 6, 0);
            uiTableLayoutPanel2.Location = new Point(23, 23);
            uiTableLayoutPanel2.Name = "uiTableLayoutPanel2";
            uiTableLayoutPanel2.RowCount = 1;
            uiTableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            uiTableLayoutPanel2.Size = new Size(1043, 114);
            uiTableLayoutPanel2.TabIndex = 0;
            uiTableLayoutPanel2.TagString = null;
            // 
            // uiPanel3
            // 
            uiPanel3.Controls.Add(uiTableLayoutPanel6);
            uiPanel3.Dock = DockStyle.Fill;
            uiPanel3.FillColor = Color.FromArgb(22, 26, 33);
            uiPanel3.Font = new Font("Microsoft Sans Serif", 12F);
            uiPanel3.Location = new Point(530, 0);
            uiPanel3.Margin = new Padding(0);
            uiPanel3.MinimumSize = new Size(1, 1);
            uiPanel3.Name = "uiPanel3";
            uiPanel3.Padding = new Padding(20);
            uiPanel3.Radius = 15;
            uiPanel3.RectColor = Color.FromArgb(48, 54, 61);
            uiPanel3.Size = new Size(249, 114);
            uiPanel3.Style = Sunny.UI.UIStyle.Custom;
            uiPanel3.TabIndex = 16;
            uiPanel3.Text = null;
            uiPanel3.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // uiTableLayoutPanel6
            // 
            uiTableLayoutPanel6.BackColor = Color.FromArgb(22, 26, 33);
            uiTableLayoutPanel6.ColumnCount = 1;
            uiTableLayoutPanel6.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            uiTableLayoutPanel6.Controls.Add(uiLabel5, 0, 2);
            uiTableLayoutPanel6.Controls.Add(lbl2, 0, 0);
            uiTableLayoutPanel6.Controls.Add(lblTotalRevenue, 0, 1);
            uiTableLayoutPanel6.Dock = DockStyle.Fill;
            uiTableLayoutPanel6.Location = new Point(20, 20);
            uiTableLayoutPanel6.Margin = new Padding(0);
            uiTableLayoutPanel6.Name = "uiTableLayoutPanel6";
            uiTableLayoutPanel6.RowCount = 3;
            uiTableLayoutPanel6.RowStyles.Add(new RowStyle(SizeType.Percent, 41.6666679F));
            uiTableLayoutPanel6.RowStyles.Add(new RowStyle(SizeType.Percent, 58.3333321F));
            uiTableLayoutPanel6.RowStyles.Add(new RowStyle(SizeType.Absolute, 15F));
            uiTableLayoutPanel6.Size = new Size(209, 74);
            uiTableLayoutPanel6.Style = Sunny.UI.UIStyle.Custom;
            uiTableLayoutPanel6.TabIndex = 0;
            uiTableLayoutPanel6.TagString = null;
            // 
            // uiPanel4
            // 
            uiPanel4.Controls.Add(uiTableLayoutPanel7);
            uiPanel4.Dock = DockStyle.Fill;
            uiPanel4.FillColor = Color.FromArgb(22, 26, 33);
            uiPanel4.Font = new Font("Microsoft Sans Serif", 12F);
            uiPanel4.Location = new Point(266, 0);
            uiPanel4.Margin = new Padding(0);
            uiPanel4.MinimumSize = new Size(1, 1);
            uiPanel4.Name = "uiPanel4";
            uiPanel4.Padding = new Padding(20);
            uiPanel4.Radius = 15;
            uiPanel4.RectColor = Color.FromArgb(48, 54, 61);
            uiPanel4.Size = new Size(249, 114);
            uiPanel4.Style = Sunny.UI.UIStyle.Custom;
            uiPanel4.TabIndex = 16;
            uiPanel4.Text = null;
            uiPanel4.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // uiTableLayoutPanel7
            // 
            uiTableLayoutPanel7.BackColor = Color.FromArgb(22, 26, 33);
            uiTableLayoutPanel7.ColumnCount = 1;
            uiTableLayoutPanel7.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            uiTableLayoutPanel7.Controls.Add(uiLabel8, 0, 2);
            uiTableLayoutPanel7.Controls.Add(lblSessionsCount, 0, 1);
            uiTableLayoutPanel7.Controls.Add(lbl3, 0, 0);
            uiTableLayoutPanel7.Dock = DockStyle.Fill;
            uiTableLayoutPanel7.Location = new Point(20, 20);
            uiTableLayoutPanel7.Margin = new Padding(0);
            uiTableLayoutPanel7.Name = "uiTableLayoutPanel7";
            uiTableLayoutPanel7.RowCount = 3;
            uiTableLayoutPanel7.RowStyles.Add(new RowStyle(SizeType.Percent, 41.6666679F));
            uiTableLayoutPanel7.RowStyles.Add(new RowStyle(SizeType.Percent, 58.3333321F));
            uiTableLayoutPanel7.RowStyles.Add(new RowStyle(SizeType.Absolute, 15F));
            uiTableLayoutPanel7.Size = new Size(209, 74);
            uiTableLayoutPanel7.Style = Sunny.UI.UIStyle.Custom;
            uiTableLayoutPanel7.TabIndex = 0;
            uiTableLayoutPanel7.TagString = null;
            // 
            // uiPanel5
            // 
            uiPanel5.Controls.Add(uiTableLayoutPanel8);
            uiPanel5.Dock = DockStyle.Fill;
            uiPanel5.FillColor = Color.FromArgb(22, 26, 33);
            uiPanel5.Font = new Font("Microsoft Sans Serif", 12F);
            uiPanel5.Location = new Point(0, 0);
            uiPanel5.Margin = new Padding(0);
            uiPanel5.MinimumSize = new Size(1, 1);
            uiPanel5.Name = "uiPanel5";
            uiPanel5.Padding = new Padding(20);
            uiPanel5.Radius = 15;
            uiPanel5.RectColor = Color.FromArgb(48, 54, 61);
            uiPanel5.Size = new Size(251, 114);
            uiPanel5.Style = Sunny.UI.UIStyle.Custom;
            uiPanel5.TabIndex = 16;
            uiPanel5.Text = null;
            uiPanel5.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // uiTableLayoutPanel8
            // 
            uiTableLayoutPanel8.BackColor = Color.FromArgb(22, 26, 33);
            uiTableLayoutPanel8.ColumnCount = 1;
            uiTableLayoutPanel8.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            uiTableLayoutPanel8.Controls.Add(uiLabel11, 0, 2);
            uiTableLayoutPanel8.Controls.Add(lblAvgSession, 0, 1);
            uiTableLayoutPanel8.Controls.Add(lbl4, 0, 0);
            uiTableLayoutPanel8.Dock = DockStyle.Fill;
            uiTableLayoutPanel8.Location = new Point(20, 20);
            uiTableLayoutPanel8.Margin = new Padding(0);
            uiTableLayoutPanel8.Name = "uiTableLayoutPanel8";
            uiTableLayoutPanel8.RowCount = 3;
            uiTableLayoutPanel8.RowStyles.Add(new RowStyle(SizeType.Percent, 41.6666679F));
            uiTableLayoutPanel8.RowStyles.Add(new RowStyle(SizeType.Percent, 58.3333321F));
            uiTableLayoutPanel8.RowStyles.Add(new RowStyle(SizeType.Absolute, 15F));
            uiTableLayoutPanel8.Size = new Size(211, 74);
            uiTableLayoutPanel8.Style = Sunny.UI.UIStyle.Custom;
            uiTableLayoutPanel8.TabIndex = 0;
            uiTableLayoutPanel8.TagString = null;
            // 
            // uiTableLayoutPanel3
            // 
            uiTableLayoutPanel3.ColumnCount = 10;
            uiTableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 4.588271F));
            uiTableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 21.3682346F));
            uiTableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 4.85045767F));
            uiTableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 21.23714F));
            uiTableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 2.49077559F));
            uiTableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 137F));
            uiTableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28.2085552F));
            uiTableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 17.3796787F));
            uiTableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 46F));
            uiTableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 114F));
            uiTableLayoutPanel3.Controls.Add(uiDatePicker1, 6, 0);
            uiTableLayoutPanel3.Controls.Add(uiLabel1, 0, 0);
            uiTableLayoutPanel3.Controls.Add(uiLabel2, 2, 0);
            uiTableLayoutPanel3.Controls.Add(btnPrint, 9, 0);
            uiTableLayoutPanel3.Controls.Add(btnExcel, 7, 0);
            uiTableLayoutPanel3.Controls.Add(btnFilter, 5, 0);
            uiTableLayoutPanel3.Controls.Add(dtpFrom, 1, 0);
            uiTableLayoutPanel3.Controls.Add(dtpTo, 3, 0);
            uiTableLayoutPanel3.Dock = DockStyle.Fill;
            uiTableLayoutPanel3.Location = new Point(20, 142);
            uiTableLayoutPanel3.Margin = new Padding(0);
            uiTableLayoutPanel3.Name = "uiTableLayoutPanel3";
            uiTableLayoutPanel3.Padding = new Padding(0, 4, 0, 0);
            uiTableLayoutPanel3.RowCount = 2;
            uiTableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            uiTableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Absolute, 5F));
            uiTableLayoutPanel3.Size = new Size(1049, 48);
            uiTableLayoutPanel3.Style = Sunny.UI.UIStyle.Custom;
            uiTableLayoutPanel3.TabIndex = 1;
            uiTableLayoutPanel3.TagString = null;
            uiTableLayoutPanel3.Paint += uiTableLayoutPanel3_Paint;
            // 
            // dtpTo
            // 
            dtpTo.Dock = DockStyle.Fill;
            dtpTo.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtpTo.Format = DateTimePickerFormat.Short;
            dtpTo.Location = new Point(663, 7);
            dtpTo.Name = "dtpTo";
            dtpTo.RightToLeft = RightToLeft.Yes;
            dtpTo.RightToLeftLayout = true;
            dtpTo.Size = new Size(153, 29);
            dtpTo.TabIndex = 1;
            // 
            // uiTableLayoutPanel4
            // 
            uiTableLayoutPanel4.ColumnCount = 3;
            uiTableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 514F));
            uiTableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 21F));
            uiTableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 514F));
            uiTableLayoutPanel4.Controls.Add(uiPanel2, 2, 0);
            uiTableLayoutPanel4.Controls.Add(uiPanel1, 0, 0);
            uiTableLayoutPanel4.Dock = DockStyle.Fill;
            uiTableLayoutPanel4.Location = new Point(20, 190);
            uiTableLayoutPanel4.Margin = new Padding(0);
            uiTableLayoutPanel4.Name = "uiTableLayoutPanel4";
            uiTableLayoutPanel4.RowCount = 1;
            uiTableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            uiTableLayoutPanel4.Size = new Size(1049, 250);
            uiTableLayoutPanel4.TabIndex = 2;
            uiTableLayoutPanel4.TagString = null;
            // 
            // uiPanel6
            // 
            uiPanel6.Controls.Add(dgvSessions);
            uiPanel6.Dock = DockStyle.Fill;
            uiPanel6.FillColor = Color.FromArgb(22, 26, 33);
            uiPanel6.Font = new Font("Microsoft Sans Serif", 12F);
            uiPanel6.Location = new Point(24, 465);
            uiPanel6.Margin = new Padding(4, 5, 4, 5);
            uiPanel6.MinimumSize = new Size(1, 1);
            uiPanel6.Name = "uiPanel6";
            uiPanel6.Padding = new Padding(15);
            uiPanel6.Radius = 20;
            uiPanel6.RectColor = Color.FromArgb(48, 54, 61);
            uiPanel6.Size = new Size(1041, 215);
            uiPanel6.TabIndex = 3;
            uiPanel6.Text = null;
            uiPanel6.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // dgvSessions
            // 
            dgvSessions.AllowUserToAddRows = false;
            dgvSessions.AllowUserToDeleteRows = false;
            dgvSessions.AllowUserToOrderColumns = true;
            dataGridViewCellStyle11.BackColor = Color.FromArgb(235, 243, 255);
            dataGridViewCellStyle11.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dgvSessions.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle11;
            dgvSessions.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSessions.BackgroundColor = Color.FromArgb(22, 26, 33);
            dgvSessions.BorderStyle = BorderStyle.Fixed3D;
            dgvSessions.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvSessions.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle12.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle12.BackColor = Color.FromArgb(80, 160, 255);
            dataGridViewCellStyle12.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle12.ForeColor = Color.White;
            dataGridViewCellStyle12.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle12.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle12.WrapMode = DataGridViewTriState.True;
            dgvSessions.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle12;
            dgvSessions.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle13.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle13.BackColor = SystemColors.Window;
            dataGridViewCellStyle13.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle13.ForeColor = Color.FromArgb(48, 48, 48);
            dataGridViewCellStyle13.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle13.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle13.WrapMode = DataGridViewTriState.False;
            dgvSessions.DefaultCellStyle = dataGridViewCellStyle13;
            dgvSessions.Dock = DockStyle.Fill;
            dgvSessions.EnableHeadersVisualStyles = false;
            dgvSessions.Font = new Font("Microsoft Sans Serif", 12F);
            dgvSessions.GridColor = Color.FromArgb(48, 54, 61);
            dgvSessions.Location = new Point(15, 15);
            dgvSessions.Name = "dgvSessions";
            dgvSessions.ReadOnly = true;
            dgvSessions.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle14.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle14.BackColor = Color.FromArgb(235, 243, 255);
            dataGridViewCellStyle14.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle14.ForeColor = Color.FromArgb(48, 48, 48);
            dataGridViewCellStyle14.SelectionBackColor = Color.FromArgb(80, 160, 255);
            dataGridViewCellStyle14.SelectionForeColor = Color.White;
            dataGridViewCellStyle14.WrapMode = DataGridViewTriState.True;
            dgvSessions.RowHeadersDefaultCellStyle = dataGridViewCellStyle14;
            dgvSessions.RowHeadersVisible = false;
            dgvSessions.RowHeadersWidth = 40;
            dataGridViewCellStyle15.BackColor = Color.White;
            dataGridViewCellStyle15.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dgvSessions.RowsDefaultCellStyle = dataGridViewCellStyle15;
            dgvSessions.RowTemplate.Height = 44;
            dgvSessions.SelectedIndex = -1;
            dgvSessions.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSessions.Size = new Size(1011, 185);
            dgvSessions.StripeOddColor = Color.FromArgb(235, 243, 255);
            dgvSessions.TabIndex = 8;
            // 
            // ucReports
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(13, 17, 23);
            Controls.Add(uiTableLayoutPanel1);
            Name = "ucReports";
            RightToLeft = RightToLeft.Yes;
            Size = new Size(1089, 709);
            uiPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvByGame).EndInit();
            uiPanel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvDaily).EndInit();
            pnlTotalCount.ResumeLayout(false);
            uiTableLayoutPanel5.ResumeLayout(false);
            uiTableLayoutPanel5.PerformLayout();
            uiTableLayoutPanel1.ResumeLayout(false);
            uiTableLayoutPanel2.ResumeLayout(false);
            uiPanel3.ResumeLayout(false);
            uiTableLayoutPanel6.ResumeLayout(false);
            uiTableLayoutPanel6.PerformLayout();
            uiPanel4.ResumeLayout(false);
            uiTableLayoutPanel7.ResumeLayout(false);
            uiTableLayoutPanel7.PerformLayout();
            uiPanel5.ResumeLayout(false);
            uiTableLayoutPanel8.ResumeLayout(false);
            uiTableLayoutPanel8.PerformLayout();
            uiTableLayoutPanel3.ResumeLayout(false);
            uiTableLayoutPanel3.PerformLayout();
            uiTableLayoutPanel4.ResumeLayout(false);
            uiPanel6.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvSessions).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Sunny.UI.UIButton btnFilter;
        private Sunny.UI.UIButton btnExcel;
        private Sunny.UI.UIButton btnPrint;
        private Sunny.UI.UILabel lblFooter;
        private Sunny.UI.UILabel uiLabel1;
        private Sunny.UI.UILabel uiLabel2;
        private Sunny.UI.UIPanel uiPanel1;
        private Sunny.UI.UIPanel uiPanel2;
        private Sunny.UI.UILabel uiLabel4;
        private Sunny.UI.UILabel uiLabel11;
        private Sunny.UI.UILabel lbl4;
        private Sunny.UI.UILabel lblAvgSession;
        private Sunny.UI.UILabel uiLabel8;
        private Sunny.UI.UILabel lbl3;
        private Sunny.UI.UILabel lblSessionsCount;
        private Sunny.UI.UILabel uiLabel5;
        private Sunny.UI.UILabel lbl2;
        private Sunny.UI.UILabel lblTotalRevenue;
        private Sunny.UI.UIPanel pnlTotalCount;
        private Sunny.UI.UILabel uiLabel3;
        private Sunny.UI.UILabel lblTodayRevenue;
        private Sunny.UI.UILabel lbl1;
        private Sunny.UI.UITableLayoutPanel uiTableLayoutPanel1;
        private Sunny.UI.UITableLayoutPanel uiTableLayoutPanel2;
        private Sunny.UI.UITableLayoutPanel uiTableLayoutPanel3;
        private Sunny.UI.UITableLayoutPanel uiTableLayoutPanel4;
        private Sunny.UI.UITableLayoutPanel uiTableLayoutPanel5;
        private Sunny.UI.UIPanel uiPanel3;
        private Sunny.UI.UITableLayoutPanel uiTableLayoutPanel6;
        private Sunny.UI.UIPanel uiPanel4;
        private Sunny.UI.UITableLayoutPanel uiTableLayoutPanel7;
        private Sunny.UI.UIPanel uiPanel5;
        private Sunny.UI.UITableLayoutPanel uiTableLayoutPanel8;
        private Sunny.UI.UIDataGridView dgvByGame;
        private Sunny.UI.UIDataGridView dgvDaily;
        private DateTimePicker dtpFrom;
        private Sunny.UI.UIPanel uiPanel6;
        private Sunny.UI.UIDataGridView dgvSessions;
        private Sunny.UI.UIDatePicker uiDatePicker1;
        private DateTimePicker dtpTo;
    }
}
