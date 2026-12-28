using GamesClub_DataAL.Core;
using GamesClubShared.Interfaces.Repositories;
using GamesClubShared.Logging;
using GamesClubShared.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.SQLite;
using System.Threading;
using System.Threading.Tasks;

namespace GamesClub_DataAL.Repositories
{
    public sealed class WaitingQueue_DA : DbUtilities, IWaitingQueueRepository
    {
        // ─── INIT ───
        public void InitWaitingQueueDatabase()
        {
            using var conn = OpenConnection();
            const string sql = @"
                CREATE TABLE IF NOT EXISTS WaitingQueue (
                    QueueId             INTEGER PRIMARY KEY AUTOINCREMENT,
                    PlayerName          TEXT NOT NULL,
                    PlayerId            INTEGER,
                    GameTypeId          INTEGER NOT NULL,
                    TablePref           TEXT DEFAULT 'Any',
                    Position            INTEGER NOT NULL,
                    Status              TEXT DEFAULT 'Waiting',
                    EstimatedWaitTime   INTEGER,
                    NotificationSent    INTEGER DEFAULT 0,
                    AddedAt             TEXT NOT NULL DEFAULT (strftime('%Y-%m-%d %H:%M:%S','now','localtime')),
                    CalledAt            TEXT,
                    ServedAt            TEXT,
                    CancelledAt         TEXT,
                    CancelledReason     TEXT,
                    FOREIGN KEY (PlayerId) REFERENCES Players(PlayerId),
                    FOREIGN KEY (GameTypeId) REFERENCES GameTypes(Id)
                );
                CREATE INDEX IF NOT EXISTS idx_queue_status ON WaitingQueue(Status);
                CREATE INDEX IF NOT EXISTS idx_queue_position ON WaitingQueue(Position);
                CREATE INDEX IF NOT EXISTS idx_queue_date ON WaitingQueue(AddedAt);";

            using var cmd = new SQLiteCommand(sql, conn);
            cmd.ExecuteNonQuery();
        }

        // ─── READ (Sync) ───
        public WaitingQueueModel? GetQueueItemById(int queueId)
        {
            try
            {
                using var conn = OpenConnection();
                const string sql = @"
                    SELECT QueueId, PlayerName, PlayerId, GameTypeId, TablePref, Position,
                           Status, EstimatedWaitTime, NotificationSent, AddedAt,
                           CalledAt, ServedAt, CancelledAt, CancelledReason
                    FROM WaitingQueue
                    WHERE QueueId = @queueId
                    LIMIT 1";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@queueId", queueId);
                using var reader = cmd.ExecuteReader();
                return reader.Read() ? MapQueueItem(reader) : null;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetQueueItemById({queueId}): {ex.Message}");
                return null;
            }
        }

        public DataTable GetWaitingQueue()
        {
            try
            {
                var dt = new DataTable();
                using var conn = OpenConnection();
                const string sql = @"
                    SELECT QueueId, PlayerName, TablePref, Position, AddedAt,
                           Status,
                           ROUND((julianday('now','localtime') - julianday(AddedAt)) * 1440) AS WaitMinutes
                    FROM WaitingQueue
                    WHERE Status = 'Waiting'
                    ORDER BY Position";
                using var adapter = new SQLiteDataAdapter(new SQLiteCommand(sql, conn));
                adapter.Fill(dt);
                return dt;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetWaitingQueue:{ex.Message}");
                return new DataTable();
            }
        }

        public DataTable GetAllQueueItems()
        {
            try
            {
                var dt = new DataTable();
                using var conn = OpenConnection();
                const string sql = @"
                    SELECT QueueId, PlayerName, TablePref, Position, Status, AddedAt,
                           CalledAt, ServedAt, CancelledAt
                    FROM WaitingQueue
                    ORDER BY Position";
                using var adapter = new SQLiteDataAdapter(new SQLiteCommand(sql, conn));
                adapter.Fill(dt);
                return dt;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetAllQueueItems:{ex.Message}");
                return new DataTable();
            }
        }

