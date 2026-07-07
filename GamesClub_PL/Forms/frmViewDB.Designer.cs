using GamesClub_PL.Properties;

namespace GamesClub_PL
{
    partial class frmViewDB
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
            dtpTo = new DateTimePicker();
            dtpFrom = new DateTimePicker();
            btnBackup = new Button();
            btnExport = new Button();
            btnClearFilter = new Button();
            btnFilter = new Button();
            btnDelete = new Button();
            lblTotal = new Label();
            btnPrint = new Button();
            btnClose = new Button();
            btnRefresh = new Button();
            lblRevenue = new Label();
            dgvSessions = new DataGridView();
            splitContainer1 = new SplitContainer();
            splitContainer2 = new SplitContainer();
            toolTip1 = new ToolTip(components);
            ((System.ComponentModel.ISupportInitialize)dgvSessions).BeginInit();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer2).BeginInit();
            splitContainer2.Panel1.SuspendLayout();
            splitContainer2.Panel2.SuspendLayout();
            splitContainer2.SuspendLayout();
            SuspendLayout();
            // 
            // dtpTo
            // 
            dtpTo.Format = DateTimePickerFormat.Custom;
            dtpTo.Location = new Point(405, 35);
            dtpTo.MaxDate = new DateTime(2050, 12, 31, 0, 0, 0, 0);
            dtpTo.MinDate = new DateTime(2020, 1, 1, 0, 0, 0, 0);
            dtpTo.Name = "dtpTo";
            dtpTo.Size = new Size(122, 29);
            dtpTo.TabIndex = 11;
            toolTip1.SetToolTip(dtpTo, "إلى تاريخ");
            // 
            // dtpFrom
            // 
            dtpFrom.CustomFormat = "";
            dtpFrom.Format = DateTimePickerFormat.Custom;
            dtpFrom.Location = new Point(405, 5);
            dtpFrom.MaxDate = new DateTime(2050, 12, 31, 0, 0, 0, 0);
            dtpFrom.MinDate = new DateTime(2020, 1, 1, 0, 0, 0, 0);
            dtpFrom.Name = "dtpFrom";
            dtpFrom.Size = new Size(122, 29);
            dtpFrom.TabIndex = 10;
            toolTip1.SetToolTip(dtpFrom, "من تاريخ");
            // 
            // btnBackup
            // 
            btnBackup.Image = Resources.Backup_restore_48;
            btnBackup.Location = new Point(664, 5);
            btnBackup.Name = "btnBackup";
            btnBackup.Size = new Size(67, 63);
            btnBackup.TabIndex = 9;
            toolTip1.SetToolTip(btnBackup, "نسخة احتياطية");
            btnBackup.UseVisualStyleBackColor = true;
            btnBackup.Click += btnBackup_Click;
            // 
            // btnExport
            // 
            btnExport.Image = Resources.export_48;
            btnExport.Location = new Point(732, 5);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(67, 63);
            btnExport.TabIndex = 8;
            toolTip1.SetToolTip(btnExport, "تصدير ملف");
            btnExport.UseVisualStyleBackColor = true;
            btnExport.Click += btnExport_Click;
            // 
            // btnClearFilter
            // 
            btnClearFilter.Image = Resources.clearTimeFilter_48;
            btnClearFilter.Location = new Point(337, 3);
            btnClearFilter.Name = "btnClearFilter";
            btnClearFilter.Size = new Size(67, 63);
            btnClearFilter.TabIndex = 7;
            toolTip1.SetToolTip(btnClearFilter, "مسح الفلتر");
            btnClearFilter.UseVisualStyleBackColor = true;
            btnClearFilter.Click += btnClearFilter_Click;
            // 
            // btnFilter
            // 
            btnFilter.Image = Resources.timeFilter_48;
            btnFilter.Location = new Point(528, 5);
            btnFilter.Name = "btnFilter";
            btnFilter.Size = new Size(67, 63);
            btnFilter.TabIndex = 6;
            toolTip1.SetToolTip(btnFilter, "فلتر بالتاريخ والوقت");
            btnFilter.UseVisualStyleBackColor = true;
            btnFilter.Click += btnFilter_Click;
            // 
            // btnDelete
            // 
            btnDelete.Image = Resources.delete_48;
            btnDelete.Location = new Point(596, 5);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(67, 63);
            btnDelete.TabIndex = 5;
            toolTip1.SetToolTip(btnDelete, "حذف");
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Microsoft Sans Serif", 10F);
            lblTotal.ForeColor = Color.DarkGreen;
            lblTotal.Location = new Point(730, 9);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(115, 17);
            lblTotal.TabIndex = 4;
            lblTotal.Text = "TOTAL Revenue";
            // 
            // btnPrint
            // 
            btnPrint.Image = Resources.Print_48;
            btnPrint.Location = new Point(800, 5);
            btnPrint.Name = "btnPrint";
            btnPrint.Size = new Size(67, 63);
            btnPrint.TabIndex = 3;
            toolTip1.SetToolTip(btnPrint, "معاينة الطباعة");
            btnPrint.UseVisualStyleBackColor = true;
            btnPrint.Click += btnPrint_Click;
            // 
            // btnClose
            // 
            btnClose.Image = Resources.Close1_48;
            btnClose.Location = new Point(9, 3);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(67, 63);
            btnClose.TabIndex = 2;
            toolTip1.SetToolTip(btnClose, "غلق");
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.Image = Resources.refresh_48;
            btnRefresh.Location = new Point(868, 5);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(67, 63);
            btnRefresh.TabIndex = 1;
            toolTip1.SetToolTip(btnRefresh, "تحديث");
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // lblRevenue
            // 
            lblRevenue.AutoSize = true;
            lblRevenue.Font = new Font("Microsoft Sans Serif", 10F);
            lblRevenue.ForeColor = Color.DarkGreen;
            lblRevenue.Location = new Point(45, 9);
            lblRevenue.Name = "lblRevenue";
            lblRevenue.Size = new Size(119, 17);
            lblRevenue.TabIndex = 0;
            lblRevenue.Text = "Today's Revenue";
            // 
            // dgvSessions
            // 
            dgvSessions.AllowUserToAddRows = false;
            dgvSessions.AllowUserToDeleteRows = false;
            dgvSessions.AllowUserToOrderColumns = true;
            dgvSessions.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSessions.Dock = DockStyle.Fill;
            dgvSessions.Location = new Point(0, 0);
            dgvSessions.Name = "dgvSessions";
            dgvSessions.ReadOnly = true;
            dgvSessions.Size = new Size(941, 703);
            dgvSessions.TabIndex = 1;
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 0);
            splitContainer1.Name = "splitContainer1";
            splitContainer1.Orientation = Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(btnClose);
            splitContainer1.Panel1.Controls.Add(btnClearFilter);
            splitContainer1.Panel1.Controls.Add(dtpTo);
            splitContainer1.Panel1.Controls.Add(btnFilter);
            splitContainer1.Panel1.Controls.Add(btnDelete);
            splitContainer1.Panel1.Controls.Add(dtpFrom);
            splitContainer1.Panel1.Controls.Add(btnRefresh);
            splitContainer1.Panel1.Controls.Add(btnBackup);
            splitContainer1.Panel1.Controls.Add(btnPrint);
            splitContainer1.Panel1.Controls.Add(btnExport);
            splitContainer1.Panel1.RightToLeft = RightToLeft.Yes;
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(splitContainer2);
            splitContainer1.Panel2.RightToLeft = RightToLeft.Yes;
            splitContainer1.RightToLeft = RightToLeft.Yes;
            splitContainer1.Size = new Size(941, 820);
            splitContainer1.SplitterDistance = 69;
            splitContainer1.TabIndex = 5;
            // 
            // splitContainer2
            // 
            splitContainer2.Dock = DockStyle.Fill;
            splitContainer2.Location = new Point(0, 0);
            splitContainer2.Name = "splitContainer2";
            splitContainer2.Orientation = Orientation.Horizontal;
            // 
            // splitContainer2.Panel1
            // 
            splitContainer2.Panel1.Controls.Add(dgvSessions);
            splitContainer2.Panel1.RightToLeft = RightToLeft.Yes;
            // 
            // splitContainer2.Panel2
            // 
            splitContainer2.Panel2.Controls.Add(lblRevenue);
            splitContainer2.Panel2.Controls.Add(lblTotal);
            splitContainer2.Panel2.RightToLeft = RightToLeft.Yes;
            splitContainer2.Size = new Size(941, 747);
            splitContainer2.SplitterDistance = 703;
            splitContainer2.TabIndex = 5;
            // 
            // frmViewDB
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(941, 820);
            Controls.Add(splitContainer1);
            Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(4);
            MaximizeBox = false;
            Name = "frmViewDB";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "عرض جميع جلسات الألعاب";
            ((System.ComponentModel.ISupportInitialize)dgvSessions).EndInit();
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            splitContainer2.Panel1.ResumeLayout(false);
            splitContainer2.Panel2.ResumeLayout(false);
            splitContainer2.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer2).EndInit();
            splitContainer2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private Button btnClose;
        private Button btnRefresh;
        private Label lblRevenue;
        private DataGridView dgvSessions;
        private Button btnPrint;
        private Label lblTotal;
        private Button btnDelete;
        private Button btnBackup;
        private Button btnExport;
        private Button btnClearFilter;
        private Button btnFilter;
        private DateTimePicker dtpFrom;
        private DateTimePicker dtpTo;
        private SplitContainer splitContainer1;
        private SplitContainer splitContainer2;
        private ToolTip toolTip1;
    }
}