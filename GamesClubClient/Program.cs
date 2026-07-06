namespace GamesClubClient
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
           
            ApplicationConfiguration.Initialize();

            // ✅ يبدأ مباشرة بفورم الجلسة — بدون Login
            Application.Run(new frmStationClient());
            //Application.Run(new frmLockScreen());
        }
    }
}