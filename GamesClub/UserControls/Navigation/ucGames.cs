using GamesClub.Services;

namespace GamesClub
{
    public partial class ucGames : UserControl
    {
        // label10, label9, label8, label1   هياخدو لون في حالة انه يكون نشط ولون مختلف في حالة انه يكون متاح

        public ucGames()
        {
            InitializeComponent();
            UiHelpers.ComingSoon(button1, button2, button3, button4, uiButton1, uiButton2, uiButton3);
        }
    }
}