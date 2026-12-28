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
    public sealed class PlayerStatistics_DA : DbUtilities, IPlayerStatisticsRepository
    {
        // ─── INIT ───
        public void InitPlayerStatisticsDatabase()
        {
            using var conn = OpenConnection();
            using var transaction = conn.BeginTransaction();

            try
            {
                const string sql = @"
                    CREATE TABLE IF NOT EXISTS PlayerStatistics (
                        PlayerStatisticId   INTEGER PRIMARY KEY AUTOINCREMENT,
                        PlayerId            INTEGER NOT NULL UNIQUE,
                        TotalSessionsCount  INTEGER DEFAULT 0,
                        TotalHoursPlayed    INTEGER DEFAULT 0,
                        TotalSpent          REAL DEFAULT 0.0,
                        TotalDiscountReceived REAL DEFAULT 0.0,
                        FavoriteGameType    TEXT,
                        MostUsedTable       INTEGER,
                        AverageSessionDuration INTEGER DEFAULT 0,
                        FirstSessionDate    TEXT,
                        LastSessionDate     TEXT,
                        DaysSinceLastPlay   INTEGER DEFAULT 0,
                        UpdatedAt           TEXT NOT NULL DEFAULT (strftime('%Y-%m-%d %H:%M:%S','now','localtime')),
                        FOREIGN KEY (PlayerId) REFERENCES Players(PlayerId)
                    );
                    CREATE INDEX IF NOT EXISTS idx_playerstats_player ON PlayerStatistics(PlayerId);
                    CREATE INDEX IF NOT EXISTS idx_playerstats_lastdate ON PlayerStatistics(LastSessionDate);";

                using var cmd = new SQLiteCommand(sql, conn, transaction);
                cmd.ExecuteNonQuery();

                transaction.Commit();
                Logger.Log("✅ PlayerStatistics table initialized successfully");
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                Logger.Log($"❌ Error initializing PlayerStatistics table: {ex.Message}");
                throw;
            }
        }

        // ─── READ (Sync) ───
        public PlayerStatisticsModel? GetByPlayerId(int playerId)
        {
            try
            {
                using var conn = OpenConnection();
                const string sql = @"
                    SELECT PlayerStatisticId, PlayerId, TotalSessionsCount, TotalHoursPlayed,
                           TotalSpent, TotalDiscountReceived, FavoriteGameType, MostUsedTable,
                           AverageSessionDuration, FirstSessionDate, LastSessionDate,
                           DaysSinceLastPlay, UpdatedAt
                    FROM PlayerStatistics
                    WHERE PlayerId = @playerId
                    LIMIT 1";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@playerId", playerId);
                using var reader = cmd.ExecuteReader();
                return reader.Read() ? MapPlayerStatistics(reader) : null;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetByPlayerId({playerId}): {ex.Message}");
                return null;
            }
        }

        public List<PlayerStatisticsModel> GetAll()
        {
            var list = new List<PlayerStatisticsModel>();
            try
            {
                using var conn = OpenConnection();
                const string sql = @"
                    SELECT PlayerStatisticId, PlayerId, TotalSessionsCount, TotalHoursPlayed,
                           TotalSpent, TotalDiscountReceived, FavoriteGameType, MostUsedTable,
                           AverageSessionDuration, FirstSessionDate, LastSessionDate,
                           DaysSinceLastPlay, UpdatedAt
                    FROM PlayerStatistics
                    ORDER BY TotalSpent DESC";

                using var cmd = new SQLiteCommand(sql, conn);
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(MapPlayerStatistics(reader));
                }
                return list;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetAll: {ex.Message}");
                return list;
            }
        }

        // ─── READ (Async) ───
        public async Task<PlayerStatisticsModel?> GetByPlayerIdAsync(int playerId, CancellationToken ct = default)
        {
            try
            {
                using var conn = await OpenConnectionAsync(ct);
                const string sql = @"
                    SELECT PlayerStatisticId, PlayerId, TotalSessionsCount, TotalHoursPlayed,
                           TotalSpent, TotalDiscountReceived, FavoriteGameType, MostUsedTable,
                           AverageSessionDuration, FirstSessionDate, LastSessionDate,
                           DaysSinceLastPlay, UpdatedAt
                    FROM PlayerStatistics
                    WHERE PlayerId = @playerId
                    LIMIT 1";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@playerId", playerId);
                using var reader = await cmd.ExecuteReaderAsync(ct);
                return reader.Read() ? MapPlayerStatistics(reader) : null;
            }
            catch (OperationCanceledException) { return null; }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetByPlayerIdAsync({playerId}): {ex.Message}");
                return null;
            }
        }

        public async Task<List<PlayerStatisticsModel>> GetAllAsync(CancellationToken ct = default)
        {
            var list = new List<PlayerStatisticsModel>();
            try
            {
                using var conn = await OpenConnectionAsync(ct);
                const string sql = @"
                    SELECT PlayerStatisticId, PlayerId, TotalSessionsCount, TotalHoursPlayed,
                           TotalSpent, TotalDiscountReceived, FavoriteGameType, MostUsedTable,
                           AverageSessionDuration, FirstSessionDate, LastSessionDate,
                           DaysSinceLastPlay, UpdatedAt
                    FROM PlayerStatistics
                    ORDER BY TotalSpent DESC";

                using var cmd = new SQLiteCommand(sql, conn);
                using var reader = await cmd.ExecuteReaderAsync(ct);
                while (await reader.ReadAsync(ct))
                {
                    list.Add(MapPlayerStatistics(reader));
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

        // ─── WRITE (Sync) ───
        public bool UpdateOrInsert(PlayerStatisticsModel stats)
        {
            if (stats == null || stats.PlayerId <= 0) return false;

            try
            {
                using var conn = OpenConnection();
                // ★ استعلام UPSERT (SQLite) - إذا كان PlayerId موجوداً يُحدّث، وإلا يُدرج
                const string sql = @"
                    INSERT INTO PlayerStatistics
                        (PlayerId, TotalSessionsCount, TotalHoursPlayed, TotalSpent,
                         TotalDiscountReceived, FavoriteGameType, MostUsedTable,
                         AverageSessionDuration, FirstSessionDate, LastSessionDate,
                         DaysSinceLastPlay, UpdatedAt)
                    VALUES
                        (@playerId, @sessions, @hours, @spent,
                         @discount, @favGame, @mostTable,
                         @avgDuration, @firstDate, @lastDate,
                         @daysSince, strftime('%Y-%m-%d %H:%M:%S','now','localtime'))
                    ON CONFLICT(PlayerId) DO UPDATE SET
                        TotalSessionsCount = @sessions,
                        TotalHoursPlayed = @hours,
                        TotalSpent = @spent,
                        TotalDiscountReceived = @discount,
                        FavoriteGameType = @favGame,
                        MostUsedTable = @mostTable,
                        AverageSessionDuration = @avgDuration,
                        FirstSessionDate = @firstDate,
                        LastSessionDate = @lastDate,
                        DaysSinceLastPlay = @daysSince,
                        UpdatedAt = strftime('%Y-%m-%d %H:%M:%S','now','localtime');";

                using var cmd = new SQLiteCommand(sql, conn);
                BindPlayerStatistics(cmd, stats);
                return cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ UpdateOrInsert({stats.PlayerId}): {ex.Message}");
                return false;
            }
        }

        public bool DeleteByPlayerId(int playerId)
        {
            try
            {
                using var conn = OpenConnection();
                const string sql = "DELETE FROM PlayerStatistics WHERE PlayerId = @playerId";
                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@playerId", playerId);
                return cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ DeleteByPlayerId({playerId}): {ex.Message}");
                return false;
            }
        }

        // ─── WRITE (Async) ───
        public async Task<bool> UpdateOrInsertAsync(PlayerStatisticsModel stats, CancellationToken ct = default)
        {
            if (stats == null || stats.PlayerId <= 0) return false;

            try
            {
                using var conn = await OpenConnectionAsync(ct);
                const string sql = @"
                    INSERT INTO PlayerStatistics
                        (PlayerId, TotalSessionsCount, TotalHoursPlayed, TotalSpent,
                         TotalDiscountReceived, FavoriteGameType, MostUsedTable,
                         AverageSessionDuration, FirstSessionDate, LastSessionDate,
                         DaysSinceLastPlay, UpdatedAt)
                    VALUES
                        (@playerId, @sessions, @hours, @spent,
                         @discount, @favGame, @mostTable,
                         @avgDuration, @firstDate, @lastDate,
                         @daysSince, strftime('%Y-%m-%d %H:%M:%S','now','localtime'))
                    ON CONFLICT(PlayerId) DO UPDATE SET
                        TotalSessionsCount = @sessions,
                        TotalHoursPlayed = @hours,
                        TotalSpent = @spent,
                        TotalDiscountReceived = @discount,
                        FavoriteGameType = @favGame,
                        MostUsedTable = @mostTable,
                        AverageSessionDuration = @avgDuration,
                        FirstSessionDate = @firstDate,
                        LastSessionDate = @lastDate,
                        DaysSinceLastPlay = @daysSince,
                        UpdatedAt = strftime('%Y-%m-%d %H:%M:%S','now','localtime');";

                using var cmd = new SQLiteCommand(sql, conn);
                BindPlayerStatistics(cmd, stats);
                return await cmd.ExecuteNonQueryAsync(ct) > 0;
            }
            catch (OperationCanceledException) { return false; }
            catch (Exception ex)
            {
                Logger.Log($"❌ UpdateOrInsertAsync({stats.PlayerId}): {ex.Message}");
                return false;
            }
        }

        public async Task<bool> DeleteByPlayerIdAsync(int playerId, CancellationToken ct = default)
        {
            try
            {
                using var conn = await OpenConnectionAsync(ct);
                const string sql = "DELETE FROM PlayerStatistics WHERE PlayerId = @playerId";
                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@playerId", playerId);
                return await cmd.ExecuteNonQueryAsync(ct) > 0;
            }
            catch (OperationCanceledException) { return false; }
            catch (Exception ex)
            {
                Logger.Log($"❌ DeleteByPlayerIdAsync({playerId}): {ex.Message}");
                return false;
            }
        }

        // ─── PRIVATE HELPERS ───

        private static bool ValidateStatistics(PlayerStatisticsModel s)
        {
            if (s == null || s.PlayerId <= 0) return false;
            if (s.TotalSessionsCount < 0) return false;
            if (s.TotalSpent < 0) return false;
            return true;
        }

        private static PlayerStatisticsModel MapPlayerStatistics(DbDataReader r) => new()
        {
            PlayerStatisticId = r.GetInt32(r.GetOrdinal("PlayerStatisticId")),
            PlayerId = r.GetInt32(r.GetOrdinal("PlayerId")),
            TotalSessionsCount = r.GetInt32(r.GetOrdinal("TotalSessionsCount")),
            TotalHoursPlayed = r.GetInt32(r.GetOrdinal("TotalHoursPlayed")),
            TotalSpent = r.GetDecimal(r.GetOrdinal("TotalSpent")),
            TotalDiscountReceived = r.GetDecimal(r.GetOrdinal("TotalDiscountReceived")),
            FavoriteGameType = r.IsDBNull(r.GetOrdinal("FavoriteGameType")) ? null : r.GetString(r.GetOrdinal("FavoriteGameType")),
            MostUsedTable = r.IsDBNull(r.GetOrdinal("MostUsedTable")) ? null : r.GetInt32(r.GetOrdinal("MostUsedTable")),
            AverageSessionDuration = r.GetInt32(r.GetOrdinal("AverageSessionDuration")),
            FirstSessionDate = r.IsDBNull(r.GetOrdinal("FirstSessionDate")) ? null : DateTime.Parse(r.GetString(r.GetOrdinal("FirstSessionDate"))),
            LastSessionDate = r.IsDBNull(r.GetOrdinal("LastSessionDate")) ? null : DateTime.Parse(r.GetString(r.GetOrdinal("LastSessionDate"))),
            DaysSinceLastPlay = r.GetInt32(r.GetOrdinal("DaysSinceLastPlay")),
            UpdatedAt = DateTime.Parse(r.GetString(r.GetOrdinal("UpdatedAt")))
        };

        private static void BindPlayerStatistics(SQLiteCommand cmd, PlayerStatisticsModel s)
        {
            cmd.Parameters.AddWithValue("@playerId", s.PlayerId);
            cmd.Parameters.AddWithValue("@sessions", s.TotalSessionsCount);
            cmd.Parameters.AddWithValue("@hours", s.TotalHoursPlayed);
            cmd.Parameters.AddWithValue("@spent", s.TotalSpent);
            cmd.Parameters.AddWithValue("@discount", s.TotalDiscountReceived);
            cmd.Parameters.AddWithValue("@favGame", (object?)s.FavoriteGameType ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@mostTable", (object?)s.MostUsedTable ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@avgDuration", s.AverageSessionDuration);
            cmd.Parameters.AddWithValue("@firstDate", (object?)s.FirstSessionDate?.ToString("yyyy-MM-dd HH:mm:ss") ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@lastDate", (object?)s.LastSessionDate?.ToString("yyyy-MM-dd HH:mm:ss") ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@daysSince", s.DaysSinceLastPlay);
        }
    }
}