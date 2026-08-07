using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GamesClub.Forms
{
    public partial class frmSendMessage : Form
    {
        public string MessageText
        {
            get
            {
                return rtbMessage.Text.Trim();
            }
        }

        public frmSendMessage()
        {
            InitializeComponent();
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(rtbMessage.Text))
            {
                MessageBox.Show("اكتب الرسالة أولاً");
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
