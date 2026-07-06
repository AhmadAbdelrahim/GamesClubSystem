using GamesClubShared;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GamesClub_DataAL
{
    public sealed class Payments_DA : DbUtilities
    {
        /// <summary>
        /// إنشاء جدول المدفوعات
        /// </summary>
        public void InitPaymentsDatabase()
        {
            using var conn = OpenConnection();
            using var transaction = conn.BeginTransaction();

            try
            {
                const string sql = @" CREATE TABLE IF NOT EXISTS Payments (                                     
                                        PaymentId       INTEGER PRIMARY KEY AUTOINCREMENT,
                                        PaidByUserId    INTEGER NOT NULL,  -- FK to Users.Id
                                        SessionId       INTEGER NOT NULL UNIQUE,   -- FK → Sessions.Id
                                        TransactionRef  TEXT UNIQUE,               -- رقم المعاملة (بطاقة/Digital)
                                        ReceiptNumber   TEXT UNIQUE,               -- رقم الإيصال المطبوع
                                        Amount          REAL NOT NULL,             -- المبلغ المدفوع
                                        PaymentDate     TEXT    NOT NULL DEFAULT (strftime('%Y-%m-%d %H:%M:%S','now','localtime')),
                                        PaymentMethod   TEXT  NOT NULL,  -- 'Cash' | 'Card' | 'Online'
                                        Status          TEXT    NOT NULL DEFAULT 'Pending',  -- 'Pending' | 'Completed' | 'Failed'
                                        CreatedAt       TEXT    NOT NULL DEFAULT (strftime('%Y-%m-%d %H:%M:%S','now','localtime')),
                                        UpdatedAt       TEXT    NOT NULL DEFAULT (strftime('%Y-%m-%d %H:%M:%S','now','localtime')),
                                        CreatedBy       INTEGER,  -- FK to Users.Id
                                        UpdatedBy       INTEGER,  -- FK to Users.Id
                                        Notes           TEXT,

                                        FOREIGN KEY (SessionId) REFERENCES Sessions(Id),
                                        FOREIGN KEY (PaidByUserId) REFERENCES Users(Id),                                       
                                    );                    

                                    CREATE INDEX IF NOT EXISTS idx_payments_method ON Payments(PaymentMethod);
                                    CREATE INDEX IF NOT EXISTS idx_payments_userid ON Payments(UserId);
                                    CREATE INDEX IF NOT EXISTS idx_payments_status ON Payments(Status);
                                    CREATE INDEX IF NOT EXISTS idx_payments_paymentdate ON Payments(PaymentDate);";

                using var cmd = new SQLiteCommand(sql, conn, transaction);
                cmd.ExecuteNonQuery();

                transaction.Commit();
                clsLogger.Log("✅ Payments table initialized successfully");
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                clsLogger.Log($"❌ Error initializing payments table: {ex.Message}");
                throw;
            }
        }
    }
}
