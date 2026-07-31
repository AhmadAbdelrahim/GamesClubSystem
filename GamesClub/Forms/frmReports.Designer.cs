//using GamesClub_PL.Properties;

using GamesClub_PL.Properties;

namespace GamesClub
{
    partial class frmReports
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
            dgvReport = new DataGridView();
            btnDaily = new Button();
            btnMonthly = new Button();
            btnTableStats = new Button();
            btnPrint = new Button();
            lblReportTitle = new Label();
            lblTotalRows = new Label();
            btnExport = new Button();
            btnClose = new Button();
            splitContainer2 = new SplitContainer();
            splitContainer3 = new SplitContainer();
            toolTip1 = new ToolTip(components);
            ((System.ComponentModel.ISupportInitialize)dgvReport).BeginInit();
            ((System.ComponentModel.ISupportInitialize)splitContainer2).BeginInit();
            splitContainer2.Panel1.SuspendLayout();
            splitContainer2.Panel2.SuspendLayout();
            splitContainer2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer3).BeginInit();
            splitContainer3.Panel1.SuspendLayout();
            splitContainer3.Panel2.SuspendLayout();
            splitContainer3.SuspendLayout();
            SuspendLayout();
            // 
            // dgvReport
            // 
            dgvReport.AllowUserToAddRows = false;
            dgvReport.AllowUserToDeleteRows = false;
            dgvReport.AllowUserToOrderColumns = true;
            dgvReport.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReport.Dock = DockStyle.Fill;
            dgvReport.Location = new Point(0, 0);
            dgvReport.Name = "dgvReport";
            dgvReport.ReadOnly = true;
            dgvReport.Size = new Size(854, 646);
            dgvReport.TabIndex = 0;
            // 
            // btnDaily
            // 
            btnDaily.Image = Resources.calendar_icon_161458;
            btnDaily.Location = new Point(774, 7);
            btnDaily.Name = "btnDaily";
            btnDaily.Size = new Size(67, 60);
            btnDaily.TabIndex = 1;
            toolTip1.SetToolTip(btnDaily, "تقرير يومي");
            btnDaily.UseVisualStyleBackColor = true;
            btnDaily.Click += btnDaily_Click;
            // 
            // btnMonthly
            // 
            btnMonthly.Image = Resources.calendar_48;
            btnMonthly.Location = new Point(706, 7);
            btnMonthly.Name = "btnMonthly";
            btnMonthly.Size = new Size(67, 60);
            btnMonthly.TabIndex = 2;
            toolTip1.SetToolTip(btnMonthly, "تقرير شهري");
            btnMonthly.UseVisualStyleBackColor = true;
            btnMonthly.Click += btnMonthly_Click;
            // 
            // btnTableStats
            // 
            btnTableStats.Image = Resources.Stats_48;
            btnTableStats.Location = new Point(638, 7);
            btnTableStats.Name = "btnTableStats";
            btnTableStats.Size = new Size(67, 60);
            btnTableStats.TabIndex = 3;
            toolTip1.SetToolTip(btnTableStats, "احصائيات الترابيزات");
            btnTableStats.UseVisualStyleBackColor = true;
            btnTableStats.Click += btnTableStats_Click;
            // 
            // btnPrint
            // 
            btnPrint.Image = Resources.Print_48;
            btnPrint.Location = new Point(570, 7);
            btnPrint.Name = "btnPrint";
            btnPrint.Size = new Size(67, 60);
            btnPrint.TabIndex = 4;
            toolTip1.SetToolTip(btnPrint, "طباعة");
            btnPrint.UseVisualStyleBackColor = true;
            btnPrint.Click += btnPrint_Click;
            // 
            // lblReportTitle
            // 
            lblReportTitle.AutoSize = true;
            lblReportTitle.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblReportTitle.ForeColor = Color.DarkGreen;
            lblReportTitle.Location = new Point(7, 70);
            lblReportTitle.Name = "lblReportTitle";
            lblReportTitle.Size = new Size(82, 17);
            lblReportTitle.TabIndex = 5;
            lblReportTitle.Text = "Report Title";
            // 
            // lblTotalRows
            // 
            lblTotalRows.AutoSize = true;
            lblTotalRows.Dock = DockStyle.Fill;
            lblTotalRows.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTotalRows.ForeColor = Color.DarkRed;
            lblTotalRows.Location = new Point(0, 0);
            lblTotalRows.Name = "lblTotalRows";
            lblTotalRows.Size = new Size(78, 17);
            lblTotalRows.TabIndex = 6;
            lblTotalRows.Text = "Total Rows";
            // 
            // btnExport
            // 
            btnExport.Image = Resources.export_48;
            btnExport.Location = new Point(502, 7);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(67, 60);
            btnExport.TabIndex = 7;
            toolTip1.SetToolTip(btnExport, "تصدير");
            btnExport.UseVisualStyleBackColor = true;
            btnExport.Click += btnExport_Click;
            // 
            // btnClose
            // 
            btnClose.Image = Resources.Close1_48;
            btnClose.Location = new Point(434, 7);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(67, 60);
            btnClose.TabIndex = 8;
            toolTip1.SetToolTip(btnClose, "غلق");
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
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
            splitContainer2.Panel1.Controls.Add(btnDaily);
            splitContainer2.Panel1.Controls.Add(btnClose);
            splitContainer2.Panel1.Controls.Add(lblReportTitle);
            splitContainer2.Panel1.Controls.Add(btnMonthly);
            splitContainer2.Panel1.Controls.Add(btnPrint);
            splitContainer2.Panel1.Controls.Add(btnExport);
            splitContainer2.Panel1.Controls.Add(btnTableStats);
            splitContainer2.Panel1.RightToLeft = RightToLeft.Yes;
            // 
            // splitContainer2.Panel2
            // 
            splitContainer2.Panel2.Controls.Add(splitContainer3);
            splitContainer2.Panel2.RightToLeft = RightToLeft.Yes;
            splitContainer2.Size = new Size(854, 773);
            splitContainer2.SplitterDistance = 95;
            splitContainer2.SplitterWidth = 3;
            splitContainer2.TabIndex = 10;
            // 
            // splitContainer3
            // 
            splitContainer3.Dock = DockStyle.Fill;
            splitContainer3.Location = new Point(0, 0);
            splitContainer3.Name = "splitContainer3";
            splitContainer3.Orientation = Orientation.Horizontal;
            // 
            // splitContainer3.Panel1
            // 
            splitContainer3.Panel1.Controls.Add(dgvReport);
            splitContainer3.Panel1.RightToLeft = RightToLeft.Yes;
            // 
            // splitContainer3.Panel2
            // 
            splitContainer3.Panel2.Controls.Add(lblTotalRows);
            splitContainer3.Panel2.RightToLeft = RightToLeft.Yes;
            splitContainer3.Size = new Size(854, 675);
            splitContainer3.SplitterDistance = 646;
            splitContainer3.SplitterWidth = 3;
            splitContainer3.TabIndex = 10;
            // 
            // frmReports
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(854, 773);
            Controls.Add(splitContainer2);
            Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            MaximizeBox = false;
            Name = "frmReports";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "التقارير";
            ((System.ComponentModel.ISupportInitialize)dgvReport).EndInit();
            splitContainer2.Panel1.ResumeLayout(false);
            splitContainer2.Panel1.PerformLayout();
            splitContainer2.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer2).EndInit();
            splitContainer2.ResumeLayout(false);
            splitContainer3.Panel1.ResumeLayout(false);
            splitContainer3.Panel2.ResumeLayout(false);
            splitContainer3.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer3).EndInit();
            splitContainer3.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvReport;
        private Button btnDaily;
        private Button btnMonthly;
        private Button btnTableStats;
        private Button btnPrint;
        private Label lblReportTitle;
        private Label lblTotalRows;
        private Button btnExport;
        private Button btnClose;
        private SplitContainer splitContainer2;
        private SplitContainer splitContainer3;
        private ToolTip toolTip1;
    }
}