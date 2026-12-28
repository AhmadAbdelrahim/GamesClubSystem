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
    public sealed class PlayerHistory_DA : DbUtilities, IPlayerHistoryRepository
    {
        public void InitPlayerHistoryDatabase()
        {
            using var conn = OpenConnection();
            using var transaction = conn.BeginTransaction();
            try
            {
                const string sql = @"
                    CREATE TABLE IF NOT EXISTS PlayerHistory (
                        Id                      INTEGER PRIMARY KEY AUTOINCREMENT,
                        PlayerId                INTEGER NOT NULL UNIQUE,
                        TotalSessionCount       INTEGER DEFAULT 0,
                        TotalSpentAmount        REAL DEFAULT 0.0,
                        AverageSessionDuration  INTEGER DEFAULT 0,
                        MostPlayedGame          TEXT,
                        FavoritePeakHour        INTEGER,
                        FirstVisitDate          TEXT,
                        LastModifiedDate        TEXT,
                        UpdatedAt               TEXT NOT NULL DEFAULT (strftime('%Y-%m-%d %H:%M:%S','now','localtime')),
                        FOREIGN KEY (PlayerId) REFERENCES Players(PlayerId)
                    );
                    CREATE INDEX IF NOT EXISTS idx_playerhistory_player ON PlayerHistory(PlayerId);";

                using var cmd = new SQLiteCommand(sql, conn, transaction);
                cmd.ExecuteNonQuery();
                transaction.Commit();
                Logger.Log("✅ PlayerHistory table initialized");
            }
            catch { transaction.Rollback(); throw; }
        }

        // ─── READ (Sync) ───
        public PlayerHistoryModel? GetByPlayerId(int playerId)
        {
            try
            {
                using var conn = OpenConnection();
                const string sql = @"
                    SELECT Id, PlayerId, TotalSessionCount, TotalSpentAmount,
                           AverageSessionDuration, MostPlayedGame, FavoritePeakHour,
                           FirstVisitDate, LastModifiedDate, UpdatedAt
                    FROM PlayerHistory
                    WHERE PlayerId = @playerId
                    LIMIT 1";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@playerId", playerId);
                using var reader = cmd.ExecuteReader();
                return reader.Read() ? MapPlayerHistory(reader) : null;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetByPlayerId({playerId}):{ex.Message}");
                return null;
            }
        }

        public List<PlayerHistoryModel> GetAll()
        {
            var list = new List<PlayerHistoryModel>();
            try
            {
                using var conn = OpenConnection();
                const string sql = @"
                    SELECT Id, PlayerId, TotalSessionCount, TotalSpentAmount,
                           AverageSessionDuration, MostPlayedGame, FavoritePeakHour,
                           FirstVisitDate, LastModifiedDate, UpdatedAt
                    FROM PlayerHistory
                    ORDER BY TotalSpentAmount DESC";

                using var cmd = new SQLiteCommand(sql, conn);
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(MapPlayerHistory(reader));
                }
                return list;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetAll:{ex.Message}");
                return list;
            }
        }

        // ─── WRITE (Sync) ───
        public bool AddOrUpdate(PlayerHistoryModel history)
        {
            if (history == null || history.PlayerId <= 0) return false;

            try
            {
                using var conn = OpenConnection();
                const string sql = @"
                    INSERT INTO PlayerHistory
                        (PlayerId, TotalSessionCount, TotalSpentAmount, AverageSessionDuration,
                         MostPlayedGame, FavoritePeakHour, FirstVisitDate, LastModifiedDate, UpdatedAt)
                    VALUES
                        (@playerId, @sessions, @spent, @avgDuration,
                         @mostGame, @peakHour, @firstDate, @lastModified, @updatedAt)
                    ON CONFLICT(PlayerId) DO UPDATE SET
                        TotalSessionCount = @sessions,
                        TotalSpentAmount = @spent,
                        AverageSessionDuration = @avgDuration,
                        MostPlayedGame = @mostGame,
                        FavoritePeakHour = @peakHour,
                        FirstVisitDate = @firstDate,
                        LastModifiedDate = @lastModified,
                        UpdatedAt = @updatedAt;";

                using var cmd = new SQLiteCommand(sql, conn);
                BindPlayerHistory(cmd, history);
                return cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ AddOrUpdate({history.PlayerId}):{ex.Message}");
                return false;
            }
        }

        public bool DeleteByPlayerId(int playerId)
        {
            try
            {
                using var conn = OpenConnection();
                const string sql = "DELETE FROM PlayerHistory WHERE PlayerId = @playerId";
                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@playerId", playerId);
                return cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ DeleteByPlayerId({playerId}):{ex.Message}");
                return false;
            }
        }

        // ─── READ (Async) ───
        public async Task<PlayerHistoryModel?> GetByPlayerIdAsync(int playerId, CancellationToken ct = default)
        {
            try
            {
                using var conn = await OpenConnectionAsync(ct);
                const string sql = @"
                    SELECT Id, PlayerId, TotalSessionCount, TotalSpentAmount,
                           AverageSessionDuration, MostPlayedGame, FavoritePeakHour,
                           FirstVisitDate, LastModifiedDate, UpdatedAt
                    FROM PlayerHistory
                    WHERE PlayerId = @playerId
                    LIMIT 1";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@playerId", playerId);
                using var reader = await cmd.ExecuteReaderAsync(ct);
                return reader.Read() ? MapPlayerHistory(reader) : null;
            }
            catch (OperationCanceledException) { return null; }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetByPlayerIdAsync({playerId}):{ex.Message}");
                return null;
            }
        }

        public async Task<List<PlayerHistoryModel>> GetAllAsync(CancellationToken ct = default)
        {
            var list = new List<PlayerHistoryModel>();
            try
            {
                using var conn = await OpenConnectionAsync(ct);
                const string sql = @"
                    SELECT Id, PlayerId, TotalSessionCount, TotalSpentAmount,
                           AverageSessionDuration, MostPlayedGame, FavoritePeakHour,
                           FirstVisitDate, LastModifiedDate, UpdatedAt
                    FROM PlayerHistory
                    ORDER BY TotalSpentAmount DESC";

                using var cmd = new SQLiteCommand(sql, conn);
                using var reader = await cmd.ExecuteReaderAsync(ct);
                while (await reader.ReadAsync(ct))
                {
                    list.Add(MapPlayerHistory(reader));
                }
                return list;
            }
            catch (OperationCanceledException) { return list; }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetAllAsync:{ex.Message}");
                return list;
            }
        }

        // ─── WRITE (Async) ───
        public async Task<bool> AddOrUpdateAsync(PlayerHistoryModel history, CancellationToken ct = default)
        {
            if (history == null || history.PlayerId <= 0) return false;

            try
            {
                using var conn = await OpenConnectionAsync(ct);
                const string sql = @"
                    INSERT INTO PlayerHistory
                        (PlayerId, TotalSessionCount, TotalSpentAmount, AverageSessionDuration,
                         MostPlayedGame, FavoritePeakHour, FirstVisitDate, LastModifiedDate, UpdatedAt)
                    VALUES
                        (@playerId, @sessions, @spent, @avgDuration,
                         @mostGame, @peakHour, @firstDate, @lastModified, @updatedAt)
                    ON CONFLICT(PlayerId) DO UPDATE SET
                        TotalSessionCount = @sessions,
                        TotalSpentAmount = @spent,
                        AverageSessionDuration = @avgDuration,
                        MostPlayedGame = @mostGame,
                        FavoritePeakHour = @peakHour,
                        FirstVisitDate = @firstDate,
                        LastModifiedDate = @lastModified,
                        UpdatedAt = @updatedAt;";

                using var cmd = new SQLiteCommand(sql, conn);
                BindPlayerHistory(cmd, history);
                return await cmd.ExecuteNonQueryAsync(ct) > 0;
            }
            catch (OperationCanceledException) { return false; }
            catch (Exception ex)
            {
                Logger.Log($"❌ AddOrUpdateAsync({history.PlayerId}):{ex.Message}");
                return false;
            }
        }

        public async Task<bool> DeleteByPlayerIdAsync(int playerId, CancellationToken ct = default)
        {
            try
            {
                using var conn = await OpenConnectionAsync(ct);
                const string sql = "DELETE FROM PlayerHistory WHERE PlayerId = @playerId";
                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@playerId", playerId);
                return await cmd.ExecuteNonQueryAsync(ct) > 0;
            }
            catch (OperationCanceledException) { return false; }
            catch (Exception ex)
            {
                Logger.Log($"❌ DeleteByPlayerIdAsync({playerId}):{ex.Message}");
                return false;
            }
        }

        // ─── PRIVATE HELPERS ───
        private static PlayerHistoryModel MapPlayerHistory(DbDataReader r) => new()
        {
            Id = r.GetInt32(r.GetOrdinal("Id")),
            PlayerId = r.GetInt32(r.GetOrdinal("PlayerId")),
            TotalSessionCount = r.GetInt32(r.GetOrdinal("TotalSessionCount")),
            TotalSpentAmount = r.GetDecimal(r.GetOrdinal("TotalSpentAmount")),
            AverageSessionDuration = r.GetInt32(r.GetOrdinal("AverageSessionDuration")),
            MostPlayedGame = r.IsDBNull(r.GetOrdinal("MostPlayedGame")) ? null : r.GetString(r.GetOrdinal("MostPlayedGame")),
            FavoritePeakHour = r.IsDBNull(r.GetOrdinal("FavoritePeakHour")) ? null : r.GetInt32(r.GetOrdinal("FavoritePeakHour")),
            FirstVisitDate = r.IsDBNull(r.GetOrdinal("FirstVisitDate")) ? null : DateTime.Parse(r.GetString(r.GetOrdinal("FirstVisitDate"))),
            LastModifiedDate = r.IsDBNull(r.GetOrdinal("LastModifiedDate")) ? null : DateTime.Parse(r.GetString(r.GetOrdinal("LastModifiedDate"))),
            UpdatedAt = DateTime.Parse(r.GetString(r.GetOrdinal("UpdatedAt")))
        };

        private static void BindPlayerHistory(SQLiteCommand cmd, PlayerHistoryModel h)
        {
            cmd.Parameters.AddWithValue("@playerId", h.PlayerId);
            cmd.Parameters.AddWithValue("@sessions", h.TotalSessionCount);
            cmd.Parameters.AddWithValue("@spent", h.TotalSpentAmount);
            cmd.Parameters.AddWithValue("@avgDuration", h.AverageSessionDuration);
            cmd.Parameters.AddWithValue("@mostGame", (object?)h.MostPlayedGame ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@peakHour", (object?)h.FavoritePeakHour ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@firstDate", (object?)h.FirstVisitDate?.ToString("yyyy-MM-dd HH:mm:ss") ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@lastModified", (object?)h.LastModifiedDate?.ToString("yyyy-MM-dd HH:mm:ss") ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@updatedAt", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
        }
    }
}