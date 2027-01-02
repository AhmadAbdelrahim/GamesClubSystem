namespace GamesClub
{
    partial class frmRentDialog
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
            label3 = new Label();
            txtbPlayerName = new TextBox();
            numHourlyRate = new NumericUpDown();
            label4 = new Label();
            btnConfirm = new Button();
            btnCancel = new Button();
            ((System.ComponentModel.ISupportInitialize)numHourlyRate).BeginInit();
            SuspendLayout();
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(87, 91);
            label3.Name = "label3";
            label3.Size = new Size(97, 21);
            label3.TabIndex = 4;
            label3.Text = "اســـــم اللاعب";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtbPlayerName
            // 
            txtbPlayerName.Location = new Point(190, 88);
            txtbPlayerName.Name = "txtbPlayerName";
            txtbPlayerName.RightToLeft = RightToLeft.Yes;
            txtbPlayerName.Size = new Size(189, 29);
            txtbPlayerName.TabIndex = 0;
            // 
            // numHourlyRate
            // 
            numHourlyRate.DecimalPlaces = 2;
            numHourlyRate.Location = new Point(190, 143);
            numHourlyRate.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            numHourlyRate.Name = "numHourlyRate";
            numHourlyRate.RightToLeft = RightToLeft.Yes;
            numHourlyRate.Size = new Size(87, 29);
            numHourlyRate.TabIndex = 1;
            numHourlyRate.TextAlign = HorizontalAlignment.Center;
            numHourlyRate.UpDownAlign = LeftRightAlignment.Left;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(87, 147);
            label4.Name = "label4";
            label4.Size = new Size(97, 21);
            label4.TabIndex = 5;
            label4.Text = "السعر/الساعة";
            label4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnConfirm
            // 
            btnConfirm.Location = new Point(87, 205);
            btnConfirm.Name = "btnConfirm";
            btnConfirm.Size = new Size(97, 38);
            btnConfirm.TabIndex = 2;
            btnConfirm.Text = "تأكيد";
            btnConfirm.UseVisualStyleBackColor = true;
            btnConfirm.Click += btnConfirm_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(282, 205);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(97, 38);
            btnCancel.TabIndex = 3;
            btnCancel.Text = "إلغاء";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // frmRentDialog
            // 
            ClientSize = new Size(467, 330);
            Controls.Add(btnCancel);
            Controls.Add(btnConfirm);
            Controls.Add(numHourlyRate);
            Controls.Add(txtbPlayerName);
            Controls.Add(label4);
            Controls.Add(label3);
            Font = new Font("Segoe UI", 12F);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmRentDialog";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "بداية اللعب";
            ((System.ComponentModel.ISupportInitialize)numHourlyRate).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private Label label3;
        private TextBox txtbPlayerName;
        private NumericUpDown numHourlyRate;
        private Label label4;
        private Button btnConfirm;
        private Button btnCancel;
    }
}