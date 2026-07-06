using GamesClubShared;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GamesClub_DataAL
{
    public sealed class PlayerStatistics_DA : DbUtilities
    {
        /// <summary>
        /// إنشاء جدول إحصائيات اللاعبين
        /// </summary>
        public void InitPlayerStatisticsDatabase()
        {
            using var conn = OpenConnection();
            using var transaction = conn.BeginTransaction();

            try
            {
                const string sql = @" CREATE TABLE IF NOT EXISTS PlayerStatistics (                                    
                                        PlayerStatisticId   INTEGER PRIMARY KEY AUTOINCREMENT,
                                        PlayerId            INTEGER NOT NULL UNIQUE,   -- FK → Players.Id
                                        TotalSessionsCount  INTEGER DEFAULT 0,
                                        TotalHoursPlayed    INTEGER DEFAULT 0,         -- بالثواني
                                        TotalSpent          REAL DEFAULT 0.0,
                                        TotalDiscountReceived REAL DEFAULT 0.0,
                                        FavoriteGameType    TEXT,
                                        MostUsedTable       INTEGER,
                                        AverageSessionDuration INTEGER,                -- بالثواني
                                        FirstSessionDate    TEXT,
                                        LastSessionDate     TEXT,
                                        DaysSinceLastPlay   INTEGER,
                                        UpdatedAt           TEXT DEFAULT (now),

                                        FOREIGN KEY (PlayerId) REFERENCES Players(Id),

                                    );
                                    CREATE INDEX IF NOT EXISTS idx_playerstats_player ON PlayerStatistics(PlayerId);";

                using var cmd = new SQLiteCommand(sql, conn, transaction);
                cmd.ExecuteNonQuery();

                transaction.Commit();
                clsLogger.Log("✅ PlayerStatistics table initialized successfully");
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                clsLogger.Log($"❌ Error initializing PlayerStatistics table: {ex.Message}");
                throw;
            }
        }



    }
}
