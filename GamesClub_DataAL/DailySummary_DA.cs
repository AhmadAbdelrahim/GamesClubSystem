using GamesClubShared;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GamesClub_DataAL
{
    public sealed class DailySummary_DA : DbUtilities
    {
        /// <summary>
        /// إنشاء جدول الملخص اليومي
        /// </summary>
        public void InitDailySummaryDatabase()
        {
            using var conn = OpenConnection();
            using var transaction = conn.BeginTransaction();

            try
            {
                const string sql = @" CREATE TABLE IF NOT EXISTS DailySummary (                                     
                                        DailySummaryId      INTEGER PRIMARY KEY AUTOINCREMENT,
                                        SummaryDate         TEXT NOT NULL UNIQUE,      -- YYYY-MM-DD
                                        TotalSessions       INTEGER DEFAULT 0,
                                        TotalRevenue        REAL DEFAULT 0.0,          -- الإجمالي المحصل
                                        TotalDiscount       REAL DEFAULT 0.0,          -- إجمالي الخصومات
                                        TotalPending        REAL DEFAULT 0.0,          -- مبالغ معلقة الدفع
                                        CashPayments        REAL DEFAULT 0.0,
                                        CardPayments        REAL DEFAULT 0.0,
                                        DigitalPayments     REAL DEFAULT 0.0,
                                        NetProfit           REAL DEFAULT 0.0,          -- بعد الخصومات والمستحقات
                                        GeneratedByUserId   INTEGER,                   -- FK → Users.Id
                                        GeneratedAt         TEXT DEFAULT (now),

                                        FOREIGN KEY (GeneratedByUserId) REFERENCES Users(Id),                                        

                                    );                    
                             
                                    CREATE INDEX IF NOT EXISTS idx_summary_date ON DailySummary(SummaryDate);";

                using var cmd = new SQLiteCommand(sql, conn, transaction);
                cmd.ExecuteNonQuery();

                transaction.Commit();
                clsLogger.Log("✅ DailySummary table initialized successfully");
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                clsLogger.Log($"❌ Error initializing DailySummary table: {ex.Message}");
                throw;
            }
        }



    }
}
