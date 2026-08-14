using System.Data;
using System.Globalization;
using System.Runtime.Versioning;
using Timer = System.Windows.Forms.Timer;
using GamesClubShared.Utilities;
using GamesClubShared.Interfaces.Services;

namespace GamesClub.Services
{
    /// <summary>
    /// يعرض MessageBox للطباعة ويستخدم PrintPreview (UI)
    /// </summary>
    public sealed class ReceiptManager : IReceiptPrinter
    {
        public void PrintReceipt(string stationId, int seconds, decimal hourlyRate,
                                 decimal totalFees, string playerName, string gameType,
                                 DateTime sessionEndTime)
        {
            // 1. بناء جدول البيانات
            var table = BuildReceiptTable(stationId, seconds, hourlyRate, totalFees,
                                          playerName, gameType, sessionEndTime);

            // 2. سؤال المستخدم عن الطباعة
            if (!AskForPrinting(stationId, playerName, totalFees))
                return;

            // 3. الطباعة
            Print(table, stationId);
        }

        private DataTable BuildReceiptTable(string stationId, int seconds, decimal hourlyRate,
                                            decimal totalFees, string playerName, string gameType,
                                            DateTime sessionEndTime)
        {
            var table = new DataTable();
            table.Columns.Add("Station");
            table.Columns.Add("Player");
            table.Columns.Add("Game");
            table.Columns.Add("Duration");
            table.Columns.Add("Rate/h");
            table.Columns.Add("Total");
            table.Columns.Add("Date");

            table.Rows.Add(
                stationId,
                playerName,
                gameType,
                TimeSpan.FromSeconds(seconds).ToString(@"hh\:mm\:ss"),
                hourlyRate.ToString("F2"),
                totalFees.ToString("F2"),
                sessionEndTime.ToString("dd/MM/yyyy HH:mm")
            );

            return table;
        }

        private bool AskForPrinting(string stationId, string playerName, decimal totalFees)
        {
            return MessageBox.Show(
                $"انتهت الجلسة على {stationId}\n" +
                $"اللاعب : {playerName}\n" +
                $"الإجمالي : {totalFees:F2} جنيه\n\n" +
                "هل تريد طباعة الإيصال؟",
                "انتهاء الجلسة",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Information) == DialogResult.Yes;
        }
     
        private void Print(DataTable table, string stationId)
        {
            using var printer = new GenericPrinter(table, $"Receipt - {stationId}")
            {
                HeaderBackColor = Color.DarkGreen,
                ShowPageNumbers = false
            };
            printer.PrintWithPreview();
        }       
    }
}