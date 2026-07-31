
using GamesClub_PL.Properties;

namespace GamesClub
{
    partial class ucPlayRooms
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
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle9 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle10 = new DataGridViewCellStyle();
            textbSearchRoom = new Sunny.UI.UITextBox();
            cmbFilter = new Sunny.UI.UIComboBox();
            btnNewRoom = new Sunny.UI.UIButton();
            uiDataGridView1 = new Sunny.UI.UIDataGridView();
            colName = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            colPlayers = new DataGridViewTextBoxColumn();
            colDuration = new DataGridViewTextBoxColumn();
            colActions = new DataGridViewButtonColumn();
            tableLayoutPanel1 = new TableLayoutPanel();
            tableLayoutPanel2 = new TableLayoutPanel();
            uiPanel1 = new Sunny.UI.UIPanel();
            lblTotal = new Sunny.UI.UILabel();
            ((System.ComponentModel.ISupportInitialize)uiDataGridView1).BeginInit();
            tableLayoutPanel1.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            uiPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // textbSearchRoom
            // 
            textbSearchRoom.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            textbSearchRoom.FillColor = Color.FromArgb(13, 17, 23);
            textbSearchRoom.Font = new Font("Microsoft Sans Serif", 12F);
            textbSearchRoom.ForeColor = Color.FromArgb(230, 237, 243);
            textbSearchRoom.Icon = Resources.Search_32;
            textbSearchRoom.Location = new Point(4, 5);
            textbSearchRoom.Margin = new Padding(4, 5, 4, 5);
            textbSearchRoom.MinimumSize = new Size(1, 16);
            textbSearchRoom.Name = "textbSearchRoom";
            textbSearchRoom.Padding = new Padding(5);
            textbSearchRoom.Radius = 9;
            textbSearchRoom.RectColor = Color.FromArgb(48, 54, 61);
            textbSearchRoom.ShowText = false;
            textbSearchRoom.Size = new Size(220, 28);
            textbSearchRoom.Style = Sunny.UI.UIStyle.Custom;
            textbSearchRoom.TabIndex = 0;
            textbSearchRoom.Text = "البحث عن غرفة...";
            textbSearchRoom.TextAlignment = ContentAlignment.MiddleRight;
            textbSearchRoom.Watermark = "";
            // 
            // cmbFilter
            // 
            cmbFilter.DataSource = null;
            cmbFilter.DropDownStyle = Sunny.UI.UIDropDownStyle.DropDownList;
            cmbFilter.FillColor = Color.FromArgb(13, 17, 23);
            cmbFilter.Font = new Font("Microsoft Sans Serif", 12F);
            cmbFilter.ForeColor = Color.FromArgb(230, 237, 243);
            cmbFilter.ItemHoverColor = Color.FromArgb(155, 200, 255);
            cmbFilter.Items.AddRange(new object[] { "جميع الألعاب", "بلياردو", "جهاز", "ترابيزة" });
            cmbFilter.ItemSelectForeColor = Color.FromArgb(235, 243, 255);
            cmbFilter.Location = new Point(756, 5);
            cmbFilter.Margin = new Padding(4, 5, 4, 5);
            cmbFilter.MinimumSize = new Size(63, 0);
            cmbFilter.Name = "cmbFilter";
            cmbFilter.Padding = new Padding(0, 0, 30, 2);
            cmbFilter.Radius = 9;
            cmbFilter.RectColor = Color.FromArgb(48, 54, 61);
            cmbFilter.Size = new Size(160, 28);
            cmbFilter.Style = Sunny.UI.UIStyle.Custom;
            cmbFilter.SymbolSize = 24;
            cmbFilter.TabIndex = 1;
            cmbFilter.Text = "جميع الألعاب";
            cmbFilter.TextAlignment = ContentAlignment.MiddleLeft;
            cmbFilter.Watermark = "";
            // 
            // btnNewRoom
            // 
            btnNewRoom.FillColor = Color.FromArgb(29, 78, 216);
            btnNewRoom.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnNewRoom.Location = new Point(923, 3);
            btnNewRoom.MinimumSize = new Size(1, 1);
            btnNewRoom.Name = "btnNewRoom";
            btnNewRoom.Radius = 9;
            btnNewRoom.RectColor = Color.FromArgb(30, 58, 138);
            btnNewRoom.Size = new Size(117, 32);
            btnNewRoom.Style = Sunny.UI.UIStyle.Custom;
            btnNewRoom.TabIndex = 2;
            btnNewRoom.Text = "+ غرفة جديدة";
            btnNewRoom.TipsFont = new Font("Microsoft Sans Serif", 9F);
            // 
            // uiDataGridView1
            // 
            uiDataGridView1.AllowUserToAddRows = false;
            uiDataGridView1.AllowUserToDeleteRows = false;
            uiDataGridView1.AllowUserToOrderColumns = true;
            dataGridViewCellStyle6.BackColor = Color.FromArgb(31, 41, 55);
            uiDataGridView1.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle6;
            uiDataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            uiDataGridView1.BackgroundColor = Color.FromArgb(22, 27, 34);
            uiDataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            uiDataGridView1.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle7.BackColor = Color.FromArgb(13, 17, 23);
            dataGridViewCellStyle7.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle7.ForeColor = Color.FromArgb(121, 192, 255);
            dataGridViewCellStyle7.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle7.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle7.WrapMode = DataGridViewTriState.True;
            uiDataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
            uiDataGridView1.ColumnHeadersHeight = 38;
            uiDataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            uiDataGridView1.Columns.AddRange(new DataGridViewColumn[] { colName, colStatus, colPlayers, colDuration, colActions });
            dataGridViewCellStyle8.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = Color.FromArgb(22, 27, 34);
            dataGridViewCellStyle8.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle8.ForeColor = Color.FromArgb(230, 237, 243);
            dataGridViewCellStyle8.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle8.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle8.WrapMode = DataGridViewTriState.False;
            uiDataGridView1.DefaultCellStyle = dataGridViewCellStyle8;
            uiDataGridView1.Dock = DockStyle.Fill;
            uiDataGridView1.EnableHeadersVisualStyles = false;
            uiDataGridView1.Font = new Font("Microsoft Sans Serif", 12F);
            uiDataGridView1.GridColor = Color.FromArgb(48, 54, 61);
            uiDataGridView1.Location = new Point(23, 67);
            uiDataGridView1.Name = "uiDataGridView1";
            uiDataGridView1.ReadOnly = true;
            uiDataGridView1.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle9.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = Color.FromArgb(235, 243, 255);
            dataGridViewCellStyle9.Font = new Font("Microsoft Sans Serif", 12F);
            dataGridViewCellStyle9.ForeColor = Color.FromArgb(48, 48, 48);
            dataGridViewCellStyle9.SelectionBackColor = Color.FromArgb(80, 160, 255);
            dataGridViewCellStyle9.SelectionForeColor = Color.White;
            dataGridViewCellStyle9.WrapMode = DataGridViewTriState.True;
            uiDataGridView1.RowHeadersDefaultCellStyle = dataGridViewCellStyle9;
            uiDataGridView1.RowHeadersVisible = false;
            dataGridViewCellStyle10.BackColor = Color.White;
            dataGridViewCellStyle10.Font = new Font("Microsoft Sans Serif", 12F);
            uiDataGridView1.RowsDefaultCellStyle = dataGridViewCellStyle10;
            uiDataGridView1.RowTemplate.Height = 44;
            uiDataGridView1.SelectedIndex = -1;
            uiDataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            uiDataGridView1.Size = new Size(1043, 664);
            uiDataGridView1.StripeOddColor = Color.FromArgb(31, 41, 55);
            uiDataGridView1.TabIndex = 3;
            // 
            // colName
            // 
            colName.HeaderText = "اسم الغرفة";
            colName.Name = "colName";
            colName.ReadOnly = true;
            // 
            // colStatus
            // 
            colStatus.HeaderText = "الحالة";
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;
            // 
            // colPlayers
            // 
            colPlayers.HeaderText = "اللاعبون ";
            colPlayers.Name = "colPlayers";
            colPlayers.ReadOnly = true;
            // 
            // colDuration
            // 
            colDuration.HeaderText = "المدة";
            colDuration.Name = "colDuration";
            colDuration.ReadOnly = true;
            // 
            // colActions
            // 
            colActions.HeaderText = "الإجراءات ";
            colActions.Name = "colActions";
            colActions.ReadOnly = true;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Controls.Add(uiDataGridView1, 5, 1);
            tableLayoutPanel1.Controls.Add(tableLayoutPanel2, 0, 0);
            tableLayoutPanel1.Controls.Add(uiPanel1, 0, 2);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.Padding = new Padding(20);
            tableLayoutPanel1.RowCount = 3;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 6.21890545F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 93.7811F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 49F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.Size = new Size(1089, 804);
            tableLayoutPanel1.TabIndex = 4;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 3;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 23.333334F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 76.6666641F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 512F));
            tableLayoutPanel2.Controls.Add(btnNewRoom, 0, 0);
            tableLayoutPanel2.Controls.Add(textbSearchRoom, 2, 0);
            tableLayoutPanel2.Controls.Add(cmbFilter, 1, 0);
            tableLayoutPanel2.Dock = DockStyle.Fill;
            tableLayoutPanel2.Location = new Point(23, 23);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 1;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.Size = new Size(1043, 38);
            tableLayoutPanel2.TabIndex = 4;
            // 
            // uiPanel1
            // 
            uiPanel1.Controls.Add(lblTotal);
            uiPanel1.Dock = DockStyle.Bottom;
            uiPanel1.FillColor = Color.FromArgb(22, 27, 34);
            uiPanel1.Font = new Font("Microsoft Sans Serif", 12F);
            uiPanel1.Location = new Point(24, 739);
            uiPanel1.Margin = new Padding(4, 5, 4, 5);
            uiPanel1.MinimumSize = new Size(1, 1);
            uiPanel1.Name = "uiPanel1";
            uiPanel1.RectColor = Color.FromArgb(48, 54, 61);
            uiPanel1.Size = new Size(1041, 40);
            uiPanel1.TabIndex = 5;
            uiPanel1.Text = null;
            uiPanel1.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // lblTotal
            // 
            lblTotal.BackColor = Color.FromArgb(22, 27, 34);
            lblTotal.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTotal.ForeColor = Color.FromArgb(139, 148, 158);
            lblTotal.Location = new Point(10, 9);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(141, 23);
            lblTotal.TabIndex = 0;
            lblTotal.Text = "إجمالي الغرف: 4 غرف";
            lblTotal.TextAlign = ContentAlignment.MiddleRight;
            // 
            // ucPlayRooms
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(13, 17, 23);
            Controls.Add(tableLayoutPanel1);
            Font = new Font("Segoe UI", 10F);
            Name = "ucPlayRooms";
            RightToLeft = RightToLeft.Yes;
            Size = new Size(1089, 804);
            ((System.ComponentModel.ISupportInitialize)uiDataGridView1).EndInit();
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel2.ResumeLayout(false);
            uiPanel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Sunny.UI.UITextBox textbSearchRoom;
        private Sunny.UI.UIComboBox cmbFilter;
        private Sunny.UI.UIButton btnNewRoom;
        private Sunny.UI.UIDataGridView uiDataGridView1;
        private TableLayoutPanel tableLayoutPanel1;
        private TableLayoutPanel tableLayoutPanel2;
        private DataGridViewTextBoxColumn colName;
        private DataGridViewTextBoxColumn colStatus;
        private DataGridViewTextBoxColumn colPlayers;
        private DataGridViewTextBoxColumn colDuration;
        private DataGridViewButtonColumn colActions;
        private Sunny.UI.UIPanel uiPanel1;
        private Sunny.UI.UILabel lblTotal;
    }
}
