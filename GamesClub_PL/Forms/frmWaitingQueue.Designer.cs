namespace GamesClub_PL
{
    partial class frmWaitingQueue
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
            dgvQueue = new DataGridView();
            lblCount = new Label();
            btnAdd = new Button();
            btnServe = new Button();
            txtbPlayerName = new TextBox();
            cmbTablePref = new ComboBox();
            btnRefresh = new Button();
            btnClose = new Button();
            label2 = new Label();
            label3 = new Label();
            splitContainer1 = new SplitContainer();
            lblStatus = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvQueue).BeginInit();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            SuspendLayout();
            // 
            // dgvQueue
            // 
            dgvQueue.AllowUserToAddRows = false;
            dgvQueue.AllowUserToDeleteRows = false;
            dgvQueue.AllowUserToOrderColumns = true;
            dgvQueue.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvQueue.Dock = DockStyle.Fill;
            dgvQueue.Location = new Point(0, 0);
            dgvQueue.Name = "dgvQueue";
            dgvQueue.ReadOnly = true;
            dgvQueue.Size = new Size(881, 665);
            dgvQueue.TabIndex = 0;
            // 
            // lblCount
            // 
            lblCount.AutoSize = true;
            lblCount.Location = new Point(352, 47);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(52, 20);
            lblCount.TabIndex = 1;
            lblCount.Text = "Count";
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(352, 8);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(80, 35);
            btnAdd.TabIndex = 3;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnServe
            // 
            btnServe.Location = new Point(438, 8);
            btnServe.Name = "btnServe";
            btnServe.Size = new Size(80, 35);
            btnServe.TabIndex = 4;
            btnServe.Text = "Serve";
            btnServe.UseVisualStyleBackColor = true;
            btnServe.Click += btnServe_Click;
            // 
            // txtbPlayerName
            // 
            txtbPlayerName.Location = new Point(114, 8);
            txtbPlayerName.Name = "txtbPlayerName";
            txtbPlayerName.Size = new Size(213, 26);
            txtbPlayerName.TabIndex = 5;
            // 
            // cmbTablePref
            // 
            cmbTablePref.FormattingEnabled = true;
            cmbTablePref.Items.AddRange(new object[] { "Table1", "Table2", "Table3", "Table4" });
            cmbTablePref.Location = new Point(114, 39);
            cmbTablePref.Name = "cmbTablePref";
            cmbTablePref.Size = new Size(213, 28);
            cmbTablePref.TabIndex = 6;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(524, 8);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(80, 35);
            btnRefresh.TabIndex = 7;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnClose
            // 
            btnClose.Location = new Point(610, 8);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(80, 35);
            btnClose.TabIndex = 8;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(13, 11);
            label2.Name = "label2";
            label2.Size = new Size(98, 20);
            label2.TabIndex = 1;
            label2.Text = "Player Name";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(30, 43);
            label3.Name = "label3";
            label3.Size = new Size(81, 20);
            label3.TabIndex = 1;
            label3.Text = "Table Pref";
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
            splitContainer1.Panel1.Controls.Add(txtbPlayerName);
            splitContainer1.Panel1.Controls.Add(label2);
            splitContainer1.Panel1.Controls.Add(btnClose);
            splitContainer1.Panel1.Controls.Add(btnServe);
            splitContainer1.Panel1.Controls.Add(lblStatus);
            splitContainer1.Panel1.Controls.Add(lblCount);
            splitContainer1.Panel1.Controls.Add(btnAdd);
            splitContainer1.Panel1.Controls.Add(btnRefresh);
            splitContainer1.Panel1.Controls.Add(label3);
            splitContainer1.Panel1.Controls.Add(cmbTablePref);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(dgvQueue);
            splitContainer1.Size = new Size(881, 747);
            splitContainer1.SplitterDistance = 78;
            splitContainer1.TabIndex = 10;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(581, 47);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(56, 20);
            lblStatus.TabIndex = 1;
            lblStatus.Text = "Status";
            // 
            // frmWaitingQueue
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(881, 747);
            Controls.Add(splitContainer1);
            Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            MaximizeBox = false;
            Name = "frmWaitingQueue";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Waiting Queue";
            ((System.ComponentModel.ISupportInitialize)dgvQueue).EndInit();
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel1.PerformLayout();
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvQueue;
        private Label lblCount;
        private Button btnAdd;
        private Button btnServe;
        private TextBox txtbPlayerName;
        private ComboBox cmbTablePref;
        private Button btnRefresh;
        private Button btnClose;
        private Label label2;
        private Label label3;
        private SplitContainer splitContainer1;
        private Label lblStatus;
    }
}