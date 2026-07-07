using GamesClub_PL.Properties;

namespace GamesClub_PL
{
    partial class frmGamesClub
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            btnReport = new Button();
            btnViewDB = new Button();
            lblCurrentUser = new Label();
            btnUsers = new Button();
            btnQueue = new Button();
            btnBackup = new Button();
            btnLogout = new Button();
            lblCurrentTime = new Label();
            timer2 = new System.Windows.Forms.Timer(components);
            toolTip1 = new ToolTip(components);
            ctrl8Pool1 = new ctrl8Pool();
            ctrlPlayStation1 = new ctrlPlayStation();
            ctrlPlayStation2 = new ctrlPlayStation();
            ctrlPlayStation3 = new ctrlPlayStation();
            btnDashboard = new Button();
            SuspendLayout();
            // 
            // btnReport
            // 
            btnReport.BackColor = Color.FromArgb(240, 242, 245);
            btnReport.Font = new Font("Microsoft Sans Serif", 12F);
            btnReport.ForeColor = Color.Black;
            btnReport.Image = Resources.report_48;
            btnReport.Location = new Point(78, 13);
            btnReport.Name = "btnReport";
            btnReport.Size = new Size(67, 60);
            btnReport.TabIndex = 4;
            toolTip1.SetToolTip(btnReport, "عرض تقارير");
            btnReport.UseVisualStyleBackColor = false;
            btnReport.Click += btnReport_Click;
            // 
            // btnViewDB
            // 
            btnViewDB.BackColor = Color.FromArgb(240, 242, 245);
            btnViewDB.Font = new Font("Microsoft Sans Serif", 12F);
            btnViewDB.ForeColor = Color.Black;
            btnViewDB.Image = Resources.table_48;
            btnViewDB.Location = new Point(9, 12);
            btnViewDB.Name = "btnViewDB";
            btnViewDB.Size = new Size(67, 60);
            btnViewDB.TabIndex = 5;
            toolTip1.SetToolTip(btnViewDB, "عرض جميع جلسات الألعاب");
            btnViewDB.UseVisualStyleBackColor = false;
            btnViewDB.Click += btnViewDB_Click;
            // 
            // lblCurrentUser
            // 
            lblCurrentUser.AutoSize = true;
            lblCurrentUser.Location = new Point(933, 51);
            lblCurrentUser.Name = "lblCurrentUser";
            lblCurrentUser.RightToLeft = RightToLeft.No;
            lblCurrentUser.Size = new Size(100, 20);
            lblCurrentUser.TabIndex = 6;
            lblCurrentUser.Text = "Current User";
            lblCurrentUser.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnUsers
            // 
            btnUsers.BackColor = Color.FromArgb(240, 242, 245);
            btnUsers.ForeColor = Color.Black;
            btnUsers.Image = Resources.users_48;
            btnUsers.Location = new Point(147, 13);
            btnUsers.Name = "btnUsers";
            btnUsers.Size = new Size(67, 60);
            btnUsers.TabIndex = 7;
            toolTip1.SetToolTip(btnUsers, "المستخدمين");
            btnUsers.UseVisualStyleBackColor = false;
            btnUsers.Click += btnUsers_Click;
            // 
            // btnQueue
            // 
            btnQueue.BackColor = Color.FromArgb(240, 242, 245);
            btnQueue.ForeColor = Color.Black;
            btnQueue.Image = Resources.Queue_48;
            btnQueue.Location = new Point(216, 13);
            btnQueue.Name = "btnQueue";
            btnQueue.Size = new Size(67, 60);
            btnQueue.TabIndex = 8;
            toolTip1.SetToolTip(btnQueue, "حجز دور");
            btnQueue.UseVisualStyleBackColor = false;
            btnQueue.Click += btnQueue_Click;
            // 
            // btnBackup
            // 
            btnBackup.BackColor = Color.FromArgb(240, 242, 245);
            btnBackup.ForeColor = Color.Black;
            btnBackup.Image = Resources.Backup_restore_48;
            btnBackup.Location = new Point(285, 13);
            btnBackup.Name = "btnBackup";
            btnBackup.Size = new Size(67, 60);
            btnBackup.TabIndex = 9;
            toolTip1.SetToolTip(btnBackup, "نسخة احتياطية");
            btnBackup.UseVisualStyleBackColor = false;
            btnBackup.Click += btnBackup_Click;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.FromArgb(240, 242, 245);
            btnLogout.ForeColor = Color.Black;
            btnLogout.Image = Resources.logout_48;
            btnLogout.Location = new Point(355, 13);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(67, 60);
            btnLogout.TabIndex = 10;
            toolTip1.SetToolTip(btnLogout, "خروج");
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // lblCurrentTime
            // 
            lblCurrentTime.AutoSize = true;
            lblCurrentTime.BackColor = Color.Transparent;
            lblCurrentTime.ForeColor = Color.Blue;
            lblCurrentTime.Location = new Point(971, 22);
            lblCurrentTime.Name = "lblCurrentTime";
            lblCurrentTime.RightToLeft = RightToLeft.No;
            lblCurrentTime.Size = new Size(39, 20);
            lblCurrentTime.TabIndex = 11;
            lblCurrentTime.Text = "time";
            lblCurrentTime.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // timer2
            // 
            timer2.Enabled = true;
            timer2.Interval = 1000;
            timer2.Tick += timer2_Tick;
            // 
            // ctrl8Pool1
            // 
            ctrl8Pool1.BorderStyle = BorderStyle.FixedSingle;
            ctrl8Pool1.Font = new Font("Segoe UI", 12F);
            ctrl8Pool1.HourlyRate = new decimal(new int[] { 100, 0, 0, 0 });
            ctrl8Pool1.Location = new Point(548, 491);
            ctrl8Pool1.Margin = new Padding(4);
            ctrl8Pool1.Name = "ctrl8Pool1";
            ctrl8Pool1.RightToLeft = RightToLeft.Yes;
            ctrl8Pool1.Size = new Size(518, 392);
            ctrl8Pool1.TabIndex = 12;
            ctrl8Pool1.TableTitle = "ترابيزة";
            // 
            // ctrlPlayStation1
            // 
            ctrlPlayStation1.BorderStyle = BorderStyle.FixedSingle;
            ctrlPlayStation1.Font = new Font("Segoe UI", 12F);
            ctrlPlayStation1.HourlyRate = new decimal(new int[] { 100, 0, 0, 0 });
            ctrlPlayStation1.Location = new Point(11, 79);
            ctrlPlayStation1.Margin = new Padding(4);
            ctrlPlayStation1.Name = "ctrlPlayStation1";
            ctrlPlayStation1.RightToLeft = RightToLeft.Yes;
            ctrlPlayStation1.Size = new Size(518, 392);
            ctrlPlayStation1.TabIndex = 13;
            ctrlPlayStation1.TableTitle = "جهاز";
            // 
            // ctrlPlayStation2
            // 
            ctrlPlayStation2.BorderStyle = BorderStyle.FixedSingle;
            ctrlPlayStation2.Font = new Font("Segoe UI", 12F);
            ctrlPlayStation2.HourlyRate = new decimal(new int[] { 100, 0, 0, 0 });
            ctrlPlayStation2.Location = new Point(548, 79);
            ctrlPlayStation2.Margin = new Padding(4);
            ctrlPlayStation2.Name = "ctrlPlayStation2";
            ctrlPlayStation2.RightToLeft = RightToLeft.Yes;
            ctrlPlayStation2.Size = new Size(518, 392);
            ctrlPlayStation2.TabIndex = 13;
            ctrlPlayStation2.TableTitle = "جهاز";
            // 
            // ctrlPlayStation3
            // 
            ctrlPlayStation3.BorderStyle = BorderStyle.FixedSingle;
            ctrlPlayStation3.Font = new Font("Segoe UI", 12F);
            ctrlPlayStation3.HourlyRate = new decimal(new int[] { 100, 0, 0, 0 });
            ctrlPlayStation3.Location = new Point(11, 491);
            ctrlPlayStation3.Margin = new Padding(4);
            ctrlPlayStation3.Name = "ctrlPlayStation3";
            ctrlPlayStation3.RightToLeft = RightToLeft.Yes;
            ctrlPlayStation3.Size = new Size(518, 392);
            ctrlPlayStation3.TabIndex = 13;
            ctrlPlayStation3.TableTitle = "جهاز";
            // 
            // btnDashboard
            // 
            btnDashboard.Location = new Point(548, 22);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(131, 49);
            btnDashboard.TabIndex = 14;
            btnDashboard.Text = "Dashboard";
            btnDashboard.UseVisualStyleBackColor = true;
            btnDashboard.Click += btnDashboard_Click;
            // 
            // frmGamesClub
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1069, 898);
            Controls.Add(btnDashboard);
            Controls.Add(ctrlPlayStation3);
            Controls.Add(ctrlPlayStation2);
            Controls.Add(ctrlPlayStation1);
            Controls.Add(ctrl8Pool1);
            Controls.Add(lblCurrentTime);
            Controls.Add(btnLogout);
            Controls.Add(btnBackup);
            Controls.Add(btnQueue);
            Controls.Add(btnUsers);
            Controls.Add(lblCurrentUser);
            Controls.Add(btnViewDB);
            Controls.Add(btnReport);
            Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(4);
            MaximizeBox = false;
            Name = "frmGamesClub";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "نادي الألعاب";
            toolTip1.SetToolTip(this, "نادي الألعاب");
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button btnReport;
        private Button btnViewDB;
        private Label lblCurrentUser;
        private Button btnUsers;
        private Button btnQueue;
        private Button btnBackup;
        private Button btnLogout;
        private Label lblCurrentTime;
        private System.Windows.Forms.Timer timer2;
        private ToolTip toolTip1;
        private ctrl8Pool ctrl8Pool1;
        private ctrlPlayStation ctrlPlayStation1;
        private ctrlPlayStation ctrlPlayStation2;
        private ctrlPlayStation ctrlPlayStation3;
        private Button btnDashboard;
    }
}
