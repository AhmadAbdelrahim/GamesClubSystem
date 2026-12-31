using System;
using System.Collections.Generic;
using System.Text;
using System.Data.SQLite;

namespace GamesClubShared.Utilities
{
    public static class BackupManager
    {
        //private static readonly string _dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "GamesClub.db");

        //النسخ يقرأ مكان القاعدة الفعلية من الإعدادات وينسخها بأمان وهي مفتوحة، بدل نسخ ملف باسم غلط
        private static string ConnectionString => GamesClubShared.Configuration.ConfigurationManager.Instance.GetConnectionString();

        private static string DbPath => new SQLiteConnectionStringBuilder(ConnectionString).DataSource;

        private static void Copy(string fromConnection, string toConnection)
        {
            using var source = new SQLiteConnection(fromConnection);
            using var target = new SQLiteConnection(toConnection);
            source.Open();
            target.Open();
            source.BackupDatabase(target, "main", "main", -1, null, 0);
        }


        private static readonly string _backupFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Backups");

        // ══════════════════════════════════════
        // نسخ احتياطي يدوي
        // ══════════════════════════════════════
        public static bool BackupNow(bool silent = false)
        {
            try
            {
                Directory.CreateDirectory(_backupFolder);

                string fileName = $"GamesClub_{DateTime.Now:yyyyMMdd_HHmmss}.db";
                string destPath = Path.Combine(_backupFolder, fileName);

                Copy(ConnectionString, $"Data Source={destPath}");

                // احتفظ بآخر 10 نسخ فقط — احذف الأقدم
                CleanOldBackups(keep: 10);

                if (!silent)
                    MessageBox.Show($"تم حفظ النسخة الاحتياطية:\n{fileName}", "النسخ الاحتياطي", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return true;
            }
            catch (Exception ex)
            {
                if (!silent)
                    MessageBox.Show("فشل النسخ الاحتياطي. راجع ملف السجل.", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // ══════════════════════════════════════
        // نسخ احتياطي تلقائي عند فتح البرنامج
        // ══════════════════════════════════════
        public static void AutoBackupIfNeeded()
        {
            // نسخ تلقائي مرة يومياً فقط
            string todayBackup = Path.Combine(_backupFolder,$"GamesClub_{DateTime.Now:yyyyMMdd}");

            bool alreadyBackedUp = Directory.Exists(_backupFolder) && Directory.GetFiles(_backupFolder, $"GamesClub_{DateTime.Now:yyyyMMdd}*.db").Length > 0;

            if (!alreadyBackedUp && File.Exists(DbPath))
                BackupNow(silent: true);
        }

        // ══════════════════════════════════════
        // استعادة نسخة احتياطية
        // ══════════════════════════════════════
        public static bool RestoreBackup()
        {
            using var dlg = new OpenFileDialog
            {
                Title = "Select Backup to Restore",
                InitialDirectory = _backupFolder,
                Filter = "Database Files (*.db)|*.db"
            };

            if (dlg.ShowDialog() != DialogResult.OK) return false;

            var confirm = MessageBox.Show("سيتم استبدال قاعدة البيانات الحالية!\nهل أنت متأكد؟", "تأكيد الاستعادة",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return false;

            try
            {
                // نسخة احتياطية للحالي قبل الاستعادة
                BackupNow(silent: true);
                Copy($"Data Source={dlg.FileName}", ConnectionString);

                MessageBox.Show("تمت استعادة قاعدة البيانات بنجاح.", "الاستعادة", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("فشلت الاستعادة. راجع ملف السجل.", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private static void CleanOldBackups(int keep)
        {
            var files = Directory.GetFiles(_backupFolder, "*.db").OrderByDescending(f => f).Skip(keep);
            foreach (var f in files)
                try { File.Delete(f); } catch { }
        }
    }
}