using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using HOLOD_PP.Database;

namespace HOLOD_PP.Utils
{
    public class BackupScheduler
    {
        private System.Threading.Timer timer;
        private static string backupDirectory = Path.Combine(Application.StartupPath, "Backups");

        public BackupScheduler()
        {
            if (!Directory.Exists(backupDirectory))
            {
                Directory.CreateDirectory(backupDirectory);
            }
        }

        public void StartDailyBackup()
        {
            // Запуск ежедневного резервного копирования в 2:00 ночи
            var now = DateTime.Now;
            var nextRun = now.Date.AddDays(1).AddHours(2);
            if (nextRun <= now)
                nextRun = nextRun.AddDays(1);

            var timeToWait = nextRun - now;
            var callback = new TimerCallback(PerformBackup);
            timer = new System.Threading.Timer(callback, null, timeToWait, TimeSpan.FromDays(1));
        }

        private void PerformBackup(object state)
        {
            try
            {
                var backupFileName = $"HRDatabase_backup_{DateTime.Now:yyyyMMdd_HHmmss}.db";
                var backupPath = Path.Combine(backupDirectory, backupFileName);
                DatabaseHelper.BackupDatabase(backupPath);

                // Удаление старых резервных копий (оставляем последние 30)
                CleanOldBackups();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка резервного копирования: {ex.Message}");
            }
        }

        private void CleanOldBackups()
        {
            try
            {
                var backupFiles = Directory.GetFiles(backupDirectory, "HRDatabase_backup_*.bak");
                if (backupFiles.Length > 30)
                {
                    Array.Sort(backupFiles);
                    for (int i = 0; i < backupFiles.Length - 30; i++)
                    {
                        File.Delete(backupFiles[i]);
                    }
                }
            }
            catch { }
        }

        public void Stop()
        {
            timer?.Dispose();
        }

        public static void PerformManualBackup()
        {
            try
            {
                if (!Directory.Exists(backupDirectory))
                {
                    Directory.CreateDirectory(backupDirectory);
                }

                var backupFileName = $"HRDatabase_backup_{DateTime.Now:yyyyMMdd_HHmmss}.db";
                var backupPath = Path.Combine(backupDirectory, backupFileName);
                DatabaseHelper.BackupDatabase(backupPath);
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка резервного копирования: {ex.Message}");
            }
        }
    }
}
