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
            lblTodayRevenue = new Sunny.UI.UILabel();
            lblTotalRevenue = new Sunny.UI.UILabel();
            lblSessionsCount = new Sunny.UI.UILabel();
            dgvSessions = new Sunny.UI.UIDataGridView();
            dgvByGame = new Sunny.UI.UIDataGridView();
            dgvDaily = new Sunny.UI.UIDataGridView();
            lblFilteredRevenue = new Sunny.UI.UILabel();
            ((System.ComponentModel.ISupportInitialize)dgvSessions).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvByGame).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvDaily).BeginInit();
            SuspendLayout();
            // 
            // lblTodayRevenue
            // 
            lblTodayRevenue.Font = new Font("Microsoft Sans Serif", 12F);
            lblTodayRevenue.ForeColor = Color.FromArgb(48, 48, 48);
            lblTodayRevenue.Location = new Point(175, 51);
            lblTodayRevenue.Name = "lblTodayRevenue";
            lblTodayRevenue.Size = new Size(172, 23);
            lblTodayRevenue.TabIndex = 0;
            lblTodayRevenue.Text = "Today Revenue";
            // 
            // lblTotalRevenue
            // 
            lblTotalRevenue.Font = new Font("Microsoft Sans Serif", 12F);
            lblTotalRevenue.ForeColor = Color.FromArgb(48, 48, 48);
            lblTotalRevenue.Location = new Point(175, 149);
            lblTotalRevenue.Name = "lblTotalRevenue";
            lblTotalRevenue.Size = new Size(172, 23);
            lblTotalRevenue.TabIndex = 0;
            lblTotalRevenue.Text = "Total Revenue";
            // 
            // lblSessionsCount
            // 
            lblSessionsCount.Font = new Font("Microsoft Sans Serif", 12F);
            lblSessionsCount.ForeColor = Color.FromArgb(48, 48, 48);
            lblSessionsCount.Location = new Point(175, 241);
            lblSessionsCount.Name = "lblSessionsCount";
            lblSessionsCount.Size = new Size(172, 23);
            lblSessionsCount.TabIndex = 0;
            lblSessionsCount.Text = "Sessions Count";
            // 
            // dgvSessions
            // 
            dgvSessions.AllowUserToAddRows = false;
            dgvSessions.AllowUserToDeleteRows = false;
            dgvSessions.AllowUserToOrderColumns = true;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(235, 243, 255);
            dgvSessions.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvSessions.BackgroundColor = Color.White;
            dgvSessions.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(80, 160, 255);
            dataGridViewCellStyle2.Font = new Font("Microsoft Sans Serif", 12F);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvSessions.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvSessions.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Window;
            dataGridViewCellStyle3.Font = new Font("Microsoft Sans Serif", 12F);
            dataGridViewCellStyle3.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvSessions.DefaultCellStyle = dataGridViewCellStyle3;
            dgvSessions.EnableHeadersVisualStyles = false;
            dgvSessions.Font = new Font("Microsoft Sans Serif", 12F);
            dgvSessions.GridColor = Color.FromArgb(80, 160, 255);
            dgvSessions.Location = new Point(804, 105);
            dgvSessions.Name = "dgvSessions";
            dgvSessions.ReadOnly = true;
            dgvSessions.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = Color.FromArgb(235, 243, 255);
            dataGridViewCellStyle4.Font = new Font("Microsoft Sans Serif", 12F);
            dataGridViewCellStyle4.ForeColor = Color.FromArgb(48, 48, 48);
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(80, 160, 255);
            dataGridViewCellStyle4.SelectionForeColor = Color.White;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
            dgvSessions.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            dataGridViewCellStyle5.BackColor = Color.White;
            dataGridViewCellStyle5.Font = new Font("Microsoft Sans Serif", 12F);
            dgvSessions.RowsDefaultCellStyle = dataGridViewCellStyle5;
            dgvSessions.SelectedIndex = -1;
            dgvSessions.Size = new Size(240, 150);
            dgvSessions.StripeOddColor = Color.FromArgb(235, 243, 255);
            dgvSessions.TabIndex = 1;
            // 
            // dgvByGame
            // 
            dgvByGame.AllowUserToAddRows = false;
            dgvByGame.AllowUserToDeleteRows = false;
            dgvByGame.AllowUserToOrderColumns = true;
            dataGridViewCellStyle6.BackColor = Color.FromArgb(235, 243, 255);
            dgvByGame.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle6;
            dgvByGame.BackgroundColor = Color.White;
            dgvByGame.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle7.BackColor = Color.FromArgb(80, 160, 255);
            dataGridViewCellStyle7.Font = new Font("Microsoft Sans Serif", 12F);
            dataGridViewCellStyle7.ForeColor = Color.White;
            dataGridViewCellStyle7.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle7.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle7.WrapMode = DataGridViewTriState.True;
            dgvByGame.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
            dgvByGame.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle8.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = SystemColors.Window;
            dataGridViewCellStyle8.Font = new Font("Microsoft Sans Serif", 12F);
            dataGridViewCellStyle8.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle8.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle8.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle8.WrapMode = DataGridViewTriState.False;
            dgvByGame.DefaultCellStyle = dataGridViewCellStyle8;
            dgvByGame.EnableHeadersVisualStyles = false;
            dgvByGame.Font = new Font("Microsoft Sans Serif", 12F);
            dgvByGame.GridColor = Color.FromArgb(80, 160, 255);
            dgvByGame.Location = new Point(804, 271);
            dgvByGame.Name = "dgvByGame";
            dgvByGame.ReadOnly = true;
            dgvByGame.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle9.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = Color.FromArgb(235, 243, 255);
            dataGridViewCellStyle9.Font = new Font("Microsoft Sans Serif", 12F);
            dataGridViewCellStyle9.ForeColor = Color.FromArgb(48, 48, 48);
            dataGridViewCellStyle9.SelectionBackColor = Color.FromArgb(80, 160, 255);
            dataGridViewCellStyle9.SelectionForeColor = Color.White;
            dataGridViewCellStyle9.WrapMode = DataGridViewTriState.True;
            dgvByGame.RowHeadersDefaultCellStyle = dataGridViewCellStyle9;
            dataGridViewCellStyle10.BackColor = Color.White;
            dataGridViewCellStyle10.Font = new Font("Microsoft Sans Serif", 12F);
            dgvByGame.RowsDefaultCellStyle = dataGridViewCellStyle10;
            dgvByGame.SelectedIndex = -1;
            dgvByGame.Size = new Size(240, 150);
            dgvByGame.StripeOddColor = Color.FromArgb(235, 243, 255);
            dgvByGame.TabIndex = 1;
            // 
            // dgvDaily
            // 
            dgvDaily.AllowUserToAddRows = false;
            dgvDaily.AllowUserToDeleteRows = false;
            dgvDaily.AllowUserToOrderColumns = true;
            dataGridViewCellStyle11.BackColor = Color.FromArgb(235, 243, 255);
            dgvDaily.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle11;
            dgvDaily.BackgroundColor = Color.White;
            dgvDaily.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle12.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle12.BackColor = Color.FromArgb(80, 160, 255);
            dataGridViewCellStyle12.Font = new Font("Microsoft Sans Serif", 12F);
            dataGridViewCellStyle12.ForeColor = Color.White;
            dataGridViewCellStyle12.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle12.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle12.WrapMode = DataGridViewTriState.True;
            dgvDaily.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle12;
            dgvDaily.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle13.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle13.BackColor = SystemColors.Window;
            dataGridViewCellStyle13.Font = new Font("Microsoft Sans Serif", 12F);
            dataGridViewCellStyle13.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle13.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle13.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle13.WrapMode = DataGridViewTriState.False;
            dgvDaily.DefaultCellStyle = dataGridViewCellStyle13;
            dgvDaily.EnableHeadersVisualStyles = false;
            dgvDaily.Font = new Font("Microsoft Sans Serif", 12F);
            dgvDaily.GridColor = Color.FromArgb(80, 160, 255);
            dgvDaily.Location = new Point(804, 441);
            dgvDaily.Name = "dgvDaily";
            dgvDaily.ReadOnly = true;
            dgvDaily.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle14.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle14.BackColor = Color.FromArgb(235, 243, 255);
            dataGridViewCellStyle14.Font = new Font("Microsoft Sans Serif", 12F);
            dataGridViewCellStyle14.ForeColor = Color.FromArgb(48, 48, 48);
            dataGridViewCellStyle14.SelectionBackColor = Color.FromArgb(80, 160, 255);
            dataGridViewCellStyle14.SelectionForeColor = Color.White;
            dataGridViewCellStyle14.WrapMode = DataGridViewTriState.True;
            dgvDaily.RowHeadersDefaultCellStyle = dataGridViewCellStyle14;
            dataGridViewCellStyle15.BackColor = Color.White;
            dataGridViewCellStyle15.Font = new Font("Microsoft Sans Serif", 12F);
            dgvDaily.RowsDefaultCellStyle = dataGridViewCellStyle15;
            dgvDaily.SelectedIndex = -1;
            dgvDaily.Size = new Size(240, 150);
            dgvDaily.StripeOddColor = Color.FromArgb(235, 243, 255);
            dgvDaily.TabIndex = 1;
            // 
            // lblFilteredRevenue
            // 
            lblFilteredRevenue.Font = new Font("Microsoft Sans Serif", 12F);
            lblFilteredRevenue.ForeColor = Color.FromArgb(48, 48, 48);
            lblFilteredRevenue.Location = new Point(65, 502);
            lblFilteredRevenue.Name = "lblFilteredRevenue";
            lblFilteredRevenue.Size = new Size(246, 23);
            lblFilteredRevenue.TabIndex = 2;
            lblFilteredRevenue.Text = "Filtered Revenue";
            // 
            // ucReports
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(13, 17, 23);
            Controls.Add(lblFilteredRevenue);
            Controls.Add(dgvDaily);
            Controls.Add(dgvByGame);
            Controls.Add(dgvSessions);
            Controls.Add(lblSessionsCount);
            Controls.Add(lblTotalRevenue);
            Controls.Add(lblTodayRevenue);
            Name = "ucReports";
            RightToLeft = RightToLeft.Yes;
            Size = new Size(1089, 709);
            ((System.ComponentModel.ISupportInitialize)dgvSessions).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvByGame).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvDaily).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Sunny.UI.UILabel lblTodayRevenue;
        private Sunny.UI.UILabel lblTotalRevenue;
        private Sunny.UI.UILabel lblSessionsCount;
        private Sunny.UI.UIDataGridView dgvSessions;
        private Sunny.UI.UIDataGridView dgvByGame;
        private Sunny.UI.UIDataGridView dgvDaily;
        private Sunny.UI.UILabel lblFilteredRevenue;
    }
}
