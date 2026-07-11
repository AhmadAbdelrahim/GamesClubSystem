using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Windows.Forms;

namespace GamesClub_PL
{
    public partial class ucControlPanel : UserControl
    {
        public ucControlPanel()
        {
            InitializeComponent();
        }
      
        public event Action<string> OnGameTypeClicked;

        public event Action<string> OnRoomClicked;

    }
}
