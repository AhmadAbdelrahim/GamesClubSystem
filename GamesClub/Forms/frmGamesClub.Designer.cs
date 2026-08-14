
using GamesClub.Properties;

namespace GamesClub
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
            uc8Pool1 = new uc8Pool();
            ucPlayStation1 = new ucPlayStation();
            ucPlayStation2 = new ucPlayStation();
            ucPlayStation3 = new ucPlayStation();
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
            // uc8Pool1
            // 
            uc8Pool1.BorderStyle = BorderStyle.FixedSingle;
            uc8Pool1.Font = new Font("Segoe UI", 12F);
            uc8Pool1.HourlyRate = new decimal(new int[] { 100, 0, 0, 0 });
            uc8Pool1.Location = new Point(548, 491);
            uc8Pool1.Margin = new Padding(4);
            uc8Pool1.Name = "uc8Pool1";
            uc8Pool1.RightToLeft = RightToLeft.Yes;
            uc8Pool1.Size = new Size(518, 392);
            uc8Pool1.TabIndex = 12;
            uc8Pool1.TableTitle = "ترابيزة";
            // 
            // ucPlayStation1
            // 
            ucPlayStation1.BorderStyle = BorderStyle.FixedSingle;
            ucPlayStation1.Font = new Font("Segoe UI", 12F);
            ucPlayStation1.HourlyRate = new decimal(new int[] { 100, 0, 0, 0 });
            ucPlayStation1.Location = new Point(11, 79);
            ucPlayStation1.Margin = new Padding(4);
            ucPlayStation1.Name = "ucPlayStation1";
            ucPlayStation1.RightToLeft = RightToLeft.Yes;
            ucPlayStation1.Size = new Size(518, 392);
            ucPlayStation1.TabIndex = 13;
            ucPlayStation1.TableTitle = "جهاز";
            // 
            // ucPlayStation2
            // 
            ucPlayStation2.BorderStyle = BorderStyle.FixedSingle;
            ucPlayStation2.Font = new Font("Segoe UI", 12F);
            ucPlayStation2.HourlyRate = new decimal(new int[] { 100, 0, 0, 0 });
            ucPlayStation2.Location = new Point(548, 79);
            ucPlayStation2.Margin = new Padding(4);
            ucPlayStation2.Name = "ucPlayStation2";
            ucPlayStation2.RightToLeft = RightToLeft.Yes;
            ucPlayStation2.Size = new Size(518, 392);
            ucPlayStation2.TabIndex = 13;
            ucPlayStation2.TableTitle = "جهاز";
            // 
            // ucPlayStation3
            // 
            ucPlayStation3.BorderStyle = BorderStyle.FixedSingle;
            ucPlayStation3.Font = new Font("Segoe UI", 12F);
            ucPlayStation3.HourlyRate = new decimal(new int[] { 100, 0, 0, 0 });
            ucPlayStation3.Location = new Point(11, 491);
            ucPlayStation3.Margin = new Padding(4);
            ucPlayStation3.Name = "ucPlayStation3";
            ucPlayStation3.RightToLeft = RightToLeft.Yes;
            ucPlayStation3.Size = new Size(518, 392);
            ucPlayStation3.TabIndex = 13;
            ucPlayStation3.TableTitle = "جهاز";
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
            Controls.Add(ucPlayStation3);
            Controls.Add(ucPlayStation2);
            Controls.Add(ucPlayStation1);
            Controls.Add(uc8Pool1);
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
        private uc8Pool uc8Pool1;
        private ucPlayStation ucPlayStation1;
        private ucPlayStation ucPlayStation2;
        private ucPlayStation ucPlayStation3;
        private Button btnDashboard;
    }
}
