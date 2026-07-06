using GamesClubShared;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GamesClub_DataAL
{
    public sealed class GameTables_DA : DbUtilities
    {
        /// <summary>
        /// إنشاء جدول طاولات الألعاب
        /// </summary>
        public void InitGameTablesDatabase()
        {
            using var conn = OpenConnection();
            using var transaction = conn.BeginTransaction();

            try
            {
                const string sql = @" CREATE TABLE IF NOT EXISTS GameTables (                                     
                                        GameTableId INTEGER PRIMARY KEY AUTOINCREMENT,
                                        TableNumber         INTEGER NOT NULL UNIQUE,   -- رقم الطاولة
                                        GameTypeId          INTEGER NOT NULL,          -- FK → GameTypes.Id
                                        Status              TEXT DEFAULT 'Available',  -- 'Available' | 'Occupied' | 'Maintenance'
                                        HourlyRate          REAL NOT NULL,             -- قد يختلف عن GameType الأساسي
                                        MaintenanceDate     TEXT,                      -- آخر صيانة
                                        IsActive    INTEGER NOT NULL DEFAULT 1,
                                        CreatedAt   TEXT    NOT NULL DEFAULT (strftime('%Y-%m-%d %H:%M:%S','now','localtime')),
                                        UpdatedAt   TEXT    NOT NULL DEFAULT (strftime('%Y-%m-%d %H:%M:%S','now','localtime')),
                                        CreatedBy   INTEGER,  -- FK to Users.Id
                                        UpdatedBy   INTEGER   -- FK to Users.Id

                                      FOREIGN KEY (GameTypeId) REFERENCES GameTypes(Id),
                                    );

                                    CREATE INDEX IF NOT EXISTS idx_tables_status ON GameTables(Status),
                                    CREATE INDEX IF NOT EXISTS idx_tables_type ON GameTables(GameTypeId)                                    
                                    CREATE INDEX IF NOT EXISTS idx_gametables_tablenumber ON GameTables(TableNumber);
                                    CREATE INDEX IF NOT EXISTS idx_gametables_active ON GameTables(IsActive);";

                using var cmd = new SQLiteCommand(sql, conn, transaction);
                cmd.ExecuteNonQuery();

                transaction.Commit();
                clsLogger.Log("✅ GameTables table initialized successfully");
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                clsLogger.Log($"❌ Error initializing GameTables table: {ex.Message}");
                throw;
            }
        }








    }
}
