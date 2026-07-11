namespace GamesClub_PL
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
            uiButton3 = new Sunny.UI.UIButton();
            lblGamesTitle = new Label();
            label12 = new Label();
            flpRooms = new FlowLayoutPanel();
            pnlRoomCard = new Panel();
            uiButton1 = new Sunny.UI.UIButton();
            button4 = new Button();
            label10 = new Label();
            label7 = new Label();
            label4 = new Label();
            pictureBox4 = new PictureBox();
            panel3 = new Panel();
            button2 = new Button();
            label8 = new Label();
            label5 = new Label();
            label2 = new Label();
            pictureBox2 = new PictureBox();
            panel1 = new Panel();
            button1 = new Button();
            label1 = new Label();
            lblPlayers = new Label();
            lblRoomName = new Label();
            pbRoomThumb = new PictureBox();
            panel2 = new Panel();
            uiButton2 = new Sunny.UI.UIButton();
            button3 = new Button();
            label9 = new Label();
            label6 = new Label();
            label3 = new Label();
            pictureBox3 = new PictureBox();
            label11 = new Label();
            pnlGamesHeader.SuspendLayout();
            flpRooms.SuspendLayout();
            pnlRoomCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbRoomThumb).BeginInit();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            SuspendLayout();
            // 
            // pnlGamesHeader
            // 
            pnlGamesHeader.BackColor = Color.Transparent;
            pnlGamesHeader.Controls.Add(uiButton3);
            pnlGamesHeader.Controls.Add(lblGamesTitle);
            pnlGamesHeader.Controls.Add(label12);
            pnlGamesHeader.Dock = DockStyle.Top;
            pnlGamesHeader.Location = new Point(20, 20);
            pnlGamesHeader.Name = "pnlGamesHeader";
            pnlGamesHeader.Padding = new Padding(0, 0, 0, 10);
            pnlGamesHeader.Size = new Size(1049, 80);
            pnlGamesHeader.TabIndex = 0;
            // 
            // uiButton3
            // 
            uiButton3.FillColor = Color.FromArgb(22, 27, 34);
            uiButton3.Font = new Font("Microsoft Sans Serif", 12F);
            uiButton3.ForeColor = Color.FromArgb(121, 192, 255);
            uiButton3.Location = new Point(10, 24);
            uiButton3.MinimumSize = new Size(1, 1);
            uiButton3.Name = "uiButton3";
            uiButton3.Radius = 9;
            uiButton3.RectColor = Color.FromArgb(56, 139, 253);
            uiButton3.Size = new Size(90, 32);
            uiButton3.Style = Sunny.UI.UIStyle.Custom;
            uiButton3.TabIndex = 3;
            uiButton3.Text = "↻ تحديث";
            uiButton3.TipsFont = new Font("Microsoft Sans Serif", 9F);
            // 
            // lblGamesTitle
            // 
            lblGamesTitle.AutoSize = true;
            lblGamesTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblGamesTitle.ForeColor = Color.FromArgb(230, 237, 243);
            lblGamesTitle.Location = new Point(863, 14);
            lblGamesTitle.Name = "lblGamesTitle";
            lblGamesTitle.RightToLeft = RightToLeft.Yes;
            lblGamesTitle.Size = new Size(183, 30);
            lblGamesTitle.TabIndex = 2;
            lblGamesTitle.Text = "غرف اللعب المتاحة";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.BackColor = Color.Transparent;
            label12.Font = new Font("Segoe UI", 10F);
            label12.ForeColor = Color.FromArgb(139, 148, 158);
            label12.Location = new Point(863, 48);
            label12.Name = "label12";
            label12.Size = new Size(183, 19);
            label12.TabIndex = 1;
            label12.Text = "اختر غرفة للانضمام إلى اللعبة";
            // 
            // flpRooms
            // 
            flpRooms.AutoScroll = true;
            flpRooms.BackColor = Color.Transparent;
            flpRooms.Controls.Add(pnlRoomCard);
            flpRooms.Controls.Add(panel3);
            flpRooms.Controls.Add(panel1);
            flpRooms.Controls.Add(panel2);
            flpRooms.Controls.Add(label11);
            flpRooms.Dock = DockStyle.Fill;
            flpRooms.FlowDirection = FlowDirection.RightToLeft;
            flpRooms.Location = new Point(20, 100);
            flpRooms.Name = "flpRooms";
            flpRooms.Padding = new Padding(25, 10, 10, 10);
            flpRooms.Size = new Size(1049, 589);
            flpRooms.TabIndex = 1;
            // 
            // pnlRoomCard
            // 
            pnlRoomCard.BackColor = Color.FromArgb(22, 27, 34);
            pnlRoomCard.Controls.Add(uiButton1);
            pnlRoomCard.Controls.Add(button4);
            pnlRoomCard.Controls.Add(label10);
            pnlRoomCard.Controls.Add(label7);
            pnlRoomCard.Controls.Add(label4);
            pnlRoomCard.Controls.Add(pictureBox4);
            pnlRoomCard.Location = new Point(35, 20);
            pnlRoomCard.Margin = new Padding(10);
            pnlRoomCard.Name = "pnlRoomCard";
            pnlRoomCard.Padding = new Padding(20);
            pnlRoomCard.Size = new Size(230, 520);
            pnlRoomCard.TabIndex = 0;
            pnlRoomCard.Tag = "active / idle";
            // 
            // uiButton1
            // 
            uiButton1.Dock = DockStyle.Bottom;
            uiButton1.FillColor = Color.FromArgb(29, 78, 216);
            uiButton1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            uiButton1.Location = new Point(20, 464);
            uiButton1.MinimumSize = new Size(1, 1);
            uiButton1.Name = "uiButton1";
            uiButton1.Radius = 8;
            uiButton1.RectColor = Color.FromArgb(30, 58, 138);
            uiButton1.Size = new Size(190, 36);
            uiButton1.Style = Sunny.UI.UIStyle.Custom;
            uiButton1.TabIndex = 3;
            uiButton1.Text = "انضمام";
            uiButton1.TipsFont = new Font("Microsoft Sans Serif", 9F);
            // 
            // button4
            // 
            button4.Location = new Point(78, 410);
            button4.Name = "button4";
            button4.Size = new Size(75, 23);
            button4.TabIndex = 2;
            button4.Tag = "";
            button4.Text = "انضمام";
            button4.UseVisualStyleBackColor = true;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.BackColor = Color.Transparent;
            label10.Font = new Font("Segoe UI", 9F);
            label10.ForeColor = Color.FromArgb(63, 185, 80);
            label10.Location = new Point(82, 383);
            label10.Name = "label10";
            label10.Size = new Size(67, 15);
            label10.TabIndex = 1;
            label10.Text = "● 1/2 لاعبين";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.Transparent;
            label7.Font = new Font("Segoe UI", 9F);
            label7.ForeColor = Color.FromArgb(139, 148, 158);
            label7.Location = new Point(97, 317);
            label7.Name = "label7";
            label7.Size = new Size(36, 15);
            label7.TabIndex = 1;
            label7.Text = "ترابيزة";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label4.ForeColor = Color.FromArgb(230, 237, 243);
            label4.Location = new Point(75, 296);
            label4.Name = "label4";
            label4.Size = new Size(80, 21);
            label4.TabIndex = 1;
            label4.Text = "اسم الغرفة";
            // 
            // pictureBox4
            // 
            pictureBox4.BackColor = Color.FromArgb(13, 17, 23);
            pictureBox4.Dock = DockStyle.Top;
            pictureBox4.Image = Properties.Resources.pngwing_com__16_;
            pictureBox4.Location = new Point(20, 20);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(190, 244);
            pictureBox4.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox4.TabIndex = 0;
            pictureBox4.TabStop = false;
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(22, 27, 34);
            panel3.Controls.Add(button2);
            panel3.Controls.Add(label8);
            panel3.Controls.Add(label5);
            panel3.Controls.Add(label2);
            panel3.Controls.Add(pictureBox2);
            panel3.Location = new Point(285, 20);
            panel3.Margin = new Padding(10);
            panel3.Name = "panel3";
            panel3.Padding = new Padding(20);
            panel3.Size = new Size(230, 520);
            panel3.TabIndex = 0;
            panel3.Tag = "active / idle";
            // 
            // button2
            // 
            button2.Location = new Point(78, 410);
            button2.Name = "button2";
            button2.Size = new Size(75, 23);
            button2.TabIndex = 2;
            button2.Tag = "";
            button2.Text = "انضمام";
            button2.UseVisualStyleBackColor = true;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.BackColor = Color.Transparent;
            label8.Font = new Font("Segoe UI", 9F);
            label8.ForeColor = Color.FromArgb(63, 185, 80);
            label8.Location = new Point(82, 383);
            label8.Name = "label8";
            label8.Size = new Size(67, 15);
            label8.TabIndex = 1;
            label8.Text = "● 1/2 لاعبين";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.Font = new Font("Segoe UI", 9F);
            label5.ForeColor = Color.FromArgb(139, 148, 158);
            label5.Location = new Point(101, 317);
            label5.Name = "label5";
            label5.Size = new Size(28, 15);
            label5.TabIndex = 1;
            label5.Text = "جهاز";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(230, 237, 243);
            label2.Location = new Point(75, 296);
            label2.Name = "label2";
            label2.Size = new Size(80, 21);
            label2.TabIndex = 1;
            label2.Text = "اسم الغرفة";
            // 
            // pictureBox2
            // 
            pictureBox2.BackColor = Color.FromArgb(13, 17, 23);
            pictureBox2.Dock = DockStyle.Top;
            pictureBox2.Image = Properties.Resources.PS_Blue;
            pictureBox2.Location = new Point(20, 20);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Padding = new Padding(5);
            pictureBox2.Size = new Size(190, 244);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 0;
            pictureBox2.TabStop = false;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(22, 27, 34);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(lblPlayers);
            panel1.Controls.Add(lblRoomName);
            panel1.Controls.Add(pbRoomThumb);
            panel1.Location = new Point(535, 20);
            panel1.Margin = new Padding(10);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(20);
            panel1.Size = new Size(230, 520);
            panel1.TabIndex = 0;
            panel1.Tag = "active / idle";
            // 
            // button1
            // 
            button1.Location = new Point(78, 410);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 2;
            button1.Tag = "";
            button1.Text = "انضمام";
            button1.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 9F);
            label1.ForeColor = Color.FromArgb(63, 185, 80);
            label1.Location = new Point(82, 383);
            label1.Name = "label1";
            label1.Size = new Size(67, 15);
            label1.TabIndex = 1;
            label1.Text = "● 1/2 لاعبين";
            // 
            // lblPlayers
            // 
            lblPlayers.AutoSize = true;
            lblPlayers.BackColor = Color.Transparent;
            lblPlayers.Font = new Font("Segoe UI", 9F);
            lblPlayers.ForeColor = Color.FromArgb(139, 148, 158);
            lblPlayers.Location = new Point(101, 317);
            lblPlayers.Name = "lblPlayers";
            lblPlayers.Size = new Size(28, 15);
            lblPlayers.TabIndex = 1;
            lblPlayers.Text = "جهاز";
            // 
            // lblRoomName
            // 
            lblRoomName.AutoSize = true;
            lblRoomName.BackColor = Color.Transparent;
            lblRoomName.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblRoomName.ForeColor = Color.FromArgb(230, 237, 243);
            lblRoomName.Location = new Point(75, 296);
            lblRoomName.Name = "lblRoomName";
            lblRoomName.Size = new Size(80, 21);
            lblRoomName.TabIndex = 1;
            lblRoomName.Text = "اسم الغرفة";
            // 
            // pbRoomThumb
            // 
            pbRoomThumb.BackColor = Color.FromArgb(13, 17, 23);
            pbRoomThumb.Dock = DockStyle.Top;
            pbRoomThumb.Image = Properties.Resources.PS_Red;
            pbRoomThumb.Location = new Point(20, 20);
            pbRoomThumb.Name = "pbRoomThumb";
            pbRoomThumb.Size = new Size(190, 244);
            pbRoomThumb.SizeMode = PictureBoxSizeMode.Zoom;
            pbRoomThumb.TabIndex = 0;
            pbRoomThumb.TabStop = false;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(22, 27, 34);
            panel2.Controls.Add(uiButton2);
            panel2.Controls.Add(button3);
            panel2.Controls.Add(label9);
            panel2.Controls.Add(label6);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(pictureBox3);
            panel2.Location = new Point(785, 20);
            panel2.Margin = new Padding(10);
            panel2.Name = "panel2";
            panel2.Padding = new Padding(20);
            panel2.Size = new Size(230, 520);
            panel2.TabIndex = 0;
            panel2.Tag = "active / idle";
            // 
            // uiButton2
            // 
            uiButton2.Dock = DockStyle.Bottom;
            uiButton2.FillColor = Color.FromArgb(29, 78, 216);
            uiButton2.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            uiButton2.Location = new Point(20, 464);
            uiButton2.MinimumSize = new Size(1, 1);
            uiButton2.Name = "uiButton2";
            uiButton2.Radius = 8;
            uiButton2.RectColor = Color.FromArgb(30, 58, 138);
            uiButton2.Size = new Size(190, 36);
            uiButton2.Style = Sunny.UI.UIStyle.Custom;
            uiButton2.TabIndex = 3;
            uiButton2.Text = "انضمام";
            uiButton2.TipsFont = new Font("Microsoft Sans Serif", 9F);
            // 
            // button3
            // 
            button3.Location = new Point(78, 410);
            button3.Name = "button3";
            button3.Size = new Size(75, 23);
            button3.TabIndex = 2;
            button3.Tag = "";
            button3.Text = "انضمام";
            button3.UseVisualStyleBackColor = true;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.BackColor = Color.Transparent;
            label9.Font = new Font("Segoe UI", 9F);
            label9.ForeColor = Color.FromArgb(63, 185, 80);
            label9.Location = new Point(82, 383);
            label9.Name = "label9";
            label9.Size = new Size(67, 15);
            label9.TabIndex = 1;
            label9.Text = "● 1/2 لاعبين";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Transparent;
            label6.Font = new Font("Segoe UI", 9F);
            label6.ForeColor = Color.FromArgb(139, 148, 158);
            label6.Location = new Point(101, 317);
            label6.Name = "label6";
            label6.Size = new Size(28, 15);
            label6.TabIndex = 1;
            label6.Text = "جهاز";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label3.ForeColor = Color.FromArgb(230, 237, 243);
            label3.Location = new Point(75, 296);
            label3.Name = "label3";
            label3.Size = new Size(80, 21);
            label3.TabIndex = 1;
            label3.Text = "اسم الغرفة";
            // 
            // pictureBox3
            // 
            pictureBox3.BackColor = Color.FromArgb(13, 17, 23);
            pictureBox3.Dock = DockStyle.Top;
            pictureBox3.Image = Properties.Resources.PS_White;
            pictureBox3.Location = new Point(20, 20);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(190, 244);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 0;
            pictureBox3.TabStop = false;
            // 
            // label11
            // 
            label11.BackColor = Color.Transparent;
            label11.Font = new Font("Segoe UI", 10F);
            label11.ForeColor = Color.FromArgb(139, 148, 158);
            label11.Location = new Point(28, 550);
            label11.Name = "label11";
            label11.Size = new Size(134, 30);
            label11.TabIndex = 1;
            label11.Text = "إجمالي الغرف: 4 غرف";
            label11.TextAlign = ContentAlignment.MiddleRight;
            // 
            // ucGames
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(13, 17, 23);
            Controls.Add(flpRooms);
            Controls.Add(pnlGamesHeader);
            Name = "ucGames";
            Padding = new Padding(20);
            RightToLeft = RightToLeft.Yes;
            Size = new Size(1089, 709);
            pnlGamesHeader.ResumeLayout(false);
            pnlGamesHeader.PerformLayout();
            flpRooms.ResumeLayout(false);
            pnlRoomCard.ResumeLayout(false);
            pnlRoomCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pbRoomThumb).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ResumeLayout(false);
        }

        #endregion


        private Panel pnlGamesHeader;
        private Label lblGamesTitle;
        private FlowLayoutPanel flpRooms;
        private Panel pnlRoomCard;
        private Panel panel2;
        private Panel panel3;
        private Label label4;
        private PictureBox pictureBox4;
        private Label label3;
        private PictureBox pictureBox3;
        private Label label2;
        private PictureBox pictureBox2;
        private Label label7;
        private Label label6;
        private Label label5;
        private Panel panel1;
        private Label lblPlayers;
        private Label lblRoomName;
        private PictureBox pbRoomThumb;
        private Button button4;
        private Label label10;
        private Button button3;
        private Label label9;
        private Button button2;
        private Label label8;
        private Button button1;
        private Label label1;
        private Label label11;
        private Label label12;
        private Sunny.UI.UIButton uiButton1;
        private Sunny.UI.UIButton uiButton2;
        private Sunny.UI.UIButton uiButton3;
    }
}
