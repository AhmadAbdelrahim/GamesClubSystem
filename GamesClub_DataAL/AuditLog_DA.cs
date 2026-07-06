using GamesClubShared;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GamesClub_DataAL
{
    public sealed class AuditLog_DA : DbUtilities
    {
        /// <summary>
        /// إنشاء جدول سجل التدقيق
        /// </summary>
        public void InitAuditLogDatabase()
        {
            using var conn = OpenConnection();
            using var transaction = conn.BeginTransaction();

            try
            {
                const string sql = @" CREATE TABLE IF NOT EXISTS AuditLogs (                                     
                    AuditLogId  INTEGER PRIMARY KEY AUTOINCREMENT,
                    UserId      INTEGER NOT NULL,       -- FK → Users.Id
                    Action      TEXT    NOT NULL,       -- ""SessionStart"" | ""SessionEnd"" | ""Discount"" | ""PaymentReceived""
                    Timestamp   TEXT    NOT NULL DEFAULT (strftime('%Y-%m-%d %H:%M:%S','now','localtime')),
                    EntityType  TEXT,              -- ""Session"" | ""Player"" | ""Table""
                    EntityId    INTEGER,
                    OldValue    TEXT,
                    NewValue    TEXT,
                    Reason      TEXT,
                    IPAddress   TEXT,
                    Details     TEXT,

                    FOREIGN KEY (UserId) REFERENCES Users(UserId)
                    );
                     CREATE INDEX IF NOT EXISTS idx_audit_user ON AuditLogs(UserId),
                     CREATE INDEX IF NOT EXISTS idx_audit_date ON AuditLogs(Timestamp),
                     CREATE INDEX IF NOT EXISTS idx_audit_entity ON AuditLogs(EntityType);";
                                      

                using var cmd = new SQLiteCommand(sql, conn, transaction);
                cmd.ExecuteNonQuery();

                transaction.Commit();
                clsLogger.Log("✅ AuditLogs table initialized successfully");
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                clsLogger.Log($"❌ Error initializing AuditLogs table: {ex.Message}");
                throw;
            }
        }
    }
}
