namespace GamesClub_PL.UserControls
{
    partial class uc8Pool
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
            components = new System.ComponentModel.Container();
            grpTable = new GroupBox();
            lblName = new Label();
            btnStartStop = new Button();
            timer1 = new System.Windows.Forms.Timer(components);
            lblTime = new Label();
            toolStripTextBox1 = new ToolStrip();
            grpTable.SuspendLayout();
            SuspendLayout();
            // 
            // grpTable
            // 
            grpTable.Controls.Add(toolStripTextBox1);
            grpTable.Controls.Add(btnStartStop);
            grpTable.Controls.Add(lblTime);
            grpTable.Controls.Add(lblName);
            grpTable.Location = new Point(4, 5);
            grpTable.Margin = new Padding(4, 4, 4, 4);
            grpTable.Name = "grpTable";
            grpTable.Padding = new Padding(4, 4, 4, 4);
            grpTable.Size = new Size(350, 314);
            grpTable.TabIndex = 0;
            grpTable.TabStop = false;
            grpTable.Text = "grpTable";
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(30, 67);
            lblName.Margin = new Padding(4, 0, 4, 0);
            lblName.Name = "lblName";
            lblName.Size = new Size(69, 21);
            lblName.TabIndex = 0;
            lblName.Text = "lblName";
            // 
            // btnStartStop
            // 
            btnStartStop.Location = new Point(107, 208);
            btnStartStop.Margin = new Padding(4, 4, 4, 4);
            btnStartStop.Name = "btnStartStop";
            btnStartStop.Size = new Size(136, 52);
            btnStartStop.TabIndex = 1;
            btnStartStop.Text = "btnStartStop";
            btnStartStop.UseVisualStyleBackColor = true;
            // 
            // lblTime
            // 
            lblTime.AutoSize = true;
            lblTime.Location = new Point(30, 132);
            lblTime.Margin = new Padding(4, 0, 4, 0);
            lblTime.Name = "lblTime";
            lblTime.Size = new Size(61, 21);
            lblTime.TabIndex = 0;
            lblTime.Text = "lblTime";
            // 
            // toolStripTextBox1
            // 
            toolStripTextBox1.Location = new Point(4, 26);
            toolStripTextBox1.Name = "toolStripTextBox1";
            toolStripTextBox1.Size = new Size(342, 25);
            toolStripTextBox1.TabIndex = 2;
            toolStripTextBox1.Text = "toolStripTextBox1";
            // 
            // uc8Pool
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(grpTable);
            Font = new Font("Segoe UI", 12F);
            Margin = new Padding(4, 4, 4, 4);
            Name = "uc8Pool";
            Size = new Size(358, 325);
            grpTable.ResumeLayout(false);
            grpTable.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grpTable;
        private Label lblName;
        private Button btnStartStop;
        private System.Windows.Forms.Timer timer1;
        private Label lblTime;
        private ToolStrip toolStripTextBox1;
    }
}
