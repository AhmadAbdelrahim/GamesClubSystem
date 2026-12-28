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
    public sealed class MonthlySummary_DA : DbUtilities, IMonthlySummaryRepository
    {
        // ─── INIT ───
        public void InitMonthlySummaryDatabase()
        {
            using var conn = OpenConnection();
            using var transaction = conn.BeginTransaction();

            try
            {
                const string sql = @"
                    CREATE TABLE IF NOT EXISTS MonthlySummary (
                        MonthlySummaryId        INTEGER PRIMARY KEY AUTOINCREMENT,
                        Year                    INTEGER NOT NULL,
                        Month                   INTEGER NOT NULL,
                        SummaryMonth            TEXT NOT NULL UNIQUE,
                        TotalSessions           INTEGER DEFAULT 0,
                        TotalRevenue            REAL DEFAULT 0.0,
                        TotalDiscount           REAL DEFAULT 0.0,
                        TotalPending            REAL DEFAULT 0.0,
                        CashPayments            REAL DEFAULT 0.0,
                        CardPayments            REAL DEFAULT 0.0,
                        DigitalPayments         REAL DEFAULT 0.0,
                        NetProfit               REAL DEFAULT 0.0,
                        GeneratedByUserId       INTEGER,
                        CreatedAt               TEXT NOT NULL DEFAULT (strftime('%Y-%m-%d %H:%M:%S','now','localtime')),
                        TopGame                 TEXT,
                        TopPlayer               TEXT,
                        AverageSessionDuration  INTEGER,
                        FOREIGN KEY (GeneratedByUserId) REFERENCES Users(UserId)
                    );
                    CREATE INDEX IF NOT EXISTS idx_summary_year_month ON MonthlySummary(Year, Month);
                    CREATE INDEX IF NOT EXISTS idx_summary_month ON MonthlySummary(SummaryMonth);";

                using var cmd = new SQLiteCommand(sql, conn, transaction);
                cmd.ExecuteNonQuery();

                transaction.Commit();
                Logger.Log("✅ MonthlySummary table initialized successfully");
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                Logger.Log($"❌ Error initializing MonthlySummary table: {ex.Message}");
                throw;
            }
        }

        // ─── READ (Sync) ───
        public MonthlySummaryModel? GetByMonth(int year, int month)
        {
            try
            {
                using var conn = OpenConnection();
                const string sql = @"
                    SELECT MonthlySummaryId, Year, Month, SummaryMonth, TotalSessions,
                           TotalRevenue, TotalDiscount, TotalPending, CashPayments,
                           CardPayments, DigitalPayments, NetProfit, GeneratedByUserId,
                           CreatedAt, TopGame, TopPlayer, AverageSessionDuration
                    FROM MonthlySummary
                    WHERE Year = @year AND Month = @month
                    LIMIT 1";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@year", year);
                cmd.Parameters.AddWithValue("@month", month);
                using var reader = cmd.ExecuteReader();
                return reader.Read() ? MapMonthlySummary(reader) : null;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetByMonth({year}-{month}): {ex.Message}");
                return null;
            }
        }

        public MonthlySummaryModel? GetByMonth(string yearMonth)
        {
            if (string.IsNullOrWhiteSpace(yearMonth)) return null;
            try
            {
                using var conn = OpenConnection();
                const string sql = @"
                    SELECT MonthlySummaryId, Year, Month, SummaryMonth, TotalSessions,
                           TotalRevenue, TotalDiscount, TotalPending, CashPayments,
                           CardPayments, DigitalPayments, NetProfit, GeneratedByUserId,
                           CreatedAt, TopGame, TopPlayer, AverageSessionDuration
                    FROM MonthlySummary
                    WHERE SummaryMonth = @yearMonth
                    LIMIT 1";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@yearMonth", yearMonth);
                using var reader = cmd.ExecuteReader();
                return reader.Read() ? MapMonthlySummary(reader) : null;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetByMonth({yearMonth}): {ex.Message}");
                return null;
            }
        }

        public List<MonthlySummaryModel> GetByYear(int year)
        {
            var list = new List<MonthlySummaryModel>();
            try
            {
                using var conn = OpenConnection();
                const string sql = @"
                    SELECT MonthlySummaryId, Year, Month, SummaryMonth, TotalSessions,
                           TotalRevenue, TotalDiscount, TotalPending, CashPayments,
                           CardPayments, DigitalPayments, NetProfit, GeneratedByUserId,
                           CreatedAt, TopGame, TopPlayer, AverageSessionDuration
                    FROM MonthlySummary
                    WHERE Year = @year
                    ORDER BY Month DESC";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@year", year);
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(MapMonthlySummary(reader));
                }
                return list;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetByYear({year}): {ex.Message}");
                return list;
            }
        }

        public List<MonthlySummaryModel> GetByDateRange(DateTime from, DateTime to)
        {
            var list = new List<MonthlySummaryModel>();
            try
            {
                using var conn = OpenConnection();
                const string sql = @"
                    SELECT MonthlySummaryId, Year, Month, SummaryMonth, TotalSessions,
                           TotalRevenue, TotalDiscount, TotalPending, CashPayments,
                           CardPayments, DigitalPayments, NetProfit, GeneratedByUserId,
                           CreatedAt, TopGame, TopPlayer, AverageSessionDuration
                    FROM MonthlySummary
                    WHERE SummaryMonth BETWEEN @from AND @to
                    ORDER BY Year DESC, Month DESC";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@from", from.ToString("yyyy-MM"));
                cmd.Parameters.AddWithValue("@to", to.ToString("yyyy-MM"));
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(MapMonthlySummary(reader));
                }
                return list;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetByDateRange({from:yyyy-MM} - {to:yyyy-MM}): {ex.Message}");
                return list;
            }
        }

        public List<MonthlySummaryModel> GetAll()
        {
            var list = new List<MonthlySummaryModel>();
            try
            {
                using var conn = OpenConnection();
                const string sql = @"
                    SELECT MonthlySummaryId, Year, Month, SummaryMonth, TotalSessions,
                           TotalRevenue, TotalDiscount, TotalPending, CashPayments,
                           CardPayments, DigitalPayments, NetProfit, GeneratedByUserId,
                           CreatedAt, TopGame, TopPlayer, AverageSessionDuration
                    FROM MonthlySummary
                    ORDER BY Year DESC, Month DESC";

                using var cmd = new SQLiteCommand(sql, conn);
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(MapMonthlySummary(reader));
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
        public async Task<MonthlySummaryModel?> GetByMonthAsync(int year, int month, CancellationToken ct = default)
        {
            try
            {
                using var conn = await OpenConnectionAsync(ct);
                const string sql = @"
                    SELECT MonthlySummaryId, Year, Month, SummaryMonth, TotalSessions,
                           TotalRevenue, TotalDiscount, TotalPending, CashPayments,
                           CardPayments, DigitalPayments, NetProfit, GeneratedByUserId,
                           CreatedAt, TopGame, TopPlayer, AverageSessionDuration
                    FROM MonthlySummary
                    WHERE Year = @year AND Month = @month
                    LIMIT 1";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@year", year);
                cmd.Parameters.AddWithValue("@month", month);
                using var reader = await cmd.ExecuteReaderAsync(ct);
                return reader.Read() ? MapMonthlySummary(reader) : null;
            }
            catch (OperationCanceledException) { return null; }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetByMonthAsync({year}-{month}): {ex.Message}");
                return null;
            }
        }

        public async Task<MonthlySummaryModel?> GetByMonthAsync(string yearMonth, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(yearMonth)) return null;
            try
            {
                using var conn = await OpenConnectionAsync(ct);
                const string sql = @"
                    SELECT MonthlySummaryId, Year, Month, SummaryMonth, TotalSessions,
                           TotalRevenue, TotalDiscount, TotalPending, CashPayments,
                           CardPayments, DigitalPayments, NetProfit, GeneratedByUserId,
                           CreatedAt, TopGame, TopPlayer, AverageSessionDuration
                    FROM MonthlySummary
                    WHERE SummaryMonth = @yearMonth
                    LIMIT 1";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@yearMonth", yearMonth);
                using var reader = await cmd.ExecuteReaderAsync(ct);
                return reader.Read() ? MapMonthlySummary(reader) : null;
            }
            catch (OperationCanceledException) { return null; }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetByMonthAsync({yearMonth}): {ex.Message}");
                return null;
            }
        }

        public async Task<List<MonthlySummaryModel>> GetByYearAsync(int year, CancellationToken ct = default)
        {
            var list = new List<MonthlySummaryModel>();
            try
            {
                using var conn = await OpenConnectionAsync(ct);
                const string sql = @"
                    SELECT MonthlySummaryId, Year, Month, SummaryMonth, TotalSessions,
                           TotalRevenue, TotalDiscount, TotalPending, CashPayments,
                           CardPayments, DigitalPayments, NetProfit, GeneratedByUserId,
                           CreatedAt, TopGame, TopPlayer, AverageSessionDuration
                    FROM MonthlySummary
                    WHERE Year = @year
                    ORDER BY Month DESC";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@year", year);
                using var reader = await cmd.ExecuteReaderAsync(ct);
                while (await reader.ReadAsync(ct))
                {
                    list.Add(MapMonthlySummary(reader));
                }
                return list;
            }
            catch (OperationCanceledException) { return list; }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetByYearAsync({year}): {ex.Message}");
                return list;
            }
        }

        public async Task<List<MonthlySummaryModel>> GetByDateRangeAsync(DateTime from, DateTime to, CancellationToken ct = default)
        {
            var list = new List<MonthlySummaryModel>();
            try
            {
                using var conn = await OpenConnectionAsync(ct);
                const string sql = @"
                    SELECT MonthlySummaryId, Year, Month, SummaryMonth, TotalSessions,
                           TotalRevenue, TotalDiscount, TotalPending, CashPayments,
                           CardPayments, DigitalPayments, NetProfit, GeneratedByUserId,
                           CreatedAt, TopGame, TopPlayer, AverageSessionDuration
                    FROM MonthlySummary
                    WHERE SummaryMonth BETWEEN @from AND @to
                    ORDER BY Year DESC, Month DESC";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@from", from.ToString("yyyy-MM"));
                cmd.Parameters.AddWithValue("@to", to.ToString("yyyy-MM"));
                using var reader = await cmd.ExecuteReaderAsync(ct);
                while (await reader.ReadAsync(ct))
                {
                    list.Add(MapMonthlySummary(reader));
                }
                return list;
            }
            catch (OperationCanceledException) { return list; }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetByDateRangeAsync({from:yyyy-MM} - {to:yyyy-MM}): {ex.Message}");
                return list;
            }
        }

        public async Task<List<MonthlySummaryModel>> GetAllAsync(CancellationToken ct = default)
        {
            var list = new List<MonthlySummaryModel>();
            try
            {
                using var conn = await OpenConnectionAsync(ct);
                const string sql = @"
                    SELECT MonthlySummaryId, Year, Month, SummaryMonth, TotalSessions,
                           TotalRevenue, TotalDiscount, TotalPending, CashPayments,
                           CardPayments, DigitalPayments, NetProfit, GeneratedByUserId,
                           CreatedAt, TopGame, TopPlayer, AverageSessionDuration
                    FROM MonthlySummary
                    ORDER BY Year DESC, Month DESC";

                using var cmd = new SQLiteCommand(sql, conn);
                using var reader = await cmd.ExecuteReaderAsync(ct);
                while (await reader.ReadAsync(ct))
                {
                    list.Add(MapMonthlySummary(reader));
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
        public bool AddOrUpdate(MonthlySummaryModel summary)
        {
            if (summary == null) return false;
            if (string.IsNullOrWhiteSpace(summary.SummaryMonth)) return false;

            try
            {
                using var conn = OpenConnection();
                // ★ استعلام UPSERT (SQLite) - إذا كان الشهر موجوداً يُحدّث، وإلا يُدرج
                const string sql = @"
                    INSERT INTO MonthlySummary
                        (Year, Month, SummaryMonth, TotalSessions, TotalRevenue,
                         TotalDiscount, TotalPending, CashPayments, CardPayments,
                         DigitalPayments, NetProfit, GeneratedByUserId, CreatedAt,
                         TopGame, TopPlayer, AverageSessionDuration)
                    VALUES
                        (@year, @month, @summaryMonth, @sessions, @revenue,
                         @discount, @pending, @cash, @card, @digital,
                         @profit, @userId, strftime('%Y-%m-%d %H:%M:%S','now','localtime'),
                         @topGame, @topPlayer, @avgDuration)
                    ON CONFLICT(SummaryMonth) DO UPDATE SET
                        TotalSessions = @sessions,
                        TotalRevenue = @revenue,
                        TotalDiscount = @discount,
                        TotalPending = @pending,
                        CashPayments = @cash,
                        CardPayments = @card,
                        DigitalPayments = @digital,
                        NetProfit = @profit,
                        GeneratedByUserId = @userId,
                        CreatedAt = strftime('%Y-%m-%d %H:%M:%S','now','localtime'),
                        TopGame = @topGame,
                        TopPlayer = @topPlayer,
                        AverageSessionDuration = @avgDuration;";

                using var cmd = new SQLiteCommand(sql, conn);
                BindMonthlySummary(cmd, summary);
                return cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ AddOrUpdate({summary.SummaryMonth}): {ex.Message}");
                return false;
            }
        }

        public bool DeleteByMonth(int year, int month)
        {
            try
            {
                using var conn = OpenConnection();
                const string sql = "DELETE FROM MonthlySummary WHERE Year = @year AND Month = @month";
                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@year", year);
                cmd.Parameters.AddWithValue("@month", month);
                return cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ DeleteByMonth({year}-{month}): {ex.Message}");
                return false;
            }
        }

        public bool DeleteByMonth(string yearMonth)
        {
            if (string.IsNullOrWhiteSpace(yearMonth)) return false;
            try
            {
                using var conn = OpenConnection();
                const string sql = "DELETE FROM MonthlySummary WHERE SummaryMonth = @yearMonth";
                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@yearMonth", yearMonth);
                return cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ DeleteByMonth({yearMonth}): {ex.Message}");
                return false;
            }
        }

        // ─── WRITE (Async) ───
        public async Task<bool> AddOrUpdateAsync(MonthlySummaryModel summary, CancellationToken ct = default)
        {
            if (summary == null) return false;
            if (string.IsNullOrWhiteSpace(summary.SummaryMonth)) return false;

            try
            {
                using var conn = await OpenConnectionAsync(ct);
                const string sql = @"
                    INSERT INTO MonthlySummary
                        (Year, Month, SummaryMonth, TotalSessions, TotalRevenue,
                         TotalDiscount, TotalPending, CashPayments, CardPayments,
                         DigitalPayments, NetProfit, GeneratedByUserId, CreatedAt,
                         TopGame, TopPlayer, AverageSessionDuration)
                    VALUES
                        (@year, @month, @summaryMonth, @sessions, @revenue,
                         @discount, @pending, @cash, @card, @digital,
                         @profit, @userId, strftime('%Y-%m-%d %H:%M:%S','now','localtime'),
                         @topGame, @topPlayer, @avgDuration)
                    ON CONFLICT(SummaryMonth) DO UPDATE SET
                        TotalSessions = @sessions,
                        TotalRevenue = @revenue,
                        TotalDiscount = @discount,
                        TotalPending = @pending,
                        CashPayments = @cash,
                        CardPayments = @card,
                        DigitalPayments = @digital,
                        NetProfit = @profit,
                        GeneratedByUserId = @userId,
                        CreatedAt = strftime('%Y-%m-%d %H:%M:%S','now','localtime'),
                        TopGame = @topGame,
                        TopPlayer = @topPlayer,
                        AverageSessionDuration = @avgDuration;";

                using var cmd = new SQLiteCommand(sql, conn);
                BindMonthlySummary(cmd, summary);
                return await cmd.ExecuteNonQueryAsync(ct) > 0;
            }
            catch (OperationCanceledException) { return false; }
            catch (Exception ex)
            {
                Logger.Log($"❌ AddOrUpdateAsync({summary.SummaryMonth}): {ex.Message}");
                return false;
            }
        }

        public async Task<bool> DeleteByMonthAsync(int year, int month, CancellationToken ct = default)
        {
            try
            {
                using var conn = await OpenConnectionAsync(ct);
                const string sql = "DELETE FROM MonthlySummary WHERE Year = @year AND Month = @month";
                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@year", year);
                cmd.Parameters.AddWithValue("@month", month);
                return await cmd.ExecuteNonQueryAsync(ct) > 0;
            }
            catch (OperationCanceledException) { return false; }
            catch (Exception ex)
            {
                Logger.Log($"❌ DeleteByMonthAsync({year}-{month}): {ex.Message}");
                return false;
            }
        }

        public async Task<bool> DeleteByMonthAsync(string yearMonth, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(yearMonth)) return false;
            try
            {
                using var conn = await OpenConnectionAsync(ct);
                const string sql = "DELETE FROM MonthlySummary WHERE SummaryMonth = @yearMonth";
                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@yearMonth", yearMonth);
                return await cmd.ExecuteNonQueryAsync(ct) > 0;
            }
            catch (OperationCanceledException) { return false; }
            catch (Exception ex)
            {
                Logger.Log($"❌ DeleteByMonthAsync({yearMonth}): {ex.Message}");
                return false;
            }
        }

        // ─── PRIVATE HELPERS ───

        private static bool ValidateSummary(MonthlySummaryModel s)
        {
            if (s == null) return false;
            if (s.Year < 2000 || s.Year > 2100) return false;
            if (s.Month < 1 || s.Month > 12) return false;
            if (string.IsNullOrWhiteSpace(s.SummaryMonth)) return false;
            if (s.TotalRevenue < 0) return false;
            if (s.NetProfit < 0) return false;
            return true;
        }

        private static MonthlySummaryModel MapMonthlySummary(DbDataReader r) => new()
        {
            MonthlySummaryId = r.GetInt32(r.GetOrdinal("MonthlySummaryId")),
            Year = r.GetInt32(r.GetOrdinal("Year")),
            Month = r.GetInt32(r.GetOrdinal("Month")),
            SummaryMonth = r.GetString(r.GetOrdinal("SummaryMonth")),
            TotalSessions = r.GetInt32(r.GetOrdinal("TotalSessions")),
            TotalRevenue = r.GetDecimal(r.GetOrdinal("TotalRevenue")),
            TotalDiscount = r.GetDecimal(r.GetOrdinal("TotalDiscount")),
            TotalPending = r.GetDecimal(r.GetOrdinal("TotalPending")),
            CashPayments = r.GetDecimal(r.GetOrdinal("CashPayments")),
            CardPayments = r.GetDecimal(r.GetOrdinal("CardPayments")),
            DigitalPayments = r.GetDecimal(r.GetOrdinal("DigitalPayments")),
            NetProfit = r.GetDecimal(r.GetOrdinal("NetProfit")),
            GeneratedByUserId = r.IsDBNull(r.GetOrdinal("GeneratedByUserId")) ? null : r.GetInt32(r.GetOrdinal("GeneratedByUserId")),
            CreatedAt = DateTime.Parse(r.GetString(r.GetOrdinal("CreatedAt"))),
            TopGame = r.IsDBNull(r.GetOrdinal("TopGame")) ? null : r.GetString(r.GetOrdinal("TopGame")),
            TopPlayer = r.IsDBNull(r.GetOrdinal("TopPlayer")) ? null : r.GetString(r.GetOrdinal("TopPlayer")),
            AverageSessionDuration = r.GetInt32(r.GetOrdinal("AverageSessionDuration"))
        };

        private static void BindMonthlySummary(SQLiteCommand cmd, MonthlySummaryModel s)
        {
            cmd.Parameters.AddWithValue("@year", s.Year);
            cmd.Parameters.AddWithValue("@month", s.Month);
            cmd.Parameters.AddWithValue("@summaryMonth", s.SummaryMonth);
            cmd.Parameters.AddWithValue("@sessions", s.TotalSessions);
            cmd.Parameters.AddWithValue("@revenue", s.TotalRevenue);
            cmd.Parameters.AddWithValue("@discount", s.TotalDiscount);
            cmd.Parameters.AddWithValue("@pending", s.TotalPending);
            cmd.Parameters.AddWithValue("@cash", s.CashPayments);
            cmd.Parameters.AddWithValue("@card", s.CardPayments);
            cmd.Parameters.AddWithValue("@digital", s.DigitalPayments);
            cmd.Parameters.AddWithValue("@profit", s.NetProfit);
            cmd.Parameters.AddWithValue("@userId", (object?)s.GeneratedByUserId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@topGame", (object?)s.TopGame ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@topPlayer", (object?)s.TopPlayer ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@avgDuration", s.AverageSessionDuration);
        }
    }
}