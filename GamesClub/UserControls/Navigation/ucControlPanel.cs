
namespace GamesClub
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
