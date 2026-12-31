
using GamesClub.Services;
using GamesClub_DataAL.Core;
using GamesClub_DataAL.Repositories;
using GamesClubShared.Security;
using GamesClubShared.Session;
using GamesClubShared.Utilities;
using System.Globalization;
using System.Text;

namespace GamesClub
{
    public static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main(string[] args)
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            // ── أداء: تفعيل Visual Styles ────────────────────────
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // ── أداء: GDI+ على مستوى التطبيق ────────────────────
            Application.SetHighDpiMode(HighDpiMode.PerMonitorV2);

            // ── أمان: معالجة الأخطاء غير المتوقعة ───────────────
            Application.ThreadException += OnThreadException;
            AppDomain.CurrentDomain.UnhandledException += OnUnhandledException;

            GenericPrinter.PreviewService = new PrintPreviewService();

            if (args.Contains("--station"))
            {
                Application.Run(new frmStationClient());
                return;
            }

            // ── تشغيل التطبيق ────────────────────────────────────
            //Application.Run(new frmGamesClub());
            //Application.Run(new Form1());
            //Application.Run(new frmLogin());
            //Application.Run(new frmDashboard());
            //Application.Run(new frmAddMember());


            // تهيئة قاعدة البيانات قبل فتح أي شاشة
            try
            {
                BackupManager.AutoBackupIfNeeded(); // نسخة احتياطية قبل أي تعديل على بنية القاعدة
                DbSchemaManager.InitializeDatabase();
            }
            catch (Exception ex)
            {
                LogError(ex);

                MessageBox.Show(
                    "تعذر تهيئة قاعدة البيانات. سيتم إغلاق البرنامج.",
                    "خطأ في قاعدة البيانات",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error,
                    MessageBoxDefaultButton.Button1,
                    MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading);

                return;
            }

            if (!new USERS_DA().HasAnyUser())
            {
                using var setup = new frmFirstSetup();
                if (setup.ShowDialog() != DialogResult.OK) return;
            }

            using (var login = new frmLogin())
                if (login.ShowDialog() != DialogResult.OK) return;

            if (!RecoveryCodeStore.Exists && UserSession.IsCurrentUserAdmin())
            {
                using var recovery = new frmRecoveryCode(RecoveryCodeStore.Create());
                if (recovery.ShowDialog() != DialogResult.OK) return;
            }

            using var mainForm = new frmDashboard();
            Application.Run(mainForm);
        }

        // ── Error Handlers ────────────────────────────────────
        private static void OnThreadException(object sender, ThreadExceptionEventArgs e)
        {
            LogError(e.Exception);
            MessageBox.Show($"حدث خطأ غير متوقع:\n{e.Exception.Message}", "خطأ",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error,
                MessageBoxDefaultButton.Button1,
                MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading);
        }

        private static void OnUnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            if (e.ExceptionObject is Exception ex)
            {
                LogError(ex);

                MessageBox.Show("حدث خطأ حرج غير متوقع. سيتم إغلاق التطبيق.\nالرجاء التواصل مع الدعم الفني.",
                    "خطأ حرج",
                    MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1,
                    MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading);

                // محاولة حفظ الحالة الحالية
                try { /* SaveApplicationState(); */ }
                catch { }

                Environment.Exit(1);
            }
        }
        private static void LogError(Exception ex)
        {
            try
            {
                var logPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "GamesClub", "Logs");

                Directory.CreateDirectory(logPath);

                var logFile = Path.Combine(logPath, $"error_{DateTime.Now:yyyyMMdd}.log");
                var logEntry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {ex?.GetType().Name}: {ex?.Message}\n{ex?.StackTrace}\n\n";

                File.AppendAllText(logFile, logEntry, Encoding.UTF8);
            }
            catch (Exception fileEx)
            {
                // كحد أدنى: كتابة إلى EventLog أو console
                try { System.Diagnostics.EventLog.WriteEntry("GamesClub", $"Logging failed: {fileEx.Message}"); }
                catch { /* تجاهل */ }
            }
        }
    }
}