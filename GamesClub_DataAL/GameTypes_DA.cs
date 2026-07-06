using GamesClubShared;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GamesClub_DataAL
{
    public sealed class GameTypes_DA : DbUtilities
    {
        /// <summary>
        /// إنشاء جدول أنواع الألعاب
        /// </summary>
        public void InitGameTypesDatabase()
        {
            using var conn = OpenConnection();
            using var transaction = conn.BeginTransaction();

            try
            {
                const string sql = @" CREATE TABLE IF NOT EXISTS GameTypes (
                                        GameTypeId    INTEGER PRIMARY KEY AUTOINCREMENT,
                                        TypeName      TEXT NOT NULL UNIQUE,      -- ""Pool"" | ""PS2"" | ""PS4"" | ""Arcade""
                                        Description   TEXT,
                                        HourlyRate    REAL NOT NULL,             -- السعر الأساسي بالساعة
                                        IsActive      INTEGER DEFAULT 1,
                                        CreatedAt     TEXT DEFAULT (now),
                                        UpdatedAt     TEXT DEFAULT (now)
                                        );
                                        CREATE INDEX idx_gametypes_name ON GameTypes(TypeName);";

                using var cmd = new SQLiteCommand(sql, conn, transaction);
                cmd.ExecuteNonQuery();

                transaction.Commit();
                clsLogger.Log("✅ GameTypes table initialized successfully");
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                clsLogger.Log($"❌ Error initializing GameTypes table: {ex.Message}");
                throw;
            }
        }






    }
}
