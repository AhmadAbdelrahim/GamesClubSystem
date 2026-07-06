using GamesClubShared;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GamesClub_DataAL
{
    public sealed class MonthlySummary_DA : DbUtilities
    {
        /// <summary>
        /// إنشاء جدول الملخص الشهري
        /// </summary>
        public void InitMonthlySummaryDatabase()
        {
            using var conn = OpenConnection();
            using var transaction = conn.BeginTransaction();

            try
            {
                const string sql = @" CREATE TABLE IF NOT EXISTS MonthlySummary (                                     
                                        MonthlySummaryId        INTEGER PRIMARY KEY AUTOINCREMENT,
                                        Year                    INTEGER NOT NULL,
                                        Month                   INTEGER NOT NULL,          -- 1-12
                                        SummaryMonth            TEXT NOT NULL UNIQUE,      -- YYYY-MM
                                        TotalSessions           INTEGER DEFAULT 0,
                                        TotalRevenue            REAL DEFAULT 0.0,          -- الإجمالي المحصل
                                        TotalDiscount           REAL DEFAULT 0.0,          -- إجمالي الخصومات
                                        TotalPending            REAL DEFAULT 0.0,          -- مبالغ معلقة الدفع
                                        CashPayments            REAL DEFAULT 0.0,
                                        CardPayments            REAL DEFAULT 0.0,
                                        DigitalPayments         REAL DEFAULT 0.0,
                                        NetProfit               REAL DEFAULT 0.0,          -- بعد الخصومات والمستحقات
                                        GeneratedByUserId       INTEGER,                   -- FK → Users.Id
                                        CreatedAt               TEXT DEFAULT (now),
                                        TopGame                 TEXT,                      -- أكثر لعبة رواجاً
                                        TopPlayer               TEXT,                      -- أكثر لاعب إنفاقاً
                                        AverageSessionDuration  INTEGER,               -- متوسط مدة الجلسة

                                        UNIQUE(Year, Month),                                        

                                        FOREIGN KEY (GeneratedByUserId) REFERENCES Users(Id),                                      
                                        

                                    );
                            
                                CREATE INDEX IF NOT EXISTS idx_summary_year_month ON MonthlySummary(Year, Month)                             
                                CREATE INDEX IF NOT EXISTS idx_summary_month ON MonthlySummary(SummaryMonth);";

                using var cmd = new SQLiteCommand(sql, conn, transaction);
                cmd.ExecuteNonQuery();

                transaction.Commit();
                clsLogger.Log("✅ MonthlySummary table initialized successfully");
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                clsLogger.Log($"❌ Error initializing MonthlySummary table: {ex.Message}");
                throw;
            }
        }







    }
}
                               
