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
    public sealed class DailySummary_DA : DbUtilities, IDailySummaryRepository
    {
        // ─── INIT ───
        public void InitDailySummaryDatabase()
        {
            using var conn = OpenConnection();
            using var transaction = conn.BeginTransaction();

            try
            {
                const string sql = @"
                    CREATE TABLE IF NOT EXISTS DailySummary (
                        DailySummaryId      INTEGER PRIMARY KEY AUTOINCREMENT,
                        SummaryDate         TEXT NOT NULL UNIQUE,
                        TotalSessions       INTEGER DEFAULT 0,
                        TotalRevenue        REAL DEFAULT 0.0,
                        TotalDiscount       REAL DEFAULT 0.0,
                        TotalPending        REAL DEFAULT 0.0,
                        CashPayments        REAL DEFAULT 0.0,
                        CardPayments        REAL DEFAULT 0.0,
                        DigitalPayments     REAL DEFAULT 0.0,
                        NetProfit           REAL DEFAULT 0.0,
                        GeneratedByUserId   INTEGER,
                        GeneratedAt         TEXT NOT NULL DEFAULT (strftime('%Y-%m-%d %H:%M:%S','now','localtime')),
                        FOREIGN KEY (GeneratedByUserId) REFERENCES Users(UserId)
                    );
                    CREATE INDEX IF NOT EXISTS idx_summary_date ON DailySummary(SummaryDate);";

                using var cmd = new SQLiteCommand(sql, conn, transaction);
                cmd.ExecuteNonQuery();

                transaction.Commit();
                Logger.Log("✅ DailySummary table initialized successfully");
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                Logger.Log($"❌ Error initializing DailySummary table: {ex.Message}");
                throw;
            }
        }

        // ─── READ (Sync) ───
        public DailySummaryModel? GetByDate(DateTime date)
        {
            try
            {
                using var conn = OpenConnection();
                const string sql = @"
                    SELECT DailySummaryId, SummaryDate, TotalSessions, TotalRevenue,
                           TotalDiscount, TotalPending, CashPayments, CardPayments,
                           DigitalPayments, NetProfit, GeneratedByUserId, GeneratedAt
                    FROM DailySummary
                    WHERE SummaryDate = @date
                    LIMIT 1";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@date", date.ToString("yyyy-MM-dd"));
                using var reader = cmd.ExecuteReader();
                return reader.Read() ? MapDailySummary(reader) : null;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetByDate({date:yyyy-MM-dd}): {ex.Message}");
                return null;
            }
        }

        public List<DailySummaryModel> GetByDateRange(DateTime from, DateTime to)
        {
            var list = new List<DailySummaryModel>();
            try
            {
                using var conn = OpenConnection();
                const string sql = @"
                    SELECT DailySummaryId, SummaryDate, TotalSessions, TotalRevenue,
                           TotalDiscount, TotalPending, CashPayments, CardPayments,
                           DigitalPayments, NetProfit, GeneratedByUserId, GeneratedAt
                    FROM DailySummary
                    WHERE SummaryDate BETWEEN @from AND @to
                    ORDER BY SummaryDate DESC";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@from", from.ToString("yyyy-MM-dd"));
                cmd.Parameters.AddWithValue("@to", to.ToString("yyyy-MM-dd"));
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(MapDailySummary(reader));
                }
                return list;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetByDateRange({from:yyyy-MM-dd} - {to:yyyy-MM-dd}): {ex.Message}");
                return list;
            }
        }

        public List<DailySummaryModel> GetAll()
        {
            var list = new List<DailySummaryModel>();
            try
            {
                using var conn = OpenConnection();
                const string sql = @"
                    SELECT DailySummaryId, SummaryDate, TotalSessions, TotalRevenue,
                           TotalDiscount, TotalPending, CashPayments, CardPayments,
                           DigitalPayments, NetProfit, GeneratedByUserId, GeneratedAt
                    FROM DailySummary
                    ORDER BY SummaryDate DESC";

                using var cmd = new SQLiteCommand(sql, conn);
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(MapDailySummary(reader));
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
        public async Task<DailySummaryModel?> GetByDateAsync(DateTime date, CancellationToken ct = default)
        {
            try
            {
                using var conn = await OpenConnectionAsync(ct);
                const string sql = @"
                    SELECT DailySummaryId, SummaryDate, TotalSessions, TotalRevenue,
                           TotalDiscount, TotalPending, CashPayments, CardPayments,
                           DigitalPayments, NetProfit, GeneratedByUserId, GeneratedAt
                    FROM DailySummary
                    WHERE SummaryDate = @date
                    LIMIT 1";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@date", date.ToString("yyyy-MM-dd"));
                using var reader = await cmd.ExecuteReaderAsync(ct);
                return reader.Read() ? MapDailySummary(reader) : null;
            }
            catch (OperationCanceledException) { return null; }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetByDateAsync({date:yyyy-MM-dd}): {ex.Message}");
                return null;
            }
        }

        public async Task<List<DailySummaryModel>> GetByDateRangeAsync(DateTime from, DateTime to, CancellationToken ct = default)
        {
            var list = new List<DailySummaryModel>();
            try
            {
                using var conn = await OpenConnectionAsync(ct);
                const string sql = @"
                    SELECT DailySummaryId, SummaryDate, TotalSessions, TotalRevenue,
                           TotalDiscount, TotalPending, CashPayments, CardPayments,
                           DigitalPayments, NetProfit, GeneratedByUserId, GeneratedAt
                    FROM DailySummary
                    WHERE SummaryDate BETWEEN @from AND @to
                    ORDER BY SummaryDate DESC";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@from", from.ToString("yyyy-MM-dd"));
                cmd.Parameters.AddWithValue("@to", to.ToString("yyyy-MM-dd"));
                using var reader = await cmd.ExecuteReaderAsync(ct);
                while (await reader.ReadAsync(ct))
                {
                    list.Add(MapDailySummary(reader));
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

        public async Task<List<DailySummaryModel>> GetAllAsync(CancellationToken ct = default)
        {
            var list = new List<DailySummaryModel>();
            try
            {
                using var conn = await OpenConnectionAsync(ct);
                const string sql = @"
                    SELECT DailySummaryId, SummaryDate, TotalSessions, TotalRevenue,
                           TotalDiscount, TotalPending, CashPayments, CardPayments,
                           DigitalPayments, NetProfit, GeneratedByUserId, GeneratedAt
                    FROM DailySummary
                    ORDER BY SummaryDate DESC";

                using var cmd = new SQLiteCommand(sql, conn);
                using var reader = await cmd.ExecuteReaderAsync(ct);
                while (await reader.ReadAsync(ct))
                {
                    list.Add(MapDailySummary(reader));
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
        public bool AddOrUpdate(DailySummaryModel summary)
        {
            if (summary == null) return false;
            if (summary.SummaryDate == DateTime.MinValue) return false;

            try
            {
                using var conn = OpenConnection();
                // ★ استعلام UPSERT (SQLite) - إذا كان التاريخ موجوداً يُحدّث، وإلا يُدرج
                const string sql = @"
                    INSERT INTO DailySummary
                        (SummaryDate, TotalSessions, TotalRevenue, TotalDiscount,
                         TotalPending, CashPayments, CardPayments, DigitalPayments,
                         NetProfit, GeneratedByUserId, GeneratedAt)
                    VALUES
                        (@date, @sessions, @revenue, @discount,
                         @pending, @cash, @card, @digital,
                         @profit, @userId, strftime('%Y-%m-%d %H:%M:%S','now','localtime'))
                    ON CONFLICT(SummaryDate) DO UPDATE SET
                        TotalSessions = @sessions,
                        TotalRevenue = @revenue,
                        TotalDiscount = @discount,
                        TotalPending = @pending,
                        CashPayments = @cash,
                        CardPayments = @card,
                        DigitalPayments = @digital,
                        NetProfit = @profit,
                        GeneratedByUserId = @userId,
                        GeneratedAt = strftime('%Y-%m-%d %H:%M:%S','now','localtime');";

                using var cmd = new SQLiteCommand(sql, conn);
                BindDailySummary(cmd, summary);
                return cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ AddOrUpdate({summary.SummaryDate:yyyy-MM-dd}): {ex.Message}");
                return false;
            }
        }

        public bool DeleteByDate(DateTime date)
        {
            try
            {
                using var conn = OpenConnection();
                const string sql = "DELETE FROM DailySummary WHERE SummaryDate = @date";
                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@date", date.ToString("yyyy-MM-dd"));
                return cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ DeleteByDate({date:yyyy-MM-dd}): {ex.Message}");
                return false;
            }
        }

        // ─── WRITE (Async) ───
        public async Task<bool> AddOrUpdateAsync(DailySummaryModel summary, CancellationToken ct = default)
        {
            if (summary == null) return false;
            if (summary.SummaryDate == DateTime.MinValue) return false;

            try
            {
                using var conn = await OpenConnectionAsync(ct);
                const string sql = @"
                    INSERT INTO DailySummary
                        (SummaryDate, TotalSessions, TotalRevenue, TotalDiscount,
                         TotalPending, CashPayments, CardPayments, DigitalPayments,
                         NetProfit, GeneratedByUserId, GeneratedAt)
                    VALUES
                        (@date, @sessions, @revenue, @discount,
                         @pending, @cash, @card, @digital,
                         @profit, @userId, strftime('%Y-%m-%d %H:%M:%S','now','localtime'))
                    ON CONFLICT(SummaryDate) DO UPDATE SET
                        TotalSessions = @sessions,
                        TotalRevenue = @revenue,
                        TotalDiscount = @discount,
                        TotalPending = @pending,
                        CashPayments = @cash,
                        CardPayments = @card,
                        DigitalPayments = @digital,
                        NetProfit = @profit,
                        GeneratedByUserId = @userId,
                        GeneratedAt = strftime('%Y-%m-%d %H:%M:%S','now','localtime');";

                using var cmd = new SQLiteCommand(sql, conn);
                BindDailySummary(cmd, summary);
                return await cmd.ExecuteNonQueryAsync(ct) > 0;
            }
            catch (OperationCanceledException) { return false; }
            catch (Exception ex)
            {
                Logger.Log($"❌ AddOrUpdateAsync({summary.SummaryDate:yyyy-MM-dd}): {ex.Message}");
                return false;
            }
        }

        public async Task<bool> DeleteByDateAsync(DateTime date, CancellationToken ct = default)
        {
            try
            {
                using var conn = await OpenConnectionAsync(ct);
                const string sql = "DELETE FROM DailySummary WHERE SummaryDate = @date";
                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@date", date.ToString("yyyy-MM-dd"));
                return await cmd.ExecuteNonQueryAsync(ct) > 0;
            }
            catch (OperationCanceledException) { return false; }
            catch (Exception ex)
            {
                Logger.Log($"❌ DeleteByDateAsync({date:yyyy-MM-dd}): {ex.Message}");
                return false;
            }
        }

        // ─── PRIVATE HELPERS ───

        private static bool ValidateSummary(DailySummaryModel s)
        {
            if (s == null) return false;
            if (s.SummaryDate == DateTime.MinValue) return false;
            if (s.TotalRevenue < 0) return false;
            if (s.NetProfit < 0) return false;
            return true;
        }

        private static DailySummaryModel MapDailySummary(DbDataReader r) => new()
        {
            DailySummaryId = r.GetInt32(r.GetOrdinal("DailySummaryId")),
            SummaryDate = DateTime.Parse(r.GetString(r.GetOrdinal("SummaryDate"))),
            TotalSessions = r.GetInt32(r.GetOrdinal("TotalSessions")),
            TotalRevenue = r.GetDecimal(r.GetOrdinal("TotalRevenue")),
            TotalDiscount = r.GetDecimal(r.GetOrdinal("TotalDiscount")),
            TotalPending = r.GetDecimal(r.GetOrdinal("TotalPending")),
            CashPayments = r.GetDecimal(r.GetOrdinal("CashPayments")),
            CardPayments = r.GetDecimal(r.GetOrdinal("CardPayments")),
            DigitalPayments = r.GetDecimal(r.GetOrdinal("DigitalPayments")),
            NetProfit = r.GetDecimal(r.GetOrdinal("NetProfit")),
            GeneratedByUserId = r.IsDBNull(r.GetOrdinal("GeneratedByUserId")) ? null : r.GetInt32(r.GetOrdinal("GeneratedByUserId")),
            GeneratedAt = DateTime.Parse(r.GetString(r.GetOrdinal("GeneratedAt")))
        };

        private static void BindDailySummary(SQLiteCommand cmd, DailySummaryModel s)
        {
            cmd.Parameters.AddWithValue("@date", s.SummaryDate.ToString("yyyy-MM-dd"));
            cmd.Parameters.AddWithValue("@sessions", s.TotalSessions);
            cmd.Parameters.AddWithValue("@revenue", s.TotalRevenue);
            cmd.Parameters.AddWithValue("@discount", s.TotalDiscount);
            cmd.Parameters.AddWithValue("@pending", s.TotalPending);
            cmd.Parameters.AddWithValue("@cash", s.CashPayments);
            cmd.Parameters.AddWithValue("@card", s.CardPayments);
            cmd.Parameters.AddWithValue("@digital", s.DigitalPayments);
            cmd.Parameters.AddWithValue("@profit", s.NetProfit);
            cmd.Parameters.AddWithValue("@userId", (object?)s.GeneratedByUserId ?? DBNull.Value);
        }
    }
}