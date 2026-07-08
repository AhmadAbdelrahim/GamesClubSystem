using GamesClub_PL.Properties;

namespace GamesClub_PL
{
    partial class ctrl8Pool
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
   
                if (components != null)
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
            pictureBox2 = new PictureBox();
            timer1 = new System.Windows.Forms.Timer(components);
            tableLayoutPanel4 = new TableLayoutPanel();
            tableLayoutPanel5 = new TableLayoutPanel();
            lblTime = new Label();
            btnStartStop = new Button();
            tableLayoutPanel6 = new TableLayoutPanel();
            lblPlayerName = new Label();
            lblStationName = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            tableLayoutPanel4.SuspendLayout();
            tableLayoutPanel5.SuspendLayout();
            tableLayoutPanel6.SuspendLayout();
            SuspendLayout();
            // 
            // pictureBox2
            // 
            pictureBox2.Dock = DockStyle.Fill;
            pictureBox2.Image = Resources.pngwing_com__16_;
            pictureBox2.Location = new Point(3, 46);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(506, 285);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 0;
            pictureBox2.TabStop = false;
            // 
            // timer1
            // 
            timer1.Interval = 1000;
            timer1.Tick += timer1_Tick;
            // 
            // tableLayoutPanel4
            // 
            tableLayoutPanel4.ColumnCount = 1;
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel4.Controls.Add(tableLayoutPanel5, 0, 2);
            tableLayoutPanel4.Controls.Add(tableLayoutPanel6, 0, 0);
            tableLayoutPanel4.Controls.Add(pictureBox2, 0, 1);
            tableLayoutPanel4.Location = new Point(3, 3);
            tableLayoutPanel4.Name = "tableLayoutPanel4";
            tableLayoutPanel4.RightToLeft = RightToLeft.Yes;
            tableLayoutPanel4.RowCount = 3;
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 13.043478F));
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 86.95652F));
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            tableLayoutPanel4.Size = new Size(512, 385);
            tableLayoutPanel4.TabIndex = 10;
            // 
            // tableLayoutPanel5
            // 
            tableLayoutPanel5.ColumnCount = 2;
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 19.960474F));
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 80.03953F));
            tableLayoutPanel5.Controls.Add(lblTime, 1, 0);
            tableLayoutPanel5.Controls.Add(btnStartStop, 0, 0);
            tableLayoutPanel5.Dock = DockStyle.Fill;
            tableLayoutPanel5.Location = new Point(3, 337);
            tableLayoutPanel5.Name = "tableLayoutPanel5";
            tableLayoutPanel5.RowCount = 1;
            tableLayoutPanel5.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel5.Size = new Size(506, 45);
            tableLayoutPanel5.TabIndex = 2;
            // 
            // lblTime
            // 
            lblTime.AutoSize = true;
            lblTime.Dock = DockStyle.Fill;
            lblTime.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblTime.ForeColor = Color.FromArgb(0, 74, 28);
            lblTime.Location = new Point(3, 0);
            lblTime.Name = "lblTime";
            lblTime.RightToLeft = RightToLeft.No;
            lblTime.Size = new Size(399, 45);
            lblTime.TabIndex = 0;
            lblTime.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnStartStop
            // 
            btnStartStop.BackColor = SystemColors.ControlDark;
            btnStartStop.Dock = DockStyle.Fill;
            btnStartStop.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnStartStop.ForeColor = Color.FromArgb(0, 74, 28);
            btnStartStop.Location = new Point(408, 3);
            btnStartStop.Name = "btnStartStop";
            btnStartStop.Size = new Size(95, 39);
            btnStartStop.TabIndex = 0;
            btnStartStop.Text = "تشغيل";
            btnStartStop.TextImageRelation = TextImageRelation.TextBeforeImage;
            btnStartStop.UseVisualStyleBackColor = false;
            btnStartStop.Click += btnStartStop_Click;
            // 
            // tableLayoutPanel6
            // 
            tableLayoutPanel6.ColumnCount = 2;
            tableLayoutPanel6.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35.1778641F));
            tableLayoutPanel6.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 64.8221359F));
            tableLayoutPanel6.Controls.Add(lblPlayerName, 1, 0);
            tableLayoutPanel6.Controls.Add(lblStationName, 0, 0);
            tableLayoutPanel6.Dock = DockStyle.Fill;
            tableLayoutPanel6.Location = new Point(3, 3);
            tableLayoutPanel6.Name = "tableLayoutPanel6";
            tableLayoutPanel6.RowCount = 1;
            tableLayoutPanel6.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel6.Size = new Size(506, 37);
            tableLayoutPanel6.TabIndex = 3;
            // 
            // lblPlayerName
            // 
            lblPlayerName.AutoSize = true;
            lblPlayerName.Dock = DockStyle.Fill;
            lblPlayerName.Location = new Point(3, 0);
            lblPlayerName.Name = "lblPlayerName";
            lblPlayerName.Size = new Size(322, 37);
            lblPlayerName.TabIndex = 8;
            lblPlayerName.Text = "اسم اللاعب";
            lblPlayerName.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblStationName
            // 
            lblStationName.AutoSize = true;
            lblStationName.Dock = DockStyle.Fill;
            lblStationName.Location = new Point(331, 0);
            lblStationName.Name = "lblStationName";
            lblStationName.Size = new Size(172, 37);
            lblStationName.TabIndex = 7;
            lblStationName.Text = "اسم اللعبة";
            lblStationName.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // ctrl8Pool
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            Controls.Add(tableLayoutPanel4);
            //GameType = "بلياردو";
            Name = "ctrl8Pool";
            Size = new Size(520, 391);
            TableTitle = "ترابيزة";
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            tableLayoutPanel4.ResumeLayout(false);
            tableLayoutPanel5.ResumeLayout(false);
            tableLayoutPanel5.PerformLayout();
            tableLayoutPanel6.ResumeLayout(false);
            tableLayoutPanel6.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.ComponentModel.IContainer components = null;
        protected PictureBox pictureBox2;
        public System.Windows.Forms.Timer timer1;
        private TableLayoutPanel tableLayoutPanel4;
        private TableLayoutPanel tableLayoutPanel5;
        protected Label lblTime;
        protected Button btnStartStop;
        private TableLayoutPanel tableLayoutPanel6;
        protected Label lblPlayerName;
        protected Label lblStationName;
    }
}
