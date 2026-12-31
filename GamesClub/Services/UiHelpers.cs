namespace GamesClub.Services
{
    public static class UiHelpers
    {
        public static void ComingSoon(params Control[] controls)
        {
            foreach (var control in controls)
            {
                control.Enabled = false;
                control.Text = $"{control.Text} (قريبًا)";
            }
        }
    }
}