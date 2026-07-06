namespace GamesClub.Screens
{
    partial class ucGames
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
            pnlGamesHeader = new Panel();
            btnRefresh = new Button();
            lblGamesTitle = new Label();
            flpRooms = new FlowLayoutPanel();
            pnlRoomCard = new Panel();
            label7 = new Label();
            label4 = new Label();
            pictureBox4 = new PictureBox();
            panel2 = new Panel();
            label6 = new Label();
            label3 = new Label();
            pictureBox3 = new PictureBox();
            panel3 = new Panel();
            label5 = new Label();
            label2 = new Label();
            pictureBox2 = new PictureBox();
            panel1 = new Panel();
            lblPlayers = new Label();
            lblRoomName = new Label();
            pbRoomThumb = new PictureBox();
            pnlGamesHeader.SuspendLayout();
            flpRooms.SuspendLayout();
            pnlRoomCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbRoomThumb).BeginInit();
            SuspendLayout();
            // 
            // pnlGamesHeader
            // 
            pnlGamesHeader.BackColor = Color.Transparent;
            pnlGamesHeader.Controls.Add(btnRefresh);
            pnlGamesHeader.Controls.Add(lblGamesTitle);
            pnlGamesHeader.Dock = DockStyle.Top;
            pnlGamesHeader.Location = new Point(0, 0);
            pnlGamesHeader.Name = "pnlGamesHeader";
            pnlGamesHeader.Padding = new Padding(0, 0, 0, 10);
            pnlGamesHeader.Size = new Size(1089, 60);
            pnlGamesHeader.TabIndex = 0;
            // 
            // btnRefresh
            // 
            btnRefresh.Cursor = Cursors.Hand;
            btnRefresh.Dock = DockStyle.Left;
            btnRefresh.FlatAppearance.BorderColor = Color.FromArgb(56, 139, 253);
            btnRefresh.FlatAppearance.MouseOverBackColor = Color.FromArgb(28, 45, 64);
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Segoe UI", 10F);
            btnRefresh.ForeColor = Color.FromArgb(121, 192, 255);
            btnRefresh.Location = new Point(0, 0);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(90, 50);
            btnRefresh.TabIndex = 1;
            btnRefresh.Text = "↻ تحديث";
            btnRefresh.UseVisualStyleBackColor = false;
            // 
            // lblGamesTitle
            // 
            lblGamesTitle.AutoSize = true;
            lblGamesTitle.Dock = DockStyle.Right;
            lblGamesTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblGamesTitle.ForeColor = Color.FromArgb(230, 237, 243);
            lblGamesTitle.Location = new Point(906, 0);
            lblGamesTitle.Name = "lblGamesTitle";
            lblGamesTitle.RightToLeft = RightToLeft.Yes;
            lblGamesTitle.Size = new Size(183, 30);
            lblGamesTitle.TabIndex = 2;
            lblGamesTitle.Text = "غرف اللعب المتاحة";
            // 
            // flpRooms
            // 
            flpRooms.AutoScroll = true;
            flpRooms.BackColor = Color.Transparent;
            flpRooms.Controls.Add(pnlRoomCard);
            flpRooms.Controls.Add(panel2);
            flpRooms.Controls.Add(panel3);
            flpRooms.Controls.Add(panel1);
            flpRooms.Dock = DockStyle.Fill;
            flpRooms.FlowDirection = FlowDirection.RightToLeft;
            flpRooms.Location = new Point(0, 60);
            flpRooms.Name = "flpRooms";
            flpRooms.Padding = new Padding(0, 10, 0, 0);
            flpRooms.Size = new Size(1089, 649);
            flpRooms.TabIndex = 1;
            // 
            // pnlRoomCard
            // 
            pnlRoomCard.BackColor = Color.FromArgb(22, 27, 34);
            pnlRoomCard.Controls.Add(label7);
            pnlRoomCard.Controls.Add(label4);
            pnlRoomCard.Controls.Add(pictureBox4);
            pnlRoomCard.Location = new Point(10, 10);
            pnlRoomCard.Margin = new Padding(10, 0, 10, 0);
            pnlRoomCard.Name = "pnlRoomCard";
            pnlRoomCard.Size = new Size(252, 200);
            pnlRoomCard.TabIndex = 0;
            pnlRoomCard.Tag = "active / idle";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.Transparent;
            label7.Font = new Font("Segoe UI", 9F);
            label7.ForeColor = Color.FromArgb(230, 237, 243);
            label7.Location = new Point(98, 144);
            label7.Name = "label7";
            label7.Size = new Size(38, 15);
            label7.TabIndex = 1;
            label7.Text = "label1";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label4.ForeColor = Color.FromArgb(230, 237, 243);
            label4.Location = new Point(98, 123);
            label4.Name = "label4";
            label4.Size = new Size(57, 21);
            label4.TabIndex = 1;
            label4.Text = "label1";
            // 
            // pictureBox4
            // 
            pictureBox4.BackColor = Color.FromArgb(13, 17, 23);
            pictureBox4.Dock = DockStyle.Top;
            pictureBox4.Location = new Point(0, 0);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(252, 110);
            pictureBox4.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox4.TabIndex = 0;
            pictureBox4.TabStop = false;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(22, 27, 34);
            panel2.Controls.Add(label6);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(pictureBox3);
            panel2.Location = new Point(282, 10);
            panel2.Margin = new Padding(10, 0, 10, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(252, 200);
            panel2.TabIndex = 0;
            panel2.Tag = "active / idle";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Transparent;
            label6.Font = new Font("Segoe UI", 9F);
            label6.ForeColor = Color.FromArgb(230, 237, 243);
            label6.Location = new Point(98, 144);
            label6.Name = "label6";
            label6.Size = new Size(38, 15);
            label6.TabIndex = 1;
            label6.Text = "label1";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label3.ForeColor = Color.FromArgb(230, 237, 243);
            label3.Location = new Point(98, 123);
            label3.Name = "label3";
            label3.Size = new Size(57, 21);
            label3.TabIndex = 1;
            label3.Text = "label1";
            // 
            // pictureBox3
            // 
            pictureBox3.BackColor = Color.FromArgb(13, 17, 23);
            pictureBox3.Dock = DockStyle.Top;
            pictureBox3.Location = new Point(0, 0);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(252, 110);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 0;
            pictureBox3.TabStop = false;
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(22, 27, 34);
            panel3.Controls.Add(label5);
            panel3.Controls.Add(label2);
            panel3.Controls.Add(pictureBox2);
            panel3.Location = new Point(554, 10);
            panel3.Margin = new Padding(10, 0, 10, 0);
            panel3.Name = "panel3";
            panel3.Size = new Size(252, 200);
            panel3.TabIndex = 0;
            panel3.Tag = "active / idle";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.Font = new Font("Segoe UI", 9F);
            label5.ForeColor = Color.FromArgb(230, 237, 243);
            label5.Location = new Point(98, 144);
            label5.Name = "label5";
            label5.Size = new Size(38, 15);
            label5.TabIndex = 1;
            label5.Text = "label1";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(230, 237, 243);
            label2.Location = new Point(98, 123);
            label2.Name = "label2";
            label2.Size = new Size(57, 21);
            label2.TabIndex = 1;
            label2.Text = "label1";
            // 
            // pictureBox2
            // 
            pictureBox2.BackColor = Color.FromArgb(13, 17, 23);
            pictureBox2.Dock = DockStyle.Top;
            pictureBox2.Location = new Point(0, 0);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(252, 110);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 0;
            pictureBox2.TabStop = false;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(22, 27, 34);
            panel1.Controls.Add(lblPlayers);
            panel1.Controls.Add(lblRoomName);
            panel1.Controls.Add(pbRoomThumb);
            panel1.Location = new Point(826, 10);
            panel1.Margin = new Padding(10, 0, 10, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(252, 200);
            panel1.TabIndex = 0;
            panel1.Tag = "active / idle";
            // 
            // lblPlayers
            // 
            lblPlayers.AutoSize = true;
            lblPlayers.BackColor = Color.Transparent;
            lblPlayers.Font = new Font("Segoe UI", 9F);
            lblPlayers.ForeColor = Color.FromArgb(230, 237, 243);
            lblPlayers.Location = new Point(98, 144);
            lblPlayers.Name = "lblPlayers";
            lblPlayers.Size = new Size(38, 15);
            lblPlayers.TabIndex = 1;
            lblPlayers.Text = "label1";
            // 
            // lblRoomName
            // 
            lblRoomName.AutoSize = true;
            lblRoomName.BackColor = Color.Transparent;
            lblRoomName.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblRoomName.ForeColor = Color.FromArgb(230, 237, 243);
            lblRoomName.Location = new Point(98, 123);
            lblRoomName.Name = "lblRoomName";
            lblRoomName.Size = new Size(57, 21);
            lblRoomName.TabIndex = 1;
            lblRoomName.Text = "label1";
            // 
            // pbRoomThumb
            // 
            pbRoomThumb.BackColor = Color.FromArgb(13, 17, 23);
            pbRoomThumb.Dock = DockStyle.Top;
            pbRoomThumb.Location = new Point(0, 0);
            pbRoomThumb.Name = "pbRoomThumb";
            pbRoomThumb.Size = new Size(252, 110);
            pbRoomThumb.SizeMode = PictureBoxSizeMode.Zoom;
            pbRoomThumb.TabIndex = 0;
            pbRoomThumb.TabStop = false;
            // 
            // ucGames
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(13, 17, 23);
            Controls.Add(flpRooms);
            Controls.Add(pnlGamesHeader);
            Name = "ucGames";
            RightToLeft = RightToLeft.Yes;
            Size = new Size(1089, 709);
            pnlGamesHeader.ResumeLayout(false);
            pnlGamesHeader.PerformLayout();
            flpRooms.ResumeLayout(false);
            pnlRoomCard.ResumeLayout(false);
            pnlRoomCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pbRoomThumb).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlGamesHeader;
        private Button btnRefresh;
        private Label lblGamesTitle;
        private FlowLayoutPanel flpRooms;
        private Panel pnlRoomCard;
        private Panel panel2;
        private Panel panel3;
        private Panel panel1;
        private Label label4;
        private PictureBox pictureBox4;
        private Label label3;
        private PictureBox pictureBox3;
        private Label label2;
        private PictureBox pictureBox2;
        private Label lblRoomName;
        private PictureBox pbRoomThumb;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label lblPlayers;
    }
}
