using GamesClub_PL.Properties;

namespace GamesClub_PL
{
    partial class frmPrintPreview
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
            tableLayoutPanel1 = new TableLayoutPanel();
            printPreviewControl1 = new PrintPreviewControl();
            tableLayoutPanel2 = new TableLayoutPanel();
            btnPrint = new Button();
            btnPageSetup = new Button();
            btnZoomIn = new Button();
            btnFit = new Button();
            btnZoomOut = new Button();
            lblZoom = new Label();
            btnPrevPage = new Button();
            lblPage = new Label();
            btnNextPage = new Button();
            btnClose = new Button();
            toolTip1 = new ToolTip(components);
            tableLayoutPanel1.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Controls.Add(printPreviewControl1, 0, 1);
            tableLayoutPanel1.Controls.Add(tableLayoutPanel2, 0, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 6.0991106F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 93.90089F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 21F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 21F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 21F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 21F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 21F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 21F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 21F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 21F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 21F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 21F));
            tableLayoutPanel1.Size = new Size(1175, 787);
            tableLayoutPanel1.TabIndex = 2;
            // 
            // printPreviewControl1
            // 
            printPreviewControl1.Dock = DockStyle.Fill;
            printPreviewControl1.Location = new Point(3, 51);
            printPreviewControl1.Name = "printPreviewControl1";
            printPreviewControl1.Size = new Size(1169, 733);
            printPreviewControl1.TabIndex = 1;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 11;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 60F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 60F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 60F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 60F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 60F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 60F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 60F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 60F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 60F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 60F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 75F));
            tableLayoutPanel2.Controls.Add(btnPrint, 0, 0);
            tableLayoutPanel2.Controls.Add(btnPageSetup, 1, 0);
            tableLayoutPanel2.Controls.Add(btnZoomIn, 2, 0);
            tableLayoutPanel2.Controls.Add(btnFit, 5, 0);
            tableLayoutPanel2.Controls.Add(btnZoomOut, 4, 0);
            tableLayoutPanel2.Controls.Add(lblZoom, 3, 0);
            tableLayoutPanel2.Controls.Add(btnPrevPage, 6, 0);
            tableLayoutPanel2.Controls.Add(lblPage, 7, 0);
            tableLayoutPanel2.Controls.Add(btnNextPage, 8, 0);
            tableLayoutPanel2.Controls.Add(btnClose, 9, 0);
            tableLayoutPanel2.Dock = DockStyle.Fill;
            tableLayoutPanel2.Location = new Point(3, 3);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RightToLeft = RightToLeft.Yes;
            tableLayoutPanel2.RowCount = 1;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel2.Size = new Size(1169, 42);
            tableLayoutPanel2.TabIndex = 4;
            // 
            // btnPrint
            // 
            btnPrint.Dock = DockStyle.Fill;
            btnPrint.Image = Resources.Print_32;
            btnPrint.Location = new Point(1112, 3);
            btnPrint.Name = "btnPrint";
            btnPrint.Size = new Size(54, 36);
            btnPrint.TabIndex = 8;
            toolTip1.SetToolTip(btnPrint, "طباعة");
            btnPrint.UseVisualStyleBackColor = true;
            btnPrint.Click += btnPrint_Click;
            // 
            // btnPageSetup
            // 
            btnPageSetup.Dock = DockStyle.Fill;
            btnPageSetup.Image = Resources.configure_page_document_32;
            btnPageSetup.Location = new Point(1052, 3);
            btnPageSetup.Name = "btnPageSetup";
            btnPageSetup.Size = new Size(54, 36);
            btnPageSetup.TabIndex = 9;
            toolTip1.SetToolTip(btnPageSetup, "ضبط حجم الصفحة");
            btnPageSetup.UseVisualStyleBackColor = true;
            btnPageSetup.Click += btnPageSetup_Click;
            // 
            // btnZoomIn
            // 
            btnZoomIn.Dock = DockStyle.Fill;
            btnZoomIn.Image = Resources.zoom_in_32;
            btnZoomIn.Location = new Point(992, 3);
            btnZoomIn.Name = "btnZoomIn";
            btnZoomIn.Size = new Size(54, 36);
            btnZoomIn.TabIndex = 10;
            toolTip1.SetToolTip(btnZoomIn, "تكبير");
            btnZoomIn.UseVisualStyleBackColor = true;
            btnZoomIn.Click += btnZoomIn_Click;
            // 
            // btnFit
            // 
            btnFit.Dock = DockStyle.Fill;
            btnFit.Image = Resources.fit_32;
            btnFit.Location = new Point(812, 3);
            btnFit.Name = "btnFit";
            btnFit.Size = new Size(54, 36);
            btnFit.TabIndex = 12;
            toolTip1.SetToolTip(btnFit, "إعادة ضبط حجم الصفحة");
            btnFit.UseVisualStyleBackColor = true;
            btnFit.Click += btnFit_Click;
            // 
            // btnZoomOut
            // 
            btnZoomOut.Dock = DockStyle.Fill;
            btnZoomOut.Image = Resources.zoom_out_32;
            btnZoomOut.Location = new Point(872, 3);
            btnZoomOut.Name = "btnZoomOut";
            btnZoomOut.Size = new Size(54, 36);
            btnZoomOut.TabIndex = 11;
            toolTip1.SetToolTip(btnZoomOut, "تصغير");
            btnZoomOut.UseVisualStyleBackColor = true;
            btnZoomOut.Click += btnZoomOut_Click;
            // 
            // lblZoom
            // 
            lblZoom.Dock = DockStyle.Fill;
            lblZoom.Location = new Point(932, 0);
            lblZoom.Name = "lblZoom";
            lblZoom.Size = new Size(54, 42);
            lblZoom.TabIndex = 6;
            lblZoom.Text = "100%";
            lblZoom.TextAlign = ContentAlignment.MiddleCenter;
            toolTip1.SetToolTip(lblZoom, "نسبة التكبير");
            // 
            // btnPrevPage
            // 
            btnPrevPage.Dock = DockStyle.Fill;
            btnPrevPage.Image = Resources.Prev_32;
            btnPrevPage.Location = new Point(752, 3);
            btnPrevPage.Name = "btnPrevPage";
            btnPrevPage.Size = new Size(54, 36);
            btnPrevPage.TabIndex = 13;
            toolTip1.SetToolTip(btnPrevPage, "السابق");
            btnPrevPage.UseVisualStyleBackColor = true;
            btnPrevPage.Click += btnPrevPage_Click;
            // 
            // lblPage
            // 
            lblPage.Dock = DockStyle.Fill;
            lblPage.Location = new Point(692, 0);
            lblPage.Name = "lblPage";
            lblPage.Size = new Size(54, 42);
            lblPage.TabIndex = 6;
            lblPage.Text = "1/1";
            lblPage.TextAlign = ContentAlignment.MiddleCenter;
            toolTip1.SetToolTip(lblPage, "عدد الصفحات");
            // 
            // btnNextPage
            // 
            btnNextPage.Dock = DockStyle.Fill;
            btnNextPage.Image = Resources.Next_32;
            btnNextPage.Location = new Point(632, 3);
            btnNextPage.Name = "btnNextPage";
            btnNextPage.Size = new Size(54, 36);
            btnNextPage.TabIndex = 14;
            toolTip1.SetToolTip(btnNextPage, "التالي");
            btnNextPage.UseVisualStyleBackColor = true;
            btnNextPage.Click += btnNextPage_Click;
            // 
            // btnClose
            // 
            btnClose.Dock = DockStyle.Fill;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Image = Resources.close_32;
            btnClose.Location = new Point(572, 3);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(54, 36);
            btnClose.TabIndex = 7;
            toolTip1.SetToolTip(btnClose, "إغلاق");
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // frmPrintPreview
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(240, 242, 245);
            ClientSize = new Size(1175, 787);
            Controls.Add(tableLayoutPanel1);
            Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            Name = "frmPrintPreview";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "معاينة الطباعة";
            toolTip1.SetToolTip(this, "معاينة الطباعة");
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private TableLayoutPanel tableLayoutPanel1;
        private PrintPreviewControl printPreviewControl1;
        private Label lblPage;
        private Label lblZoom;
        private TableLayoutPanel tableLayoutPanel2;
        private ToolTip toolTip1;
        private Button btnClose;
        private Button btnPrint;
        private Button btnPageSetup;
        private Button btnZoomIn;
        private Button btnZoomOut;
        private Button btnFit;
        private Button btnPrevPage;
        private Button btnNextPage;
    }
}