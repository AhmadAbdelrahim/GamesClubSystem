using System;
using System.Collections.Generic;
using System.Text;

namespace GamesClubShared.Utilities
{
    public static class BackupManager
    {
        private static readonly string _dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "GamesClub.db");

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

                File.Copy(_dbPath, destPath, overwrite: false);

                // احتفظ بآخر 10 نسخ فقط — احذف الأقدم
                CleanOldBackups(keep: 10);

                if (!silent)
                    MessageBox.Show($"Backup saved:\n{fileName}","Backup Success",MessageBoxButtons.OK,MessageBoxIcon.Information);
                return true;
            }
            catch (Exception ex)
            {
                if (!silent)
                    MessageBox.Show($"Backup failed:\n{ex.Message}","Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

            if (!alreadyBackedUp && File.Exists(_dbPath))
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

            var confirm = MessageBox.Show("This will replace the current database!\nAre you sure?","Confirm Restore",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return false;

            try
            {
                // نسخة احتياطية للحالي قبل الاستعادة
                BackupNow(silent: true);
                File.Copy(dlg.FileName, _dbPath, overwrite: true);

                MessageBox.Show("Database restored successfully!","Restored", MessageBoxButtons.OK,MessageBoxIcon.Information);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Restore failed:\n{ex.Message}","Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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