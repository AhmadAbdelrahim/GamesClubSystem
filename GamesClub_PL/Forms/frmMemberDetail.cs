using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GamesClub_PL
{
    public partial class frmMemberDetail : Form
    {
        private string _memberId {  get; init; }

        public frmMemberDetail(string id)
        {
            InitializeComponent();
            _memberId = id;
        }
    }
}