        // ★ ★ ★ الدالة الجديدة التي تستخدم MapQueueItem ★ ★ ★
        public List<WaitingQueueModel> GetAllQueueItemsAsModels()
        {
            var list = new List<WaitingQueueModel>();
            try
            {
                using var conn = OpenConnection();
                const string sql = @"
                    SELECT QueueId, PlayerName, PlayerId, GameTypeId, TablePref, Position,
                           Status, EstimatedWaitTime, NotificationSent, AddedAt,
                           CalledAt, ServedAt, CancelledAt, CancelledReason
                    FROM WaitingQueue
                    ORDER BY Position";
                using var cmd = new SQLiteCommand(sql, conn);
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(MapQueueItem(reader));
                }
                return list;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetAllQueueItemsAsModels:{ex.Message}");
                return list;
            }
        }

        public int GetCurrentQueuePosition(string playerName)
        {
            if (string.IsNullOrWhiteSpace(playerName)) return -1;
            try
            {
                using var conn = OpenConnection();
                const string sql = "SELECT Position FROM WaitingQueue WHERE PlayerName = @name AND Status = 'Waiting' ORDER BY Position LIMIT 1";
                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@name", playerName.Trim());
                var result = cmd.ExecuteScalar();
                return result != null ? Convert.ToInt32(result) : -1;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetCurrentQueuePosition:{ex.Message}");
                return -1;
            }
        }

        public bool IsPlayerInQueue(string playerName)
        {
            if (string.IsNullOrWhiteSpace(playerName)) return false;
            try
            {
                using var conn = OpenConnection();
                const string sql = "SELECT 1 FROM WaitingQueue WHERE PlayerName = @name AND Status = 'Waiting' LIMIT 1";
                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@name", playerName.Trim());
                return cmd.ExecuteScalar() != null;
            }
            catch { return false; }
        }

        public int GetQueueCount()
        {
            try
            {
                using var conn = OpenConnection();
                const string sql = "SELECT COUNT(*) FROM WaitingQueue WHERE Status = 'Waiting'";
                using var cmd = new SQLiteCommand(sql, conn);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetQueueCount: {ex.Message}");
                return 0;
            }
        }

        // ─── READ (Async) ───
        public async Task<WaitingQueueModel?> GetQueueItemByIdAsync(int queueId, CancellationToken ct = default)
        {
            try
            {
                using var conn = await OpenConnectionAsync(ct);
                const string sql = @"
                    SELECT QueueId, PlayerName, PlayerId, GameTypeId, TablePref, Position,
                           Status, EstimatedWaitTime, NotificationSent, AddedAt,
                           CalledAt, ServedAt, CancelledAt, CancelledReason
                    FROM WaitingQueue
                    WHERE QueueId = @queueId
                    LIMIT 1";
                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@queueId", queueId);
                using var reader = await cmd.ExecuteReaderAsync(ct);
                return reader.Read() ? MapQueueItem(reader) : null;
            }
            catch (OperationCanceledException) { return null; }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetQueueItemByIdAsync:{ex.Message}");
                return null;
            }
        }

        public async Task<DataTable> GetWaitingQueueAsync(CancellationToken ct = default)
        {
            try
            {
                var dt = new DataTable();
                using var conn = await OpenConnectionAsync(ct);
                const string sql = @"
                    SELECT QueueId, PlayerName, TablePref, Position, AddedAt,
                           Status,
                           ROUND((julianday('now','localtime') - julianday(AddedAt)) * 1440) AS WaitMinutes
                    FROM WaitingQueue
                    WHERE Status = 'Waiting'
                    ORDER BY Position";
                using var cmd = new SQLiteCommand(sql, conn);
                using var reader = await cmd.ExecuteReaderAsync(ct);
                dt.Load(reader);
                return dt;
            }
            catch (OperationCanceledException) { return new DataTable(); }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetWaitingQueueAsync:{ex.Message}");
                return new DataTable();
            }
        }

        public async Task<DataTable> GetAllQueueItemsAsync(CancellationToken ct = default)
        {
            try
            {
                var dt = new DataTable();
                using var conn = await OpenConnectionAsync(ct);
                const string sql = @"
                    SELECT QueueId, PlayerName, TablePref, Position, Status, AddedAt,
                           CalledAt, ServedAt, CancelledAt
                    FROM WaitingQueue
                    ORDER BY Position";
                using var cmd = new SQLiteCommand(sql, conn);
                using var reader = await cmd.ExecuteReaderAsync(ct);
                dt.Load(reader);
                return dt;
            }
            catch (OperationCanceledException) { return new DataTable(); }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetAllQueueItemsAsync:{ex.Message}");
                return new DataTable();
            }
        }

        public async Task<List<WaitingQueueModel>> GetAllQueueItemsAsModelsAsync(CancellationToken ct = default)
        {
            var list = new List<WaitingQueueModel>();
            try
            {
                using var conn = await OpenConnectionAsync(ct);
                const string sql = @"
                    SELECT QueueId, PlayerName, PlayerId, GameTypeId, TablePref, Position,
                           Status, EstimatedWaitTime, NotificationSent, AddedAt,
                           CalledAt, ServedAt, CancelledAt, CancelledReason
                    FROM WaitingQueue
                    ORDER BY Position";
                using var cmd = new SQLiteCommand(sql, conn);
                using var reader = await cmd.ExecuteReaderAsync(ct);
                while (await reader.ReadAsync(ct))
                {
                    list.Add(MapQueueItem(reader));
                }
                return list;
            }
            catch (OperationCanceledException) { return list; }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetAllQueueItemsAsModelsAsync:{ex.Message}");
                return list;
            }
        }

        public async Task<int> GetCurrentQueuePositionAsync(string playerName, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(playerName)) return -1;
            try
            {
                using var conn = await OpenConnectionAsync(ct);
                const string sql = "SELECT Position FROM WaitingQueue WHERE PlayerName = @name AND Status = 'Waiting' ORDER BY Position LIMIT 1";
                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@name", playerName.Trim());
                var result = await cmd.ExecuteScalarAsync(ct);
                return result != null ? Convert.ToInt32(result) : -1;
            }
            catch { return -1; }
        }

        public async Task<bool> IsPlayerInQueueAsync(string playerName, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(playerName)) return false;
            try
            {
                using var conn = await OpenConnectionAsync(ct);
                const string sql = "SELECT 1 FROM WaitingQueue WHERE PlayerName = @name AND Status = 'Waiting' LIMIT 1";
                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@name", playerName.Trim());
                return await cmd.ExecuteScalarAsync(ct) != null;
            }
            catch { return false; }
        }

        public async Task<int> GetQueueCountAsync(CancellationToken ct = default)
        {
            try
            {
                using var conn = await OpenConnectionAsync(ct);
                const string sql = "SELECT COUNT(*) FROM WaitingQueue WHERE Status = 'Waiting'";
                using var cmd = new SQLiteCommand(sql, conn);
                var result = await cmd.ExecuteScalarAsync(ct);
                return result != null ? Convert.ToInt32(result) : 0;
            }
            catch (OperationCanceledException) { return 0; }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetQueueCountAsync: {ex.Message}");
                return 0;
            }
        }

        // ─── WRITE (Sync) ───

        // ★ ★ ★ الدالة الأساسية الجديدة (تستخدم BindQueueItem) ★ ★ ★
        public int AddQueueItem(WaitingQueueModel item)
        {
            if (item == null || string.IsNullOrWhiteSpace(item.PlayerName)) return -1;
            try
            {
                using var conn = OpenConnection();
                using var transaction = conn.BeginTransaction();
                try
                {
                    // حساب الموضع الجديد
                    const string posSql = "SELECT COALESCE(MAX(Position), 0) + 1 FROM WaitingQueue";
                    int newPosition = 1;
                    using (var posCmd = new SQLiteCommand(posSql, conn, transaction))
                    {
                        var result = posCmd.ExecuteScalar();
                        if (result != null) newPosition = Convert.ToInt32(result);
                    }

                    const string insertSql = @"
                        INSERT INTO WaitingQueue
                            (PlayerName, PlayerId, GameTypeId, TablePref, Position,
                             Status, EstimatedWaitTime, NotificationSent, Notes)
                        VALUES
                            (@name, @playerId, @gameTypeId, @pref, @position,
                             @status, @waitTime, @notifSent, @notes);
                        SELECT last_insert_rowid();";

                    using var cmd = new SQLiteCommand(insertSql, conn, transaction);
                    // ★ نستخدم BindQueueItem هنا ★
                    BindQueueItem(cmd, item);
                    cmd.Parameters.AddWithValue("@position", newPosition);

                    var resultId = cmd.ExecuteScalar();
                    transaction.Commit();
                    return (resultId != null && int.TryParse(resultId.ToString(), out int newId)) ? newId : -1;
                }
                catch { transaction.Rollback(); throw; }
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ AddQueueItem: {ex.Message}");
                return -1;
            }
        }

        // دالة التوافق القديمة (تستخدم الدالة الجديدة)
        public int AddToQueue(string playerName, string tablePref = "Any", int? playerId = null, int gameTypeId = 1)
        {
            var item = new WaitingQueueModel
            {
                PlayerName = playerName,
                PlayerId = playerId,
                GameTypeId = gameTypeId,
                TablePref = tablePref,
                Status = "Waiting",
                NotificationSent = false
            };
            return AddQueueItem(item);
        }

        public bool RemoveFromQueue(int queueId)
        {
            try
            {
                using var conn = OpenConnection();
                const string sql = "UPDATE WaitingQueue SET Status = 'Served', ServedAt = strftime('%Y-%m-%d %H:%M:%S','now','localtime') WHERE QueueId = @queueId";
                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@queueId", queueId);
                return cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ RemoveFromQueue:{ex.Message}");
                return false;
            }
        }

        public bool UpdateQueueItem(WaitingQueueModel item)
        {
            if (item == null || item.QueueId <= 0) return false;
            try
            {
                using var conn = OpenConnection();
                const string sql = @"
                    UPDATE WaitingQueue SET
                        PlayerName = @name,
                        PlayerId = @playerId,
                        GameTypeId = @gameTypeId,
                        TablePref = @pref,
                        Position = @position,
                        Status = @status,
                        EstimatedWaitTime = @waitTime,
                        NotificationSent = @notifSent,
                        CalledAt = @calledAt,
                        ServedAt = @servedAt,
                        CancelledAt = @cancelledAt,
                        CancelledReason = @cancelReason
                    WHERE QueueId = @queueId";
                using var cmd = new SQLiteCommand(sql, conn);
                // ★ نستخدم BindQueueItem هنا ★
                BindQueueItem(cmd, item);
                cmd.Parameters.AddWithValue("@queueId", item.QueueId);
                return cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ UpdateQueueItem:{ex.Message}");
                return false;
            }
        }

        public bool UpdateQueueStatus(int queueId, string newStatus)
        {
            try
            {
                using var conn = OpenConnection();
                string sql;
                switch (newStatus)
                {
                    case "Called":
                        sql = "UPDATE WaitingQueue SET Status = @status, CalledAt = strftime('%Y-%m-%d %H:%M:%S','now','localtime') WHERE QueueId = @queueId";
                        break;
                    case "Served":
                        sql = "UPDATE WaitingQueue SET Status = @status, ServedAt = strftime('%Y-%m-%d %H:%M:%S','now','localtime') WHERE QueueId = @queueId";
                        break;
                    case "Cancelled":
                        sql = "UPDATE WaitingQueue SET Status = @status, CancelledAt = strftime('%Y-%m-%d %H:%M:%S','now','localtime') WHERE QueueId = @queueId";
                        break;
                    default:
                        sql = "UPDATE WaitingQueue SET Status = @status WHERE QueueId = @queueId";
                        break;
                }
                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@status", newStatus);
                cmd.Parameters.AddWithValue("@queueId", queueId);
                return cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ UpdateQueueStatus({queueId}, {newStatus}): {ex.Message}");
                return false;
            }
        }

        public bool UpdateQueueStatusWithReason(int queueId, string newStatus, string reason)
        {
            try
            {
                using var conn = OpenConnection();
                if (newStatus == "Cancelled")
                {
                    const string sql = "UPDATE WaitingQueue SET Status = @status, CancelledAt = strftime('%Y-%m-%d %H:%M:%S','now','localtime'), CancelledReason = @reason WHERE QueueId = @queueId";
                    using var cmd = new SQLiteCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@status", newStatus);
                    cmd.Parameters.AddWithValue("@reason", reason ?? "");
                    cmd.Parameters.AddWithValue("@queueId", queueId);
                    return cmd.ExecuteNonQuery() > 0;
                }
                return UpdateQueueStatus(queueId, newStatus);
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ UpdateQueueStatusWithReason({queueId}): {ex.Message}");
                return false;
            }
        }

        public bool UpdateQueuePosition(int queueId, int newPosition)
        {
            try
            {
                using var conn = OpenConnection();
                const string sql = "UPDATE WaitingQueue SET Position = @pos WHERE QueueId = @queueId";
                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@pos", newPosition);
                cmd.Parameters.AddWithValue("@queueId", queueId);
                return cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ UpdateQueuePosition:{ex.Message}");
                return false;
            }
        }

        // ─── WRITE (Async) ───

        public async Task<int> AddQueueItemAsync(WaitingQueueModel item, CancellationToken ct = default)
        {
            if (item == null || string.IsNullOrWhiteSpace(item.PlayerName)) return -1;
            try
            {
                using var conn = await OpenConnectionAsync(ct);
                using var transaction = conn.BeginTransaction();
                try
                {
                    const string posSql = "SELECT COALESCE(MAX(Position), 0) + 1 FROM WaitingQueue";
                    int newPosition = 1;
                    using (var posCmd = new SQLiteCommand(posSql, conn, transaction))
                    {
                        var result = await posCmd.ExecuteScalarAsync(ct);
                        if (result != null) newPosition = Convert.ToInt32(result);
                    }

                    const string insertSql = @"
                        INSERT INTO WaitingQueue
                            (PlayerName, PlayerId, GameTypeId, TablePref, Position,
                             Status, EstimatedWaitTime, NotificationSent, Notes)
                        VALUES
                            (@name, @playerId, @gameTypeId, @pref, @position,
                             @status, @waitTime, @notifSent, @notes);
                        SELECT last_insert_rowid();";

                    using var cmd = new SQLiteCommand(insertSql, conn, transaction);
                    BindQueueItem(cmd, item);
                    cmd.Parameters.AddWithValue("@position", newPosition);

                    var resultId = await cmd.ExecuteScalarAsync(ct);
                    transaction.Commit();
                    return (resultId != null && int.TryParse(resultId.ToString(), out int newId)) ? newId : -1;
                }
                catch { transaction.Rollback(); throw; }
            }
            catch (OperationCanceledException) { return -1; }
            catch (Exception ex)
            {
                Logger.Log($"❌ AddQueueItemAsync:{ex.Message}");
                return -1;
            }
        }

        public async Task<int> AddToQueueAsync(string playerName, string tablePref = "Any", int? playerId = null, int gameTypeId = 1, CancellationToken ct = default)
        {
            var item = new WaitingQueueModel
            {
                PlayerName = playerName,
                PlayerId = playerId,
                GameTypeId = gameTypeId,
                TablePref = tablePref,
                Status = "Waiting",
                NotificationSent = false
            };
            return await AddQueueItemAsync(item, ct);
        }

        public async Task<bool> RemoveFromQueueAsync(int queueId, CancellationToken ct = default)
        {
            try
            {
                using var conn = await OpenConnectionAsync(ct);
                const string sql = "UPDATE WaitingQueue SET Status = 'Served', ServedAt = strftime('%Y-%m-%d %H:%M:%S','now','localtime') WHERE QueueId = @queueId";
                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@queueId", queueId);
                return await cmd.ExecuteNonQueryAsync(ct) > 0;
            }
            catch (OperationCanceledException) { return false; }
            catch (Exception ex)
            {
                Logger.Log($"❌ RemoveFromQueueAsync:{ex.Message}");
                return false;
            }
        }

        public async Task<bool> UpdateQueueItemAsync(WaitingQueueModel item, CancellationToken ct = default)
        {
            if (item == null || item.QueueId <= 0) return false;
            try
            {
                using var conn = await OpenConnectionAsync(ct);
                const string sql = @"
                    UPDATE WaitingQueue SET
                        PlayerName = @name,
                        PlayerId = @playerId,
                        GameTypeId = @gameTypeId,
                        TablePref = @pref,
                        Position = @position,
                        Status = @status,
                        EstimatedWaitTime = @waitTime,
                        NotificationSent = @notifSent,
                        CalledAt = @calledAt,
                        ServedAt = @servedAt,
                        CancelledAt = @cancelledAt,
                        CancelledReason = @cancelReason
                    WHERE QueueId = @queueId";
                using var cmd = new SQLiteCommand(sql, conn);
                BindQueueItem(cmd, item);
                cmd.Parameters.AddWithValue("@queueId", item.QueueId);
                return await cmd.ExecuteNonQueryAsync(ct) > 0;
            }
            catch (OperationCanceledException) { return false; }
            catch (Exception ex)
            {
                Logger.Log($"❌ UpdateQueueItemAsync:{ex.Message}");
                return false;
            }
        }

        public async Task<bool> UpdateQueueStatusAsync(int queueId, string newStatus, CancellationToken ct = default)
        {
            try
            {
                using var conn = await OpenConnectionAsync(ct);
                string sql;
                switch (newStatus)
                {
                    case "Called":
                        sql = "UPDATE WaitingQueue SET Status = @status, CalledAt = strftime('%Y-%m-%d %H:%M:%S','now','localtime') WHERE QueueId = @queueId";
                        break;
                    case "Served":
                        sql = "UPDATE WaitingQueue SET Status = @status, ServedAt = strftime('%Y-%m-%d %H:%M:%S','now','localtime') WHERE QueueId = @queueId";
                        break;
                    case "Cancelled":
                        sql = "UPDATE WaitingQueue SET Status = @status, CancelledAt = strftime('%Y-%m-%d %H:%M:%S','now','localtime') WHERE QueueId = @queueId";
                        break;
                    default:
                        sql = "UPDATE WaitingQueue SET Status = @status WHERE QueueId = @queueId";
                        break;
                }
                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@status", newStatus);
                cmd.Parameters.AddWithValue("@queueId", queueId);
                return await cmd.ExecuteNonQueryAsync(ct) > 0;
            }
            catch (OperationCanceledException) { return false; }
            catch (Exception ex)
            {
                Logger.Log($"❌ UpdateQueueStatusAsync({queueId}, {newStatus}): {ex.Message}");
                return false;
            }
        }

        public async Task<bool> UpdateQueueStatusWithReasonAsync(int queueId, string newStatus, string reason, CancellationToken ct = default)
        {
            try
            {
                using var conn = await OpenConnectionAsync(ct);
                if (newStatus == "Cancelled")
                {
                    const string sql = "UPDATE WaitingQueue SET Status = @status, CancelledAt = strftime('%Y-%m-%d %H:%M:%S','now','localtime'), CancelledReason = @reason WHERE QueueId = @queueId";
                    using var cmd = new SQLiteCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@status", newStatus);
                    cmd.Parameters.AddWithValue("@reason", reason ?? "");
                    cmd.Parameters.AddWithValue("@queueId", queueId);
                    return await cmd.ExecuteNonQueryAsync(ct) > 0;
                }
                return await UpdateQueueStatusAsync(queueId, newStatus, ct);
            }
            catch (OperationCanceledException) { return false; }
            catch (Exception ex)
            {
                Logger.Log($"❌ UpdateQueueStatusWithReasonAsync({queueId}): {ex.Message}");
                return false;
            }
        }

        public async Task<bool> UpdateQueuePositionAsync(int queueId, int newPosition, CancellationToken ct = default)
        {
            try
            {
                using var conn = await OpenConnectionAsync(ct);
                const string sql = "UPDATE WaitingQueue SET Position = @pos WHERE QueueId = @queueId";
                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@pos", newPosition);
                cmd.Parameters.AddWithValue("@queueId", queueId);
                return await cmd.ExecuteNonQueryAsync(ct) > 0;
            }
            catch (OperationCanceledException) { return false; }
            catch (Exception ex)
            {
                Logger.Log($"❌ UpdateQueuePositionAsync:{ex.Message}");
                return false;
            }
        }

        // ─── PRIVATE HELPERS (نفس نمط USERS_DA) ───

        private static WaitingQueueModel MapQueueItem(DbDataReader r) => new()
        {
            QueueId = r.GetInt32(r.GetOrdinal("QueueId")),
            PlayerName = r.GetString(r.GetOrdinal("PlayerName")),
            PlayerId = r.IsDBNull(r.GetOrdinal("PlayerId")) ? null : r.GetInt32(r.GetOrdinal("PlayerId")),
            GameTypeId = r.GetInt32(r.GetOrdinal("GameTypeId")),
            TablePref = r.IsDBNull(r.GetOrdinal("TablePref")) ? "Any" : r.GetString(r.GetOrdinal("TablePref")),
            Position = r.GetInt32(r.GetOrdinal("Position")),
            Status = r.GetString(r.GetOrdinal("Status")),
            EstimatedWaitTime = r.IsDBNull(r.GetOrdinal("EstimatedWaitTime")) ? null : r.GetInt32(r.GetOrdinal("EstimatedWaitTime")),
            NotificationSent = r.GetBoolean(r.GetOrdinal("NotificationSent")),
            AddedAt = DateTime.Parse(r.GetString(r.GetOrdinal("AddedAt"))),
            CalledAt = r.IsDBNull(r.GetOrdinal("CalledAt")) ? null : DateTime.Parse(r.GetString(r.GetOrdinal("CalledAt"))),
            ServedAt = r.IsDBNull(r.GetOrdinal("ServedAt")) ? null : DateTime.Parse(r.GetString(r.GetOrdinal("ServedAt"))),
            CancelledAt = r.IsDBNull(r.GetOrdinal("CancelledAt")) ? null : DateTime.Parse(r.GetString(r.GetOrdinal("CancelledAt"))),
            CancelledReason = r.IsDBNull(r.GetOrdinal("CancelledReason")) ? null : r.GetString(r.GetOrdinal("CancelledReason"))
        };

        private static void BindQueueItem(SQLiteCommand cmd, WaitingQueueModel item)
        {
            cmd.Parameters.AddWithValue("@name", item.PlayerName.Trim());
            cmd.Parameters.AddWithValue("@playerId", (object?)item.PlayerId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@gameTypeId", item.GameTypeId);
            cmd.Parameters.AddWithValue("@pref", item.TablePref ?? "Any");
            cmd.Parameters.AddWithValue("@status", item.Status ?? "Waiting");
            cmd.Parameters.AddWithValue("@waitTime", (object?)item.EstimatedWaitTime ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@notifSent", item.NotificationSent ? 1 : 0);
            cmd.Parameters.AddWithValue("@calledAt", (object?)item.CalledAt?.ToString("yyyy-MM-dd HH:mm:ss") ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@servedAt", (object?)item.ServedAt?.ToString("yyyy-MM-dd HH:mm:ss") ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@cancelledAt", (object?)item.CancelledAt?.ToString("yyyy-MM-dd HH:mm:ss") ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@cancelReason", (object?)item.CancelledReason ?? DBNull.Value);
        }
    }
}