using System;
using System.Diagnostics;
using System.Threading;
using System.Data;
using System.Security.Cryptography;
using System.Text;
using System.Data.SQLite;
using System.Collections.Generic;
using GamesClubShared;

namespace GamesClub_DataAL
{
    public sealed class WaitingQueue_DA : DbUtilities
    {       
        /// <summary>
        /// إنشاء جدول قائمة الانتظار
        /// </summary>
        public void InitWaitingQueueDatabase()
        {
            using var conn = OpenConnection();
            const string sql = @" CREATE TABLE IF NOT EXISTS WaitingQueue (
                                    QueueId             INTEGER PRIMARY KEY AUTOINCREMENT,
                                    PlayerName          TEXT    NOT NULL,
                                    PlayerId            INTEGER,  -- FK to Players.Id (NULL for walk-in)
                                    GameTypeId          INTEGER NOT NULL,  -- FK to GameTypes.Id (preferred game)
                                    TablePref           TEXT    DEFAULT 'Any',  -- 'Any', 'PoolOnly', 'PS2'
                                    Position            INTEGER NOT NULL,
                                    Status              TEXT    DEFAULT 'Waiting',  -- 'Waiting', 'Called', 'Served', 'Cancelled'
                                    EstimatedWaitTime   INTEGER,  -- minutes
                                    NotificationSent    INTEGER DEFAULT 0,
                                    AddedAt             TEXT    NOT NULL DEFAULT (strftime('%Y-%m-%d %H:%M:%S','now','localtime')),
                                    CalledAt            TEXT,
                                    ServedAt            TEXT,
                                    CancelledAt         TEXT,
                                    CancelledReason     TEXT,

                                    FOREIGN KEY (PlayerId) REFERENCES Players(Id),
                                    FOREIGN KEY (GameTypeId) REFERENCES GameTypes(Id)
                                );

                                CREATE INDEX IF NOT EXISTS idx_queue_status ON WaitingQueue(Status);
                                CREATE INDEX IF NOT EXISTS idx_queue_position ON WaitingQueue(Position);
                                CREATE INDEX IF NOT EXISTS idx_queue_date ON WaitingQueue(AddedAt);";

            using var cmd = new SQLiteCommand(sql, conn);
            cmd.ExecuteNonQuery();
        }
        /// <summary>
        /// إضافة لاعب للانتظار (متزامن)
        /// </summary>
        public bool AddToQueue(string playerName, string tablePref = "Any")
        {
            if (string.IsNullOrWhiteSpace(playerName))
                return false;

            try
            {
                using var conn = OpenConnection();
                const string sql = @"
                                    INSERT INTO WaitingQueue (PlayerName, TablePref)
                                    VALUES (@player, @pref)";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@player", playerName.Trim());
                cmd.Parameters.AddWithValue("@pref", tablePref ?? "Any");

                return cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                clsLogger.Log($"❌ Error adding to queue: {ex.Message}");
                return false;
            }
        }
        /// <summary>
        /// إضافة لاعب للانتظار (غير متزامن) ⭐
        /// </summary>
        public async Task<bool> AddToQueueAsync(string playerName, string tablePref = "Any")
        {
            if (string.IsNullOrWhiteSpace(playerName))
                return false;

            try
            {
                using var conn = await OpenConnectionAsync();
                const string sql = @"
                                    INSERT INTO WaitingQueue (PlayerName, TablePref)
                                    VALUES (@player, @pref)";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@player", playerName.Trim());
                cmd.Parameters.AddWithValue("@pref", tablePref ?? "Any");

                return await cmd.ExecuteNonQueryAsync() > 0;
            }
            catch (Exception ex)
            {
                clsLogger.Log($"❌ Error adding to queue: {ex.Message}");
                return false;
            }
        }
        /// <summary>
        /// جلب قائمة الانتظار (متزامن)
        /// </summary>
        public DataTable GetWaitingQueue()
        {
            try
            {
                using var conn = OpenConnection();
                const string sql = @"
                                    SELECT  Id,
                                            PlayerName  AS 'Player',
                                            TablePref   AS 'Preferred Table',
                                            AddedAt     AS 'Waiting Since',
                                            ROUND((julianday('now','localtime') - julianday(AddedAt)) * 1440) AS 'Wait (min)'
                                    FROM    WaitingQueue
                                    WHERE   Status = 'Waiting'
                                    ORDER BY Id";

                var dt = new DataTable();
                using var adapter = new SQLiteDataAdapter(new SQLiteCommand(sql, conn));
                adapter.Fill(dt);
                return dt;
            }
            catch (Exception ex)
            {
                clsLogger.Log($"❌ Error getting waiting queue: {ex.Message}");
                return new DataTable();
            }
        }
        /// <summary>
        /// جلب قائمة الانتظار (غير متزامن) ⭐
        /// </summary>
        public async Task<DataTable> GetWaitingQueueAsync()
        {
            try
            {
                using var conn = await OpenConnectionAsync();
                const string sql = @"
                    SELECT  Id,
                            PlayerName  AS 'Player',
                            TablePref   AS 'Preferred Table',
                            AddedAt     AS 'Waiting Since',
                            ROUND((julianday('now','localtime') - julianday(AddedAt)) * 1440) AS 'Wait (min)'
                    FROM    WaitingQueue
                    WHERE   Status = 'Waiting'
                    ORDER BY Id";

                var dt = new DataTable();
                using var adapter = new SQLiteDataAdapter(new SQLiteCommand(sql, conn));
                adapter.Fill(dt);
                return dt;
            }
            catch (Exception ex)
            {
                clsLogger.Log($"❌ Error getting waiting queue: {ex.Message}");
                return new DataTable();
            }
        }
        /// <summary>
        /// إزالة من قائمة الانتظار (متزامن)
        /// </summary>
        public bool RemoveFromQueue(int id)
        {
            try
            {
                using var conn = OpenConnection();
                const string sql = "UPDATE WaitingQueue SET Status='Done' WHERE Id=@id";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", id);

                return cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                clsLogger.Log($"❌ Error removing from queue: {ex.Message}");
                return false;
            }
        }
        /// <summary>
        /// إزالة من قائمة الانتظار (غير متزامن) ⭐
        /// </summary>
        public async Task<bool> RemoveFromQueueAsync(int id)
        {
            try
            {
                using var conn = await OpenConnectionAsync();
                const string sql = "UPDATE WaitingQueue SET Status='Done' WHERE Id=@id";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", id);

                return await cmd.ExecuteNonQueryAsync() > 0;
            }
            catch (Exception ex)
            {
                clsLogger.Log($"❌ Error removing from queue: {ex.Message}");
                return false;
            }
        }
    }
}
