namespace GamesClub_PL
{
    partial class ucMembers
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
            dgvMembers = new Sunny.UI.UIDataGridView();
            lblFooter = new Sunny.UI.UILabel();
            txtbSearch = new Sunny.UI.UITextBox();
            pnlTotalCount = new Sunny.UI.UIPanel();
            uiLabel3 = new Sunny.UI.UILabel();
            lblTotalCount = new Sunny.UI.UILabel();
            lbl1 = new Sunny.UI.UILabel();
            pnlActiveCount = new Sunny.UI.UIPanel();
            uiLabel5 = new Sunny.UI.UILabel();
            lbl2 = new Sunny.UI.UILabel();
            lblActiveCount = new Sunny.UI.UILabel();
            pnlRegularCount = new Sunny.UI.UIPanel();
            uiLabel8 = new Sunny.UI.UILabel();
            lbl3 = new Sunny.UI.UILabel();
            lblRegularCount = new Sunny.UI.UILabel();
            pnlInactiveCount = new Sunny.UI.UIPanel();
            uiLabel11 = new Sunny.UI.UILabel();
            lbl4 = new Sunny.UI.UILabel();
            lblInactiveCount = new Sunny.UI.UILabel();
            cmbStatusFilter = new Sunny.UI.UIComboBox();
            cmbGameFilter = new Sunny.UI.UIComboBox();
            btnRefresh = new Sunny.UI.UIButton();
            uiButton2 = new Sunny.UI.UIButton();
            ((System.ComponentModel.ISupportInitialize)dgvMembers).BeginInit();
            pnlTotalCount.SuspendLayout();
            pnlActiveCount.SuspendLayout();
            pnlRegularCount.SuspendLayout();
            pnlInactiveCount.SuspendLayout();
            SuspendLayout();
            // 
            // dgvMembers
            // 
            dgvMembers.AllowUserToAddRows = false;
            dgvMembers.AllowUserToDeleteRows = false;
            dgvMembers.AllowUserToOrderColumns = true;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(235, 243, 255);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dgvMembers.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvMembers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMembers.BackgroundColor = Color.FromArgb(13, 17, 23);
            dgvMembers.BorderStyle = BorderStyle.None;
            dgvMembers.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvMembers.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(80, 160, 255);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvMembers.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvMembers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Window;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvMembers.DefaultCellStyle = dataGridViewCellStyle3;
            dgvMembers.EnableHeadersVisualStyles = false;
            dgvMembers.Font = new Font("Microsoft Sans Serif", 12F);
            dgvMembers.GridColor = Color.FromArgb(48, 54, 61);
            dgvMembers.Location = new Point(20, 265);
            dgvMembers.Name = "dgvMembers";
            dgvMembers.ReadOnly = true;
            dgvMembers.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = Color.FromArgb(235, 243, 255);
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle4.ForeColor = Color.FromArgb(48, 48, 48);
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(80, 160, 255);
            dataGridViewCellStyle4.SelectionForeColor = Color.White;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
            dgvMembers.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            dgvMembers.RowHeadersVisible = false;
            dataGridViewCellStyle5.BackColor = Color.White;
            dataGridViewCellStyle5.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dgvMembers.RowsDefaultCellStyle = dataGridViewCellStyle5;
            dgvMembers.RowTemplate.Height = 44;
            dgvMembers.SelectedIndex = -1;
            dgvMembers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMembers.Size = new Size(1048, 350);
            dgvMembers.StripeOddColor = Color.FromArgb(235, 243, 255);
            dgvMembers.TabIndex = 0;
            // 
            // lblFooter
            // 
            lblFooter.Font = new Font("Microsoft Sans Serif", 12F);
            lblFooter.ForeColor = Color.FromArgb(48, 48, 48);
            lblFooter.Location = new Point(913, 674);
            lblFooter.Name = "lblFooter";
            lblFooter.Size = new Size(160, 23);
            lblFooter.TabIndex = 1;
            lblFooter.Text = "Total";
            // 
            // txtbSearch
            // 
            txtbSearch.BackColor = Color.FromArgb(22, 27, 34);
            txtbSearch.FillColor = Color.FromArgb(22, 27, 34);
            txtbSearch.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtbSearch.ForeColor = Color.FromArgb(230, 237, 243);
            txtbSearch.Location = new Point(552, 195);
            txtbSearch.Margin = new Padding(4, 5, 4, 5);
            txtbSearch.MinimumSize = new Size(1, 16);
            txtbSearch.Name = "txtbSearch";
            txtbSearch.Padding = new Padding(5);
            txtbSearch.Radius = 15;
            txtbSearch.ShowText = false;
            txtbSearch.Size = new Size(516, 34);
            txtbSearch.TabIndex = 2;
            txtbSearch.Text = "🔍  البحث باسم اللاعب أو الهاتف...";
            txtbSearch.TextAlignment = ContentAlignment.MiddleLeft;
            txtbSearch.Watermark = "";
            txtbSearch.TextChanged += txtbSearch_TextChanged;
            // 
            // pnlTotalCount
            // 
            pnlTotalCount.Controls.Add(uiLabel3);
            pnlTotalCount.Controls.Add(lblTotalCount);
            pnlTotalCount.Controls.Add(lbl1);
            pnlTotalCount.FillColor = Color.FromArgb(22, 26, 33);
            pnlTotalCount.Font = new Font("Microsoft Sans Serif", 12F);
            pnlTotalCount.Location = new Point(818, 24);
            pnlTotalCount.Margin = new Padding(4, 5, 4, 5);
            pnlTotalCount.MinimumSize = new Size(1, 1);
            pnlTotalCount.Name = "pnlTotalCount";
            pnlTotalCount.Padding = new Padding(12);
            pnlTotalCount.Radius = 30;
            pnlTotalCount.Size = new Size(250, 135);
            pnlTotalCount.TabIndex = 3;
            pnlTotalCount.Text = null;
            pnlTotalCount.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // uiLabel3
            // 
            uiLabel3.BackColor = Color.Transparent;
            uiLabel3.Font = new Font("Microsoft Sans Serif", 12F);
            uiLabel3.ForeColor = Color.White;
            uiLabel3.Location = new Point(128, 95);
            uiLabel3.Name = "uiLabel3";
            uiLabel3.Size = new Size(100, 23);
            uiLabel3.TabIndex = 0;
            uiLabel3.Text = "+3 هذا الشهر";
            // 
            // lblTotalCount
            // 
            lblTotalCount.BackColor = Color.Transparent;
            lblTotalCount.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold);
            lblTotalCount.ForeColor = Color.FromArgb(88, 166, 255);
            lblTotalCount.Location = new Point(128, 47);
            lblTotalCount.Name = "lblTotalCount";
            lblTotalCount.Size = new Size(100, 40);
            lblTotalCount.TabIndex = 0;
            lblTotalCount.Text = "128";
            // 
            // lbl1
            // 
            lbl1.BackColor = Color.Transparent;
            lbl1.Font = new Font("Microsoft Sans Serif", 12F);
            lbl1.ForeColor = Color.FromArgb(88, 166, 255);
            lbl1.Location = new Point(110, 16);
            lbl1.Name = "lbl1";
            lbl1.Size = new Size(100, 23);
            lbl1.TabIndex = 0;
            lbl1.Text = "إجمالي الأعضاء";
            // 
            // pnlActiveCount
            // 
            pnlActiveCount.Controls.Add(uiLabel5);
            pnlActiveCount.Controls.Add(lbl2);
            pnlActiveCount.Controls.Add(lblActiveCount);
            pnlActiveCount.FillColor = Color.FromArgb(22, 26, 33);
            pnlActiveCount.Font = new Font("Microsoft Sans Serif", 12F);
            pnlActiveCount.Location = new Point(552, 24);
            pnlActiveCount.Margin = new Padding(4, 5, 4, 5);
            pnlActiveCount.MinimumSize = new Size(1, 1);
            pnlActiveCount.Name = "pnlActiveCount";
            pnlActiveCount.Padding = new Padding(12);
            pnlActiveCount.Radius = 30;
            pnlActiveCount.Size = new Size(250, 135);
            pnlActiveCount.TabIndex = 3;
            pnlActiveCount.Text = null;
            pnlActiveCount.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // uiLabel5
            // 
            uiLabel5.BackColor = Color.Transparent;
            uiLabel5.Font = new Font("Microsoft Sans Serif", 12F);
            uiLabel5.ForeColor = Color.White;
            uiLabel5.Location = new Point(119, 95);
            uiLabel5.Name = "uiLabel5";
            uiLabel5.Size = new Size(100, 23);
            uiLabel5.TabIndex = 0;
            uiLabel5.Text = "73% من الإجمالي";
            // 
            // lbl2
            // 
            lbl2.BackColor = Color.Transparent;
            lbl2.Font = new Font("Microsoft Sans Serif", 12F);
            lbl2.ForeColor = Color.FromArgb(63, 185, 80);
            lbl2.Location = new Point(101, 16);
            lbl2.Name = "lbl2";
            lbl2.Size = new Size(100, 23);
            lbl2.TabIndex = 0;
            lbl2.Text = "نشطون";
            // 
            // lblActiveCount
            // 
            lblActiveCount.BackColor = Color.Transparent;
            lblActiveCount.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold);
            lblActiveCount.ForeColor = Color.FromArgb(63, 185, 80);
            lblActiveCount.Location = new Point(119, 47);
            lblActiveCount.Name = "lblActiveCount";
            lblActiveCount.Size = new Size(100, 40);
            lblActiveCount.TabIndex = 0;
            lblActiveCount.Text = "94";
            // 
            // pnlRegularCount
            // 
            pnlRegularCount.Controls.Add(uiLabel8);
            pnlRegularCount.Controls.Add(lbl3);
            pnlRegularCount.Controls.Add(lblRegularCount);
            pnlRegularCount.FillColor = Color.FromArgb(22, 26, 33);
            pnlRegularCount.Font = new Font("Microsoft Sans Serif", 12F);
            pnlRegularCount.Location = new Point(286, 24);
            pnlRegularCount.Margin = new Padding(4, 5, 4, 5);
            pnlRegularCount.MinimumSize = new Size(1, 1);
            pnlRegularCount.Name = "pnlRegularCount";
            pnlRegularCount.Padding = new Padding(12);
            pnlRegularCount.Radius = 30;
            pnlRegularCount.Size = new Size(250, 135);
            pnlRegularCount.TabIndex = 3;
            pnlRegularCount.Text = null;
            pnlRegularCount.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // uiLabel8
            // 
            uiLabel8.BackColor = Color.Transparent;
            uiLabel8.Font = new Font("Microsoft Sans Serif", 12F);
            uiLabel8.ForeColor = Color.White;
            uiLabel8.Location = new Point(117, 95);
            uiLabel8.Name = "uiLabel8";
            uiLabel8.Size = new Size(100, 23);
            uiLabel8.TabIndex = 0;
            uiLabel8.Text = "خصم مفعل";
            // 
            // lbl3
            // 
            lbl3.BackColor = Color.Transparent;
            lbl3.Font = new Font("Microsoft Sans Serif", 12F);
            lbl3.ForeColor = Color.FromArgb(188, 140, 255);
            lbl3.Location = new Point(99, 16);
            lbl3.Name = "lbl3";
            lbl3.Size = new Size(100, 23);
            lbl3.TabIndex = 0;
            lbl3.Text = "دائمون";
            // 
            // lblRegularCount
            // 
            lblRegularCount.BackColor = Color.Transparent;
            lblRegularCount.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold);
            lblRegularCount.ForeColor = Color.FromArgb(188, 140, 255);
            lblRegularCount.Location = new Point(117, 47);
            lblRegularCount.Name = "lblRegularCount";
            lblRegularCount.Size = new Size(100, 40);
            lblRegularCount.TabIndex = 0;
            lblRegularCount.Text = "41";
            // 
            // pnlInactiveCount
            // 
            pnlInactiveCount.Controls.Add(uiLabel11);
            pnlInactiveCount.Controls.Add(lbl4);
            pnlInactiveCount.Controls.Add(lblInactiveCount);
            pnlInactiveCount.FillColor = Color.FromArgb(22, 26, 33);
            pnlInactiveCount.Font = new Font("Microsoft Sans Serif", 12F);
            pnlInactiveCount.Location = new Point(20, 24);
            pnlInactiveCount.Margin = new Padding(4, 5, 4, 5);
            pnlInactiveCount.MinimumSize = new Size(1, 1);
            pnlInactiveCount.Name = "pnlInactiveCount";
            pnlInactiveCount.Padding = new Padding(12);
            pnlInactiveCount.Radius = 30;
            pnlInactiveCount.Size = new Size(250, 135);
            pnlInactiveCount.TabIndex = 3;
            pnlInactiveCount.Text = null;
            pnlInactiveCount.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // uiLabel11
            // 
            uiLabel11.BackColor = Color.Transparent;
            uiLabel11.Font = new Font("Microsoft Sans Serif", 12F);
            uiLabel11.ForeColor = Color.White;
            uiLabel11.Location = new Point(114, 95);
            uiLabel11.Name = "uiLabel11";
            uiLabel11.Size = new Size(100, 23);
            uiLabel11.TabIndex = 0;
            uiLabel11.Text = "أكثر من 30 يوم";
            // 
            // lbl4
            // 
            lbl4.BackColor = Color.Transparent;
            lbl4.Font = new Font("Microsoft Sans Serif", 12F);
            lbl4.ForeColor = Color.FromArgb(210, 153, 34);
            lbl4.Location = new Point(96, 16);
            lbl4.Name = "lbl4";
            lbl4.Size = new Size(100, 23);
            lbl4.TabIndex = 0;
            lbl4.Text = "غير نشطين";
            // 
            // lblInactiveCount
            // 
            lblInactiveCount.BackColor = Color.Transparent;
            lblInactiveCount.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold);
            lblInactiveCount.ForeColor = Color.FromArgb(210, 153, 34);
            lblInactiveCount.Location = new Point(114, 47);
            lblInactiveCount.Name = "lblInactiveCount";
            lblInactiveCount.Size = new Size(100, 40);
            lblInactiveCount.TabIndex = 0;
            lblInactiveCount.Text = "34";
            // 
            // cmbStatusFilter
            // 
            cmbStatusFilter.BackColor = Color.FromArgb(22, 27, 34);
            cmbStatusFilter.DataSource = null;
            cmbStatusFilter.DropDownStyle = Sunny.UI.UIDropDownStyle.DropDownList;
            cmbStatusFilter.FillColor = Color.FromArgb(22, 27, 34);
            cmbStatusFilter.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbStatusFilter.ForeColor = Color.FromArgb(230, 237, 243);
            cmbStatusFilter.ItemHoverColor = Color.FromArgb(155, 200, 255);
            cmbStatusFilter.Items.AddRange(new object[] { "جميع الحالات", "نشط", "غير نشط", "دائم" });
            cmbStatusFilter.ItemSelectForeColor = Color.FromArgb(235, 243, 255);
            cmbStatusFilter.Location = new Point(408, 195);
            cmbStatusFilter.Margin = new Padding(4, 5, 4, 5);
            cmbStatusFilter.MinimumSize = new Size(63, 0);
            cmbStatusFilter.Name = "cmbStatusFilter";
            cmbStatusFilter.Padding = new Padding(0, 0, 30, 2);
            cmbStatusFilter.RightToLeft = RightToLeft.Yes;
            cmbStatusFilter.Size = new Size(128, 34);
            cmbStatusFilter.SymbolSize = 24;
            cmbStatusFilter.TabIndex = 0;
            cmbStatusFilter.Text = "جميع الحالات";
            cmbStatusFilter.TextAlignment = ContentAlignment.MiddleCenter;
            cmbStatusFilter.Watermark = "";
            // 
            // cmbGameFilter
            // 
            cmbGameFilter.BackColor = Color.FromArgb(22, 27, 34);
            cmbGameFilter.DataSource = null;
            cmbGameFilter.DropDownStyle = Sunny.UI.UIDropDownStyle.DropDownList;
            cmbGameFilter.FillColor = Color.FromArgb(22, 27, 34);
            cmbGameFilter.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbGameFilter.ForeColor = Color.FromArgb(230, 237, 243);
            cmbGameFilter.ItemHoverColor = Color.FromArgb(155, 200, 255);
            cmbGameFilter.Items.AddRange(new object[] { "تنس الطاولة", "PlayStation", "جميع الألعاب", "بلياردو" });
            cmbGameFilter.ItemSelectForeColor = Color.FromArgb(235, 243, 255);
            cmbGameFilter.Location = new Point(260, 195);
            cmbGameFilter.Margin = new Padding(4, 5, 4, 5);
            cmbGameFilter.MinimumSize = new Size(63, 0);
            cmbGameFilter.Name = "cmbGameFilter";
            cmbGameFilter.Padding = new Padding(0, 0, 30, 2);
            cmbGameFilter.Size = new Size(128, 34);
            cmbGameFilter.SymbolSize = 24;
            cmbGameFilter.TabIndex = 4;
            cmbGameFilter.Text = "تنس طاولة";
            cmbGameFilter.TextAlignment = ContentAlignment.MiddleCenter;
            cmbGameFilter.Watermark = "";
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.FromArgb(33, 38, 45);
            btnRefresh.Cursor = Cursors.Hand;
            btnRefresh.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRefresh.ForeColor = Color.FromArgb(230, 237, 243);
            btnRefresh.Location = new Point(140, 195);
            btnRefresh.MinimumSize = new Size(1, 1);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(100, 35);
            btnRefresh.Style = Sunny.UI.UIStyle.Custom;
            btnRefresh.TabIndex = 5;
            btnRefresh.Text = "↻  تحديث";
            btnRefresh.TipsFont = new Font("Microsoft Sans Serif", 9F);
            // 
            // uiButton2
            // 
            uiButton2.Font = new Font("Microsoft Sans Serif", 12F);
            uiButton2.Location = new Point(20, 195);
            uiButton2.MinimumSize = new Size(1, 1);
            uiButton2.Name = "uiButton2";
            uiButton2.Size = new Size(100, 35);
            uiButton2.TabIndex = 5;
            uiButton2.Text = "uiButton1";
            uiButton2.TipsFont = new Font("Microsoft Sans Serif", 9F);
            // 
            // ucMembers
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(13, 17, 23);
            Controls.Add(uiButton2);
            Controls.Add(btnRefresh);
            Controls.Add(cmbGameFilter);
            Controls.Add(cmbStatusFilter);
            Controls.Add(pnlInactiveCount);
            Controls.Add(pnlRegularCount);
            Controls.Add(pnlActiveCount);
            Controls.Add(pnlTotalCount);
            Controls.Add(txtbSearch);
            Controls.Add(lblFooter);
            Controls.Add(dgvMembers);
            Name = "ucMembers";
            RightToLeft = RightToLeft.Yes;
            Size = new Size(1089, 709);
            ((System.ComponentModel.ISupportInitialize)dgvMembers).EndInit();
            pnlTotalCount.ResumeLayout(false);
            pnlActiveCount.ResumeLayout(false);
            pnlRegularCount.ResumeLayout(false);
            pnlInactiveCount.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Sunny.UI.UIDataGridView dgvMembers;
        private Sunny.UI.UILabel lblFooter;
        private Sunny.UI.UITextBox txtbSearch;
        private Sunny.UI.UIPanel pnlTotalCount;
        private Sunny.UI.UIPanel pnlActiveCount;
        private Sunny.UI.UIPanel pnlRegularCount;
        private Sunny.UI.UIPanel pnlInactiveCount;
        private Sunny.UI.UIComboBox cmbStatusFilter;
        private Sunny.UI.UIComboBox cmbGameFilter;
        private Sunny.UI.UIButton btnRefresh;
        private Sunny.UI.UIButton uiButton2;
        private Sunny.UI.UILabel uiLabel3;
        private Sunny.UI.UILabel lblTotalCount;
        private Sunny.UI.UILabel lbl1;
        private Sunny.UI.UILabel uiLabel5;
        private Sunny.UI.UILabel lbl2;
        private Sunny.UI.UILabel lblActiveCount;
        private Sunny.UI.UILabel uiLabel8;
        private Sunny.UI.UILabel lbl3;
        private Sunny.UI.UILabel lblRegularCount;
        private Sunny.UI.UILabel uiLabel11;
        private Sunny.UI.UILabel lbl4;
        private Sunny.UI.UILabel lblInactiveCount;
    }
}
