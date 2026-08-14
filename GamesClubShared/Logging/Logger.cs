using GamesClubShared.Enums;
using Sunny.UI;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace GamesClubShared.Logging
{
    public static class Logger
    {
        private static readonly string _logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs");

        public static void Log(string message, enLogLevel level = enLogLevel.Info)
        {
            Directory.CreateDirectory(_logPath);
            var fileName = $"Log_{DateTime.Now:yyyyMMdd}.txt";
            var filePath = Path.Combine(_logPath, fileName);

            var logEntry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [{level}] {message}";
            File.AppendAllText(filePath, logEntry + Environment.NewLine);

            Debug.WriteLine(logEntry);
        }

        public static void Log(Exception ex)
        {
            Log(ex, null);
        }

        public static void Log(Exception ex, string? message)
        {
            var text = new StringBuilder();

            if (!string.IsNullOrWhiteSpace(message))
                text.AppendLine(message);

            text.AppendLine($"Exception : {ex.GetType().Name}");
            text.AppendLine($"Message   : {ex.Message}");
            text.AppendLine($"Source    : {ex.Source}");
            text.AppendLine($"Target    : {ex.TargetSite}");
            text.AppendLine("StackTrace:");
            text.AppendLine(ex.StackTrace);

            Log(text.ToString(), enLogLevel.Error);
        }

    }
}
