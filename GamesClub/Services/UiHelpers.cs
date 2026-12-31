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

        public static void SetText(Control control, string text)
        {
            if (control.Text != text) control.Text = text;
        }
    }
}