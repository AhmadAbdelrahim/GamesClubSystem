namespace GamesClub.Tests
{
    partial class Form1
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
            ctrl8PoolStation1 = new GamesClub_PL.ctrl8Pool();
            ctrl8PoolStation2 = new GamesClub_PL.ctrl8Pool();
            ctrlPS1 = new GamesClub_PL.ctrlPlayStation();
            ctrlPlayStation1 = new GamesClub_PL.ctrlPlayStation();
            SuspendLayout();
            // 
            // ctrl8PoolStation1
            // 
            ctrl8PoolStation1.HourlyRate = new decimal(new int[] { 100, 0, 0, 0 });
            ctrl8PoolStation1.Location = new Point(12, 12);
            ctrl8PoolStation1.Name = "ctrl8PoolStation1";
            ctrl8PoolStation1.Size = new Size(516, 390);
            ctrl8PoolStation1.TabIndex = 0;
            ctrl8PoolStation1.TableTitle = "Table 1";
            // 
            // ctrl8PoolStation2
            // 
            ctrl8PoolStation2.HourlyRate = new decimal(new int[] { 100, 0, 0, 0 });
            ctrl8PoolStation2.Location = new Point(569, 12);
            ctrl8PoolStation2.Name = "ctrl8PoolStation2";
            ctrl8PoolStation2.Size = new Size(518, 390);
            ctrl8PoolStation2.TabIndex = 1;
            ctrl8PoolStation2.TableTitle = "Table 2";
            // 
            // ctrlPS1
            // 
            ctrlPS1.HourlyRate = new decimal(new int[] { 100, 0, 0, 0 });
            ctrlPS1.Location = new Point(12, 424);
            ctrlPS1.Name = "ctrlPS1";
            ctrlPS1.Size = new Size(516, 392);
            ctrlPS1.TabIndex = 2;
            ctrlPS1.TableTitle = "PS Station 1";
            // 
            // ctrlPlayStation1
            // 
            ctrlPlayStation1.HourlyRate = new decimal(new int[] { 100, 0, 0, 0 });
            ctrlPlayStation1.Location = new Point(569, 424);
            ctrlPlayStation1.Name = "ctrlPlayStation1";
            ctrlPlayStation1.Size = new Size(516, 392);
            ctrlPlayStation1.TabIndex = 2;
            ctrlPlayStation1.TableTitle = "PS Station 1";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1103, 828);
            Controls.Add(ctrl8PoolStation1);
            Controls.Add(ctrl8PoolStation2);
            Controls.Add(ctrlPlayStation1);
            Controls.Add(ctrlPS1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
        }

        // ✅ declarations في أسفل الملف
        private GamesClub_PL.ctrl8Pool ctrl8PoolStation1;
        private GamesClub_PL.ctrl8Pool ctrl8PoolStation2;
        private GamesClub_PL.ctrlPlayStation ctrlPS1;
        #endregion

        private GamesClub_PL.ctrlPlayStation ctrlPlayStation1;
    }
}
