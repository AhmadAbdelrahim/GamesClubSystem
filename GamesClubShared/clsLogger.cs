using Sunny.UI;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace GamesClubShared
{
    public static class clsLogger
    {
        private static readonly string _logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs");

        public static void Log(string message, LogLevel level = LogLevel.Info)
        {
            Directory.CreateDirectory(_logPath);
            var fileName = $"Log_{DateTime.Now:yyyyMMdd}.txt";
            var filePath = Path.Combine(_logPath, fileName);

            var logEntry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [{level}] {message}";
            File.AppendAllText(filePath, logEntry + Environment.NewLine);

            Debug.WriteLine(logEntry);
        }
    }
}
