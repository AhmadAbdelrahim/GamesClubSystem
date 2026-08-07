namespace GamesClub.Forms
{
    partial class frmSendMessage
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
            rtbMessage = new Sunny.UI.UIRichTextBox();
            btnSend = new Sunny.UI.UIButton();
            btnCancel = new Sunny.UI.UIButton();
            SuspendLayout();
            // 
            // rtbMessage
            // 
            rtbMessage.FillColor = Color.White;
            rtbMessage.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rtbMessage.Location = new Point(10, 14);
            rtbMessage.Margin = new Padding(4, 5, 4, 5);
            rtbMessage.MinimumSize = new Size(1, 1);
            rtbMessage.Name = "rtbMessage";
            rtbMessage.Padding = new Padding(2);
            rtbMessage.ShowText = false;
            rtbMessage.Size = new Size(404, 134);
            rtbMessage.TabIndex = 1;
            rtbMessage.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // btnSend
            // 
            btnSend.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            btnSend.Location = new Point(12, 161);
            btnSend.MinimumSize = new Size(1, 1);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(100, 35);
            btnSend.TabIndex = 2;
            btnSend.Text = "إرسال";
            btnSend.TipsFont = new Font("Microsoft Sans Serif", 9F);
            btnSend.Click += btnSend_Click;
            // 
            // btnCancel
            // 
            btnCancel.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            btnCancel.Location = new Point(313, 161);
            btnCancel.MinimumSize = new Size(1, 1);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(100, 35);
            btnCancel.TabIndex = 2;
            btnCancel.Text = "إلغاء";
            btnCancel.TipsFont = new Font("Microsoft Sans Serif", 9F);
            btnCancel.Click += btnCancel_Click;
            // 
            // frmSendMessage
            // 
            AcceptButton = btnSend;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoValidate = AutoValidate.EnablePreventFocusChange;
            CancelButton = btnCancel;
            ClientSize = new Size(425, 208);
            Controls.Add(btnCancel);
            Controls.Add(btnSend);
            Controls.Add(rtbMessage);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "frmSendMessage";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ارسال رسالة";
            ResumeLayout(false);
        }

        #endregion

        private Sunny.UI.UIRichTextBox rtbMessage;
        private Sunny.UI.UIButton btnSend;
        private Sunny.UI.UIButton btnCancel;
    }
}