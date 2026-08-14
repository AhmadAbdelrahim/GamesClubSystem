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
    public sealed class AuditLog_DA : DbUtilities, IAuditLogRepository
    {
        // ─── INIT ───
        public void InitAuditLogDatabase()
        {
            using var conn = OpenConnection();
            using var transaction = conn.BeginTransaction();

            try
            {
                const string sql = @"
                    CREATE TABLE IF NOT EXISTS AuditLogs (
                        AuditLogId  INTEGER PRIMARY KEY AUTOINCREMENT,
                        UserId      INTEGER NOT NULL,
                        Action      TEXT NOT NULL,
                        Timestamp   TEXT NOT NULL DEFAULT (strftime('%Y-%m-%d %H:%M:%S','now','localtime')),
                        EntityType  TEXT,
                        EntityId    INTEGER,
                        OldValue    TEXT,
                        NewValue    TEXT,
                        Reason      TEXT,
                        IPAddress   TEXT,
                        Details     TEXT,
                        FOREIGN KEY (UserId) REFERENCES Users(UserId)
                    );
                    CREATE INDEX IF NOT EXISTS idx_audit_user ON AuditLogs(UserId);
                    CREATE INDEX IF NOT EXISTS idx_audit_date ON AuditLogs(Timestamp);
                    CREATE INDEX IF NOT EXISTS idx_audit_entity ON AuditLogs(EntityType);
                    CREATE INDEX IF NOT EXISTS idx_audit_action ON AuditLogs(Action);";

                using var cmd = new SQLiteCommand(sql, conn, transaction);
                cmd.ExecuteNonQuery();

                transaction.Commit();
                Logger.Log("✅ AuditLogs table initialized successfully");
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                Logger.Log($"❌ Error initializing AuditLogs table: {ex.Message}");
                throw;
            }
        }

        // ─── READ (Sync) ───
        public AuditLogModel? GetById(int id)
        {
            try
            {
                using var conn = OpenConnection();
                const string sql = @"
                    SELECT AuditLogId, UserId, Action, Timestamp, EntityType, EntityId,
                           OldValue, NewValue, Reason, IPAddress, Details
                    FROM AuditLogs
                    WHERE AuditLogId = @id
                    LIMIT 1";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", id);
                using var reader = cmd.ExecuteReader();
                return reader.Read() ? MapAuditLog(reader) : null;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetById({id}): {ex.Message}");
                return null;
            }
        }

        public List<AuditLogModel> GetByUserId(int userId)
        {
            var list = new List<AuditLogModel>();
            try
            {
                using var conn = OpenConnection();
                const string sql = @"
                    SELECT AuditLogId, UserId, Action, Timestamp, EntityType, EntityId,
                           OldValue, NewValue, Reason, IPAddress, Details
                    FROM AuditLogs
                    WHERE UserId = @userId
                    ORDER BY Timestamp DESC";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@userId", userId);
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(MapAuditLog(reader));
                }
                return list;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetByUserId({userId}): {ex.Message}");
                return list;
            }
        }

        public List<AuditLogModel> GetByDateRange(DateTime from, DateTime to)
        {
            var list = new List<AuditLogModel>();
            try
            {
                using var conn = OpenConnection();
                const string sql = @"
                    SELECT AuditLogId, UserId, Action, Timestamp, EntityType, EntityId,
                           OldValue, NewValue, Reason, IPAddress, Details
                    FROM AuditLogs
                    WHERE DATE(Timestamp) BETWEEN DATE(@from) AND DATE(@to)
                    ORDER BY Timestamp DESC";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@from", from.ToString("yyyy-MM-dd"));
                cmd.Parameters.AddWithValue("@to", to.ToString("yyyy-MM-dd"));
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(MapAuditLog(reader));
                }
                return list;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetByDateRange({from:yyyy-MM-dd} - {to:yyyy-MM-dd}): {ex.Message}");
                return list;
            }
        }

        public List<AuditLogModel> GetByAction(string action)
        {
            var list = new List<AuditLogModel>();
            if (string.IsNullOrWhiteSpace(action)) return list;

            try
            {
                using var conn = OpenConnection();
                const string sql = @"
                    SELECT AuditLogId, UserId, Action, Timestamp, EntityType, EntityId,
                           OldValue, NewValue, Reason, IPAddress, Details
                    FROM AuditLogs
                    WHERE Action = @action
                    ORDER BY Timestamp DESC";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@action", action.Trim());
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(MapAuditLog(reader));
                }
                return list;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetByAction({action}): {ex.Message}");
                return list;
            }
        }

        public List<AuditLogModel> GetByEntity(string entityType, int entityId)
        {
            var list = new List<AuditLogModel>();
            if (string.IsNullOrWhiteSpace(entityType)) return list;

            try
            {
                using var conn = OpenConnection();
                const string sql = @"
                    SELECT AuditLogId, UserId, Action, Timestamp, EntityType, EntityId,
                           OldValue, NewValue, Reason, IPAddress, Details
                    FROM AuditLogs
                    WHERE EntityType = @entityType AND EntityId = @entityId
                    ORDER BY Timestamp DESC";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@entityType", entityType.Trim());
                cmd.Parameters.AddWithValue("@entityId", entityId);
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(MapAuditLog(reader));
                }
                return list;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetByEntity({entityType}, {entityId}): {ex.Message}");
                return list;
            }
        }

        public List<AuditLogModel> GetAll(int limit = 1000)
        {
            var list = new List<AuditLogModel>();
            try
            {
                using var conn = OpenConnection();
                const string sql = @"
                    SELECT AuditLogId, UserId, Action, Timestamp, EntityType, EntityId,
                           OldValue, NewValue, Reason, IPAddress, Details
                    FROM AuditLogs
                    ORDER BY Timestamp DESC
                    LIMIT @limit";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@limit", limit);
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(MapAuditLog(reader));
                }
                return list;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetAll: {ex.Message}");
                return list;
            }
        }

        // ─── WRITE (Sync) ───
        public int AddLog(AuditLogModel log)
        {
            if (log == null || log.UserId <= 0) return -1;

            try
            {
                using var conn = OpenConnection();
                const string sql = @"
                    INSERT INTO AuditLogs
                        (UserId, Action, EntityType, EntityId, OldValue, NewValue,
                         Reason, IPAddress, Details, Timestamp)
                    VALUES
                        (@userId, @action, @entityType, @entityId, @oldValue, @newValue,
                         @reason, @ipAddress, @details, @timestamp);
                    SELECT last_insert_rowid();";

                using var cmd = new SQLiteCommand(sql, conn);
                BindAuditLog(cmd, log);

                var result = cmd.ExecuteScalar();
                return (result != null && int.TryParse(result.ToString(), out int newId)) ? newId : -1;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ AddLog: {ex.Message}");
                return -1;
            }
        }

        public bool DeleteOldLogs(DateTime olderThan)
        {
            try
            {
                using var conn = OpenConnection();
                const string sql = "DELETE FROM AuditLogs WHERE DATE(Timestamp) < DATE(@olderThan)";
                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@olderThan", olderThan.ToString("yyyy-MM-dd"));
                int rows = cmd.ExecuteNonQuery();
                Logger.Log($"🗑️ Deleted {rows} old audit logs older than {olderThan:yyyy-MM-dd}");
                return rows > 0;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ DeleteOldLogs: {ex.Message}");
                return false;
            }
        }

        // ─── READ (Async) ───
        public async Task<AuditLogModel?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            try
            {
                using var conn = await OpenConnectionAsync(ct);
                const string sql = @"
                    SELECT AuditLogId, UserId, Action, Timestamp, EntityType, EntityId,
                           OldValue, NewValue, Reason, IPAddress, Details
                    FROM AuditLogs
                    WHERE AuditLogId = @id
                    LIMIT 1";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", id);
                using var reader = await cmd.ExecuteReaderAsync(ct);
                return reader.Read() ? MapAuditLog(reader) : null;
            }
            catch (OperationCanceledException) { return null; }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetByIdAsync({id}): {ex.Message}");
                return null;
            }
        }

        public async Task<List<AuditLogModel>> GetByUserIdAsync(int userId, CancellationToken ct = default)
        {
            var list = new List<AuditLogModel>();
            try
            {
                using var conn = await OpenConnectionAsync(ct);
                const string sql = @"
                    SELECT AuditLogId, UserId, Action, Timestamp, EntityType, EntityId,
                           OldValue, NewValue, Reason, IPAddress, Details
                    FROM AuditLogs
                    WHERE UserId = @userId
                    ORDER BY Timestamp DESC";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@userId", userId);
                using var reader = await cmd.ExecuteReaderAsync(ct);
                while (await reader.ReadAsync(ct))
                {
                    list.Add(MapAuditLog(reader));
                }
                return list;
            }
            catch (OperationCanceledException) { return list; }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetByUserIdAsync({userId}): {ex.Message}");
                return list;
            }
        }

        public async Task<List<AuditLogModel>> GetByDateRangeAsync(DateTime from, DateTime to, CancellationToken ct = default)
        {
            var list = new List<AuditLogModel>();
            try
            {
                using var conn = await OpenConnectionAsync(ct);
                const string sql = @"
                    SELECT AuditLogId, UserId, Action, Timestamp, EntityType, EntityId,
                           OldValue, NewValue, Reason, IPAddress, Details
                    FROM AuditLogs
                    WHERE DATE(Timestamp) BETWEEN DATE(@from) AND DATE(@to)
                    ORDER BY Timestamp DESC";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@from", from.ToString("yyyy-MM-dd"));
                cmd.Parameters.AddWithValue("@to", to.ToString("yyyy-MM-dd"));
                using var reader = await cmd.ExecuteReaderAsync(ct);
                while (await reader.ReadAsync(ct))
                {
                    list.Add(MapAuditLog(reader));
                }
                return list;
            }
            catch (OperationCanceledException) { return list; }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetByDateRangeAsync({from:yyyy-MM-dd} - {to:yyyy-MM-dd}): {ex.Message}");
                return list;
            }
        }

        public async Task<List<AuditLogModel>> GetByActionAsync(string action, CancellationToken ct = default)
        {
            var list = new List<AuditLogModel>();
            if (string.IsNullOrWhiteSpace(action)) return list;

            try
            {
                using var conn = await OpenConnectionAsync(ct);
                const string sql = @"
                    SELECT AuditLogId, UserId, Action, Timestamp, EntityType, EntityId,
                           OldValue, NewValue, Reason, IPAddress, Details
                    FROM AuditLogs
                    WHERE Action = @action
                    ORDER BY Timestamp DESC";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@action", action.Trim());
                using var reader = await cmd.ExecuteReaderAsync(ct);
                while (await reader.ReadAsync(ct))
                {
                    list.Add(MapAuditLog(reader));
                }
                return list;
            }
            catch (OperationCanceledException) { return list; }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetByActionAsync({action}): {ex.Message}");
                return list;
            }
        }

        public async Task<List<AuditLogModel>> GetByEntityAsync(string entityType, int entityId, CancellationToken ct = default)
        {
            var list = new List<AuditLogModel>();
            if (string.IsNullOrWhiteSpace(entityType)) return list;

            try
            {
                using var conn = await OpenConnectionAsync(ct);
                const string sql = @"
                    SELECT AuditLogId, UserId, Action, Timestamp, EntityType, EntityId,
                           OldValue, NewValue, Reason, IPAddress, Details
                    FROM AuditLogs
                    WHERE EntityType = @entityType AND EntityId = @entityId
                    ORDER BY Timestamp DESC";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@entityType", entityType.Trim());
                cmd.Parameters.AddWithValue("@entityId", entityId);
                using var reader = await cmd.ExecuteReaderAsync(ct);
                while (await reader.ReadAsync(ct))
                {
                    list.Add(MapAuditLog(reader));
                }
                return list;
            }
            catch (OperationCanceledException) { return list; }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetByEntityAsync({entityType}, {entityId}): {ex.Message}");
                return list;
            }
        }

        public async Task<List<AuditLogModel>> GetAllAsync(int limit = 1000, CancellationToken ct = default)
        {
            var list = new List<AuditLogModel>();
            try
            {
                using var conn = await OpenConnectionAsync(ct);
                const string sql = @"
                    SELECT AuditLogId, UserId, Action, Timestamp, EntityType, EntityId,
                           OldValue, NewValue, Reason, IPAddress, Details
                    FROM AuditLogs
                    ORDER BY Timestamp DESC
                    LIMIT @limit";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@limit", limit);
                using var reader = await cmd.ExecuteReaderAsync(ct);
                while (await reader.ReadAsync(ct))
                {
                    list.Add(MapAuditLog(reader));
                }
                return list;
            }
            catch (OperationCanceledException) { return list; }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetAllAsync: {ex.Message}");
                return list;
            }
        }

        // ─── WRITE (Async) ───
        public async Task<int> AddLogAsync(AuditLogModel log, CancellationToken ct = default)
        {
            if (log == null || log.UserId <= 0) return -1;

            try
            {
                using var conn = await OpenConnectionAsync(ct);
                const string sql = @"
                    INSERT INTO AuditLogs
                        (UserId, Action, EntityType, EntityId, OldValue, NewValue,
                         Reason, IPAddress, Details, Timestamp)
                    VALUES
                        (@userId, @action, @entityType, @entityId, @oldValue, @newValue,
                         @reason, @ipAddress, @details, @timestamp);
                    SELECT last_insert_rowid();";

                using var cmd = new SQLiteCommand(sql, conn);
                BindAuditLog(cmd, log);

                var result = await cmd.ExecuteScalarAsync(ct);
                return (result != null && int.TryParse(result.ToString(), out int newId)) ? newId : -1;
            }
            catch (OperationCanceledException) { return -1; }
            catch (Exception ex)
            {
                Logger.Log($"❌ AddLogAsync: {ex.Message}");
                return -1;
            }
        }

        public async Task<bool> DeleteOldLogsAsync(DateTime olderThan, CancellationToken ct = default)
        {
            try
            {
                using var conn = await OpenConnectionAsync(ct);
                const string sql = "DELETE FROM AuditLogs WHERE DATE(Timestamp) < DATE(@olderThan)";
                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@olderThan", olderThan.ToString("yyyy-MM-dd"));
                int rows = await cmd.ExecuteNonQueryAsync(ct);
                Logger.Log($"🗑️ Deleted {rows} old audit logs older than {olderThan:yyyy-MM-dd}");
                return rows > 0;
            }
            catch (OperationCanceledException) { return false; }
            catch (Exception ex)
            {
                Logger.Log($"❌ DeleteOldLogsAsync: {ex.Message}");
                return false;
            }
        }

        // ─── PRIVATE HELPERS ───

        private static AuditLogModel MapAuditLog(DbDataReader r) => new()
        {
            AuditLogId = r.GetInt32(r.GetOrdinal("AuditLogId")),
            UserId = r.GetInt32(r.GetOrdinal("UserId")),
            Action = r.GetString(r.GetOrdinal("Action")),
            Timestamp = DateTime.Parse(r.GetString(r.GetOrdinal("Timestamp"))),
            EntityType = r.IsDBNull(r.GetOrdinal("EntityType")) ? null : r.GetString(r.GetOrdinal("EntityType")),
            EntityId = r.IsDBNull(r.GetOrdinal("EntityId")) ? null : r.GetInt32(r.GetOrdinal("EntityId")),
            OldValue = r.IsDBNull(r.GetOrdinal("OldValue")) ? null : r.GetString(r.GetOrdinal("OldValue")),
            NewValue = r.IsDBNull(r.GetOrdinal("NewValue")) ? null : r.GetString(r.GetOrdinal("NewValue")),
            Reason = r.IsDBNull(r.GetOrdinal("Reason")) ? null : r.GetString(r.GetOrdinal("Reason")),
            IPAddress = r.IsDBNull(r.GetOrdinal("IPAddress")) ? null : r.GetString(r.GetOrdinal("IPAddress")),
            Details = r.IsDBNull(r.GetOrdinal("Details")) ? null : r.GetString(r.GetOrdinal("Details"))
        };

        private static void BindAuditLog(SQLiteCommand cmd, AuditLogModel log)
        {
            cmd.Parameters.AddWithValue("@userId", log.UserId);
            cmd.Parameters.AddWithValue("@action", log.Action.Trim());
            cmd.Parameters.AddWithValue("@entityType", (object?)log.EntityType ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@entityId", (object?)log.EntityId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@oldValue", (object?)log.OldValue ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@newValue", (object?)log.NewValue ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@reason", (object?)log.Reason ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@ipAddress", (object?)log.IPAddress ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@details", (object?)log.Details ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@timestamp", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
        }
    }
}