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
    public sealed class Reports_DA : DbUtilities, IReportRepository
    {
        // ══════════════════════════════════════════════════════════
        // SYNC - Views (قراءة سريعة من الـ Views)
        // ══════════════════════════════════════════════════════════

        public List<LatestSessionReportModel> GetLatestSessions(int count = 20)
        {
            var list = new List<LatestSessionReportModel>();
            try
            {
                using var conn = OpenConnection();
                const string sql = "SELECT * FROM vw_LatestSessions LIMIT @count";
                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@count", count);
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(MapLatestSession(reader));
                }
                return list;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetLatestSessions: {ex.Message}");
                return list;
            }
        }

        public List<RevenueByGameTypeReportModel> GetRevenueByGameTypeToday()
        {
            var list = new List<RevenueByGameTypeReportModel>();
            try
            {
                using var conn = OpenConnection();
                const string sql = "SELECT * FROM vw_RevenueByGameType";
                using var cmd = new SQLiteCommand(sql, conn);
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(MapRevenueByGameType(reader));
                }
                return list;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetRevenueByGameTypeToday: {ex.Message}");
                return list;
            }
        }

        public List<PlayerPerformanceReportModel> GetPlayerPerformance()
        {
            var list = new List<PlayerPerformanceReportModel>();
            try
            {
                using var conn = OpenConnection();
                const string sql = "SELECT * FROM vw_PlayerPerformance";
                using var cmd = new SQLiteCommand(sql, conn);
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(MapPlayerPerformance(reader));
                }
                return list;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetPlayerPerformance: {ex.Message}");
                return list;
            }
        }

        public List<TableStatusReportModel> GetTableStatus()
        {
            var list = new List<TableStatusReportModel>();
            try
            {
                using var conn = OpenConnection();
                const string sql = "SELECT * FROM vw_TableStatus";
                using var cmd = new SQLiteCommand(sql, conn);
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(MapTableStatus(reader));
                }
                return list;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetTableStatus: {ex.Message}");
                return list;
            }
        }

        // ══════════════════════════════════════════════════════════
        // SYNC - Reports (استعلامات مباشرة للتقارير التفصيلية)
        // ══════════════════════════════════════════════════════════

        /// <summary>
        /// جلب تفاصيل الجلسات في نطاق تاريخي
        /// </summary>
        public DataTable GetSessionsByDateRange(DateTime from, DateTime to)
        {
            try
            {
                var dt = new DataTable();
                using var conn = OpenConnection();
                const string sql = @"
                    SELECT s.Id AS 'رقم الجلسة', s.PlayerName AS 'اللاعب',
                           s.SessionStartTime AS 'البداية', s.SessionEndTime AS 'النهاية',
                           s.DurationSeconds AS 'المدة بالثواني', s.HourlyRate AS 'سعر الساعة',
                           s.TotalFees AS 'الإجمالي', s.DiscountAmount AS 'الخصم',
                           s.NetAmount AS 'الصافي', s.PaymentStatus AS 'حالة الدفع',
                           COALESCE(t.TableName, '') AS 'الطاولة',
                           COALESCE(gt.Name, 'غير مصنف') AS 'اللعبة'
                    FROM Sessions s
                    LEFT JOIN GameTables t ON s.GameTableId = t.Id
                    LEFT JOIN GameTypes gt ON t.GameTypeId = gt.Id
                    WHERE DATE(s.SessionStartTime) BETWEEN DATE(@from) AND DATE(@to)
                    ORDER BY s.SessionStartTime DESC";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@from", from.ToString("yyyy-MM-dd"));
                cmd.Parameters.AddWithValue("@to", to.ToString("yyyy-MM-dd"));
                using var adapter = new SQLiteDataAdapter(cmd);
                adapter.Fill(dt);
                return dt;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetSessionsByDateRange({from:yyyy-MM-dd} - {to:yyyy-MM-dd}): {ex.Message}");
                return new DataTable();
            }
        }

        /// <summary>
        /// جلب تفاصيل الإيرادات اليومية في نطاق تاريخي - تُرجع DataTable
        /// </summary>
        public DataTable GetRevenueByDateRange(DateTime from, DateTime to)
        {
            try
            {
                var dt = new DataTable();
                using var conn = OpenConnection();
                const string sql = @"
                    SELECT DATE(s.SessionStartTime) AS Date,
                           COUNT(s.Id) AS Sessions,
                           ROUND(SUM(s.NetAmount), 2) AS TotalRevenue,
                           ROUND(SUM(s.DiscountAmount), 2) AS TotalDiscount,
                           ROUND(AVG(s.NetAmount), 2) AS AverageRevenue
                    FROM Sessions s
                    WHERE DATE(s.SessionStartTime) BETWEEN DATE(@from) AND DATE(@to)
                      AND s.IsCancelled = 0 AND s.PaymentStatus='Paid'
                    GROUP BY DATE(s.SessionStartTime)
                    ORDER BY Date DESC";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@from", from.ToString("yyyy-MM-dd"));
                cmd.Parameters.AddWithValue("@to", to.ToString("yyyy-MM-dd"));
                using var adapter = new SQLiteDataAdapter(cmd);
                adapter.Fill(dt);
                return dt;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetRevenueByDateRange({from:yyyy-MM-dd} - {to:yyyy-MM-dd}): {ex.Message}");
                return new DataTable();
            }
        }

        /// <summary>
        /// جلب الإجمالي الكلي للإيرادات في نطاق تاريخي - تُرجع decimal
        /// </summary>
        public decimal GetTotalRevenueByDateRange(DateTime from, DateTime to)
        {
            NormalizeDateRange(ref from, ref to);
            try
            {
                using var conn = OpenConnection();
                const string sql = @"
                    SELECT COALESCE(SUM(NetAmount), 0)
                    FROM Sessions
                    WHERE DATE(SessionStartTime) BETWEEN DATE(@from) AND DATE(@to)
                      AND IsCancelled = 0 AND PaymentStatus = 'Paid'";
                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@from", from.ToString("yyyy-MM-dd"));
                cmd.Parameters.AddWithValue("@to", to.ToString("yyyy-MM-dd"));
                var result = cmd.ExecuteScalar();
                return Convert.ToDecimal(result ?? 0);
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetTotalRevenueByDateRange: {ex.Message}");
                return 0;
            }
        }

        /// <summary>
        /// إحصائيات الإيرادات حسب نوع اللعبة (باستخدام العلاقات)
        /// </summary>
        public DataTable GetRevenueByGameType()
        {
            try
            {
                using var conn = OpenConnection();
                const string sql = @"
                                    SELECT COALESCE(gt.Name, 'غير مصنف') AS 'اللعبة',
                                           COUNT(s.Id) AS 'الجلسات',
                                           ROUND(SUM(s.NetAmount), 2) AS 'الإيراد',
                                           ROUND(AVG(s.NetAmount), 2) AS 'متوسط الجلسة'
                                    FROM Sessions s
                                    LEFT JOIN GameTables t ON s.GameTableId = t.Id
                                    LEFT JOIN GameTypes gt ON t.GameTypeId = gt.Id
                                    WHERE s.IsCancelled = 0 AND s.PaymentStatus = 'Paid'
                                    GROUP BY COALESCE(gt.Name, 'غير مصنف')
                                    ORDER BY SUM(s.NetAmount) DESC";

                var dt = new DataTable();
                using var adapter = new SQLiteDataAdapter(new SQLiteCommand(sql, conn));
                adapter.Fill(dt);
                return dt;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetRevenueByGameType: {ex.Message}");
                return new DataTable();
            }
        }

        /// <summary>
        /// إيرادات يومية — آخر N يوم
        /// </summary>
        public DataTable GetDailyRevenue(int days = 30)
        {
            days = Math.Max(1, Math.Min(days, 365));
            try
            {
                using var conn = OpenConnection();
                const string sql = @"
                                    SELECT DATE(SessionStartTime) AS 'التاريخ',
                                           COUNT(*) AS 'الجلسات',
                                           ROUND(SUM(NetAmount), 2) AS 'الإيراد'
                                    FROM Sessions
                                    WHERE SessionStartTime >= DATE('now', @offset, 'localtime')
                                      AND IsCancelled = 0
                                      AND PaymentStatus = 'Paid'
                                    GROUP BY DATE(SessionStartTime)
                                    ORDER BY DATE(SessionStartTime) DESC";
                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@offset", $"-{days} days");
                var dt = new DataTable();
                using var adapter = new SQLiteDataAdapter(cmd);
                adapter.Fill(dt);
                return dt;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetDailyRevenue: {ex.Message}");
                return new DataTable();
            }
        }

        /// <summary>
        /// إيرادات شهرية
        /// </summary>
        public DataTable GetMonthlyRevenue()
        {
            try
            {
                using var conn = OpenConnection();
                const string sql = @"
                    SELECT strftime('%Y-%m', SessionStartTime) AS 'الشهر',
                           COUNT(*) AS 'الجلسات',
                           ROUND(SUM(NetAmount), 2) AS 'الإيراد',
                           ROUND(AVG(NetAmount), 2) AS 'متوسط الجلسة'
                    FROM Sessions
                    WHERE IsCancelled = 0 AND PaymentStatus = 'Paid'
                    GROUP BY strftime('%Y-%m', SessionStartTime)
                    ORDER BY strftime('%Y-%m', SessionStartTime) DESC";
                var dt = new DataTable();
                using var adapter = new SQLiteDataAdapter(new SQLiteCommand(sql, conn));
                adapter.Fill(dt);
                return dt;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetMonthlyRevenue: {ex.Message}");
                return new DataTable();
            }
        }

        /// <summary>
        /// تقرير الترابيزة الأكثر استخداماً
        /// </summary>
        public DataTable GetTableStats()
        {
            try
            {
                using var conn = OpenConnection();
                const string sql = @"
                    SELECT t.TableName AS 'الطاولة',
                           COUNT(s.Id) AS 'الجلسات',
                           ROUND(SUM(s.NetAmount), 2) AS 'الإيراد',
                           ROUND(AVG(s.NetAmount), 2) AS 'متوسط الجلسة',
                           ROUND(AVG(s.DurationSeconds) / 60.0, 1) AS 'متوسط الدقائق',
                           MAX(s.PlayerName) AS 'آخر لاعب'
                    FROM Sessions s
                    INNER JOIN GameTables t ON s.GameTableId = t.Id
                    WHERE s.IsCancelled = 0 AND s.PaymentStatus = 'Paid'
                    GROUP BY t.TableName
                    ORDER BY COUNT(s.Id) DESC";
                var dt = new DataTable();
                using var adapter = new SQLiteDataAdapter(new SQLiteCommand(sql, conn));
                adapter.Fill(dt);
                return dt;
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetTableStats: {ex.Message}");
                return new DataTable();
            }
        }

        public int GetTotalTablesCount()
        {
            try
            {
                using var conn = OpenConnection();
                const string sql = "SELECT COUNT(*) FROM GameTables";
                using var cmd = new SQLiteCommand(sql, conn);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetTotalTablesCount: {ex.Message}");
                return 0;
            }
        }

      

        // ══════════════════════════════════════════════════════════
        // SYNC - Analytics (دوال مساعدة للتحليلات السريعة)
        // ══════════════════════════════════════════════════════════

        public int GetAverageSessionDuration()
        {
            try
            {
                using var conn = OpenConnection();
                const string sql = @"
                    SELECT COALESCE(AVG(DurationSeconds), 0)
                    FROM Sessions
                    WHERE SessionEndTime IS NOT NULL
                      AND IsCancelled = 0
                      AND PaymentStatus = 'Paid'";
                using var cmd = new SQLiteCommand(sql, conn);
                var result = cmd.ExecuteScalar();
                return Convert.ToInt32(result ?? 0);
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetAverageSessionDuration: {ex.Message}");
                return 1800;
            }
        }

        public int GetAvailableTablesCount()
        {
            try
            {
                using var conn = OpenConnection();
                const string sql = "SELECT COUNT(*) FROM GameTables WHERE IsAvailable = 1";
                using var cmd = new SQLiteCommand(sql, conn);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetAvailableTablesCount: {ex.Message}");
                return 1;
            }
        }

        //الإيراد يتحسب من الفلوس اللي اتحصّلت فعلًا في جدول الدفعات، مش من مبلغ الجلسة قبل الدفع
        public decimal GetTodayRevenue()
        {
            try
            {
                using var conn = OpenConnection();
                const string sql = @"
                    SELECT COALESCE(SUM(Amount),0) 
                    FROM Payments 
                    WHERE Status='Completed' AND DATE(PaymentDate)=DATE('now','localtime')";
                using var cmd = new SQLiteCommand(sql, conn);
                var result = cmd.ExecuteScalar();
                return Convert.ToDecimal(result ?? 0);
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetTodayRevenue: {ex.Message}");
                return 0;
            }
        }

        public decimal GetTotalRevenue()
        {
            try
            {
                using var conn = OpenConnection();
                const string sql = "SELECT COALESCE(SUM(Amount),0) FROM Payments WHERE Status='Completed'";
                using var cmd = new SQLiteCommand(sql, conn);
                var result = cmd.ExecuteScalar();
                return Convert.ToDecimal(result ?? 0);
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetTotalRevenue: {ex.Message}");
                return 0;
            }
        }

        // ══════════════════════════════════════════════════════════
        // ASYNC (مع CancellationToken)
        // ══════════════════════════════════════════════════════════

        public async Task<List<LatestSessionReportModel>> GetLatestSessionsAsync(int count = 20, CancellationToken ct = default)
        {
            var list = new List<LatestSessionReportModel>();
            try
            {
                using var conn = await OpenConnectionAsync(ct);
                const string sql = "SELECT * FROM vw_LatestSessions LIMIT @count";
                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@count", count);
                using var reader = await cmd.ExecuteReaderAsync(ct);
                while (await reader.ReadAsync(ct))
                {
                    list.Add(MapLatestSession(reader));
                }
                return list;
            }
            catch (OperationCanceledException) { return list; }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetLatestSessionsAsync: {ex.Message}");
                return list;
            }
        }

        public async Task<List<RevenueByGameTypeReportModel>> GetRevenueByGameTypeTodayAsync(CancellationToken ct = default)
        {
            var list = new List<RevenueByGameTypeReportModel>();
            try
            {
                using var conn = await OpenConnectionAsync(ct);
                const string sql = "SELECT * FROM vw_RevenueByGameType";
                using var cmd = new SQLiteCommand(sql, conn);
                using var reader = await cmd.ExecuteReaderAsync(ct);
                while (await reader.ReadAsync(ct))
                {
                    list.Add(MapRevenueByGameType(reader));
                }
                return list;
            }
            catch (OperationCanceledException) { return list; }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetRevenueByGameTypeTodayAsync: {ex.Message}");
                return list;
            }
        }

        public async Task<List<PlayerPerformanceReportModel>> GetPlayerPerformanceAsync(CancellationToken ct = default)
        {
            var list = new List<PlayerPerformanceReportModel>();
            try
            {
                using var conn = await OpenConnectionAsync(ct);
                const string sql = "SELECT * FROM vw_PlayerPerformance";
                using var cmd = new SQLiteCommand(sql, conn);
                using var reader = await cmd.ExecuteReaderAsync(ct);
                while (await reader.ReadAsync(ct))
                {
                    list.Add(MapPlayerPerformance(reader));
                }
                return list;
            }
            catch (OperationCanceledException) { return list; }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetPlayerPerformanceAsync: {ex.Message}");
                return list;
            }
        }

        public async Task<List<TableStatusReportModel>> GetTableStatusAsync(CancellationToken ct = default)
        {
            var list = new List<TableStatusReportModel>();
            try
            {
                using var conn = await OpenConnectionAsync(ct);
                const string sql = "SELECT * FROM vw_TableStatus";
                using var cmd = new SQLiteCommand(sql, conn);
                using var reader = await cmd.ExecuteReaderAsync(ct);
                while (await reader.ReadAsync(ct))
                {
                    list.Add(MapTableStatus(reader));
                }
                return list;
            }
            catch (OperationCanceledException) { return list; }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetTableStatusAsync: {ex.Message}");
                return list;
            }
        }

        public async Task<DataTable> GetSessionsByDateRangeAsync(DateTime from, DateTime to, CancellationToken ct = default)
        {
            try
            {
                var dt = new DataTable();
                using var conn = await OpenConnectionAsync(ct);
                const string sql = @"
                    SELECT s.Id AS 'رقم الجلسة', s.PlayerName AS 'اللاعب',
                           s.SessionStartTime AS 'البداية', s.SessionEndTime AS 'النهاية',
                           s.DurationSeconds AS 'المدة بالثواني', s.HourlyRate AS 'سعر الساعة',
                           s.TotalFees AS 'الإجمالي', s.DiscountAmount AS 'الخصم',
                           s.NetAmount AS 'الصافي', s.PaymentStatus AS 'حالة الدفع',
                           COALESCE(t.TableName, '') AS 'الطاولة',
                           COALESCE(gt.Name, 'غير مصنف') AS 'اللعبة'
                    FROM Sessions s
                    LEFT JOIN GameTables t ON s.GameTableId = t.Id
                    LEFT JOIN GameTypes gt ON t.GameTypeId = gt.Id
                    WHERE DATE(s.SessionStartTime) BETWEEN DATE(@from) AND DATE(@to)
                    ORDER BY s.SessionStartTime DESC";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@from", from.ToString("yyyy-MM-dd"));
                cmd.Parameters.AddWithValue("@to", to.ToString("yyyy-MM-dd"));
                using var reader = await cmd.ExecuteReaderAsync(ct);
                dt.Load(reader);
                return dt;
            }
            catch (OperationCanceledException) { return new DataTable(); }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetSessionsByDateRangeAsync({from:yyyy-MM-dd} - {to:yyyy-MM-dd}): {ex.Message}");
                return new DataTable();
            }
        }

        public async Task<DataTable> GetRevenueByDateRangeAsync(DateTime from, DateTime to, CancellationToken ct = default)
        {
            try
            {
                var dt = new DataTable();
                using var conn = await OpenConnectionAsync(ct);
                const string sql = @"
                    SELECT DATE(s.SessionStartTime) AS Date,
                           COUNT(s.Id) AS Sessions,
                           ROUND(SUM(s.NetAmount), 2) AS TotalRevenue,
                           ROUND(SUM(s.DiscountAmount), 2) AS TotalDiscount,
                           ROUND(AVG(s.NetAmount), 2) AS AverageRevenue
                    FROM Sessions s
                    WHERE DATE(s.SessionStartTime) BETWEEN DATE(@from) AND DATE(@to)
                      AND s.IsCancelled = 0 AND s.PaymentStatus='Paid'
                    GROUP BY DATE(s.SessionStartTime)
                    ORDER BY Date DESC";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@from", from.ToString("yyyy-MM-dd"));
                cmd.Parameters.AddWithValue("@to", to.ToString("yyyy-MM-dd"));
                using var reader = await cmd.ExecuteReaderAsync(ct);
                dt.Load(reader);
                return dt;
            }
            catch (OperationCanceledException) { return new DataTable(); }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetRevenueByDateRangeAsync({from:yyyy-MM-dd} - {to:yyyy-MM-dd}): {ex.Message}");
                return new DataTable();
            }
        }

        public async Task<decimal> GetTotalRevenueByDateRangeAsync(DateTime from, DateTime to, CancellationToken ct = default)
        {
            NormalizeDateRange(ref from, ref to);
            try
            {
                using var conn = await OpenConnectionAsync(ct);
                const string sql = @"
                    SELECT COALESCE(SUM(NetAmount), 0)
                    FROM Sessions
                    WHERE DATE(SessionStartTime) BETWEEN DATE(@from) AND DATE(@to)
                      AND IsCancelled = 0
                      AND PaymentStatus = 'Paid'";
                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@from", from.ToString("yyyy-MM-dd"));
                cmd.Parameters.AddWithValue("@to", to.ToString("yyyy-MM-dd"));
                var result = await cmd.ExecuteScalarAsync(ct);
                return Convert.ToDecimal(result ?? 0);
            }
            catch (OperationCanceledException) { return 0; }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetTotalRevenueByDateRangeAsync: {ex.Message}");
                return 0;
            }
        }

        public async Task<int> GetTotalTablesCountAsync(CancellationToken ct = default)
        {
            try
            {
                using var conn = await OpenConnectionAsync(ct);
                const string sql = "SELECT COUNT(*) FROM GameTables";
                using var cmd = new SQLiteCommand(sql, conn);
                var result = await cmd.ExecuteScalarAsync(ct);
                return Convert.ToInt32(result);
            }
            catch { return 0; }
        }

        /// <summary>
        /// إحصائيات الإيرادات حسب نوع اللعبة - غير متزامن
        /// </summary>
        public async Task<DataTable> GetRevenueByGameTypeAsync(CancellationToken ct = default)
        {
            try
            {
                using var conn = await OpenConnectionAsync(ct);
                const string sql = @"
                                    SELECT COALESCE(gt.Name, 'غير مصنف') AS 'اللعبة',
                                           COUNT(s.Id) AS 'الجلسات',
                                           ROUND(SUM(s.NetAmount), 2) AS 'الإيراد',
                                           ROUND(AVG(s.NetAmount), 2) AS 'متوسط الجلسة'
                                    FROM Sessions s
                                    LEFT JOIN GameTables t ON s.GameTableId = t.Id
                                    LEFT JOIN GameTypes gt ON t.GameTypeId = gt.Id
                                    WHERE s.IsCancelled = 0 AND s.PaymentStatus = 'Paid'
                                    GROUP BY COALESCE(gt.Name, 'غير مصنف')
                                    ORDER BY SUM(s.NetAmount) DESC";

                using var cmd = new SQLiteCommand(sql, conn);
                var dt = new DataTable();

                using var reader = await cmd.ExecuteReaderAsync(ct);
                dt.Load(reader);

                return dt;
            }
            catch (OperationCanceledException) { return new DataTable(); }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetRevenueByGameTypeAsync: {ex.Message}");
                return new DataTable();
            }
        }

        public async Task<DataTable> GetDailyRevenueAsync(int days = 30, CancellationToken ct = default)
        {
            days = Math.Clamp(days, 1, 365);
            try
            {
                using var conn = await OpenConnectionAsync(ct);
                const string sql = @"
                                    SELECT DATE(SessionStartTime) AS 'التاريخ',
                                           COUNT(*) AS 'الجلسات',
                                           ROUND(SUM(NetAmount), 2) AS 'الإيراد'
                                    FROM Sessions
                                    WHERE SessionStartTime >= DATE('now', @offset, 'localtime')
                                      AND IsCancelled = 0
                                      AND PaymentStatus = 'Paid'
                                    GROUP BY DATE(SessionStartTime)
                                    ORDER BY DATE(SessionStartTime) DESC";
                using var cmd = new SQLiteCommand(sql, conn);
                cmd.Parameters.AddWithValue("@offset", $"-{days} days");                
                using var reader = await cmd.ExecuteReaderAsync(ct);
                var dt = new DataTable();
                dt.Load(reader);
                return dt;
            }
            catch (OperationCanceledException)
            { 
                return new DataTable(); 
            }
            catch (Exception ex)
            {
                Logger.Log($"GetDailyRevenueAsync: {ex.Message}");
                return new DataTable();
            }
        }

        public async Task<DataTable> GetMonthlyRevenueAsync(CancellationToken ct = default)
        {
            try
            {
                using var conn = await OpenConnectionAsync(ct);
                const string sql = @"
                    SELECT strftime('%Y-%m', SessionStartTime) AS 'الشهر',
                           COUNT(*) AS 'الجلسات',
                           ROUND(SUM(NetAmount), 2) AS 'الإيراد',
                           ROUND(AVG(NetAmount), 2) AS 'متوسط الجلسة'
                    FROM Sessions
                    WHERE IsCancelled = 0 AND PaymentStatus = 'Paid'
                    GROUP BY strftime('%Y-%m', SessionStartTime)
                    ORDER BY strftime('%Y-%m', SessionStartTime) DESC";
                using var cmd = new SQLiteCommand(sql, conn);
                var dt = new DataTable();
                using var reader = await cmd.ExecuteReaderAsync(ct);
                dt.Load(reader);
                
                return dt;
            }
            catch (OperationCanceledException) { return new DataTable(); }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetMonthlyRevenueAsync: {ex.Message}");
                return new DataTable();
            }
        }

        public async Task<DataTable> GetTableStatsAsync(CancellationToken ct = default)
        {
            try
            {
                using var conn = await OpenConnectionAsync(ct);
                const string sql = @"
                    SELECT t.TableName AS 'الطاولة',
                           COUNT(s.Id) AS 'الجلسات',
                           ROUND(SUM(s.NetAmount), 2) AS 'الإيراد',
                           ROUND(AVG(s.NetAmount), 2) AS 'متوسط الجلسة',
                           ROUND(AVG(s.DurationSeconds) / 60.0, 1) AS 'متوسط الدقائق',
                           MAX(s.PlayerName) AS 'آخر لاعب'
                    FROM Sessions s
                    INNER JOIN GameTables t ON s.GameTableId = t.Id
                    WHERE s.IsCancelled = 0 AND s.PaymentStatus = 'Paid'
                    GROUP BY t.TableName
                    ORDER BY COUNT(s.Id) DESC";
                using var cmd = new SQLiteCommand(sql, conn);
                var dt = new DataTable();
                using var reader = await cmd.ExecuteReaderAsync(ct);
                dt.Load(reader);
                return dt;
            }
            catch (OperationCanceledException) { return new DataTable(); }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetTableStatsAsync: {ex.Message}");
                return new DataTable();
            }
        }

        public async Task<int> GetAverageSessionDurationAsync(CancellationToken ct = default)
        {
            try
            {
                using var conn = await OpenConnectionAsync(ct);
                const string sql = @"
                    SELECT COALESCE(AVG(DurationSeconds), 0)
                    FROM Sessions
                    WHERE SessionEndTime IS NOT NULL
                      AND IsCancelled = 0
                      AND PaymentStatus = 'Paid'";
                using var cmd = new SQLiteCommand(sql, conn);
                var result = await cmd.ExecuteScalarAsync(ct);
                return Convert.ToInt32(result ?? 0);
            }
            catch (OperationCanceledException) { return 1800; }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetAverageSessionDurationAsync: {ex.Message}");
                return 1800;
            }
        }

        public async Task<int> GetAvailableTablesCountAsync(CancellationToken ct = default)
        {
            try
            {
                using var conn = await OpenConnectionAsync(ct);
                const string sql = "SELECT COUNT(*) FROM GameTables WHERE IsAvailable = 1";
                using var cmd = new SQLiteCommand(sql, conn);
                var result = await cmd.ExecuteScalarAsync(ct);
                return Convert.ToInt32(result);
            }
            catch (OperationCanceledException) { return 1; }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetAvailableTablesCountAsync: {ex.Message}");
                return 1;
            }
        }

        public async Task<decimal> GetTodayRevenueAsync(CancellationToken ct = default)
        {
            try
            {
                using var conn = await OpenConnectionAsync(ct);
                const string sql = @"
                    SELECT COALESCE(SUM(Amount),0) 
                    FROM Payments 
                    WHERE Status='Completed' AND DATE(PaymentDate)=DATE('now','localtime')";
                using var cmd = new SQLiteCommand(sql, conn);
                var result = await cmd.ExecuteScalarAsync(ct);
                return Convert.ToDecimal(result ?? 0);
            }
            catch (OperationCanceledException) { return 0; }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetTodayRevenueAsync: {ex.Message}");
                return 0;
            }
        }

        public async Task<decimal> GetTotalRevenueAsync(CancellationToken ct = default)
        {
            try
            {
                using var conn = await OpenConnectionAsync(ct);
                const string sql = "SELECT COALESCE(SUM(Amount), 0) FROM Payments WHERE Status = 'Completed'";
                using var cmd = new SQLiteCommand(sql, conn);
                var result = await cmd.ExecuteScalarAsync(ct);
                return Convert.ToDecimal(result ?? 0);
            }
            catch (OperationCanceledException) { return 0; }
            catch (Exception ex)
            {
                Logger.Log($"❌ GetTotalRevenueAsync: {ex.Message}");
                return 0;
            }
        }

        // ══════════════════════════════════════════════════════════
        // PRIVATE HELPERS (Mappers & Utilities)
        // ══════════════════════════════════════════════════════════

        private static void NormalizeDateRange(ref DateTime from, ref DateTime to)
        {
            if (from > to)
            {
                var temp = from;
                from = to;
                to = temp;
            }
        }

        private static LatestSessionReportModel MapLatestSession(DbDataReader r) => new()
        {
            Id = r.GetInt32(r.GetOrdinal("Id")),
            GameType = r.GetString(r.GetOrdinal("GameType")),
            Icon = r.IsDBNull(r.GetOrdinal("Icon")) ? null : r.GetString(r.GetOrdinal("Icon")),
            TableName = r.GetString(r.GetOrdinal("TableName")),
            PlayerName = r.GetString(r.GetOrdinal("PlayerName")),
            PlayerId = r.IsDBNull(r.GetOrdinal("PlayerId")) ? null : r.GetInt32(r.GetOrdinal("PlayerId")),
            SessionStartTime = DateTime.Parse(r.GetString(r.GetOrdinal("SessionStartTime"))),
            SessionEndTime = r.IsDBNull(r.GetOrdinal("SessionEndTime")) ? null : DateTime.Parse(r.GetString(r.GetOrdinal("SessionEndTime"))),
            DurationSeconds = r.GetInt32(r.GetOrdinal("DurationSeconds")),
            HourlyRate = r.GetDecimal(r.GetOrdinal("HourlyRate")),
            TotalFees = r.GetDecimal(r.GetOrdinal("TotalFees")),
            DiscountAmount = r.GetDecimal(r.GetOrdinal("DiscountAmount")),
            NetAmount = r.GetDecimal(r.GetOrdinal("NetAmount")),
            PaymentStatus = r.GetString(r.GetOrdinal("PaymentStatus")),
            PaymentMethod = r.IsDBNull(r.GetOrdinal("PaymentMethod")) ? null : r.GetString(r.GetOrdinal("PaymentMethod"))
        };

        private static decimal Money(DbDataReader r, string column)
        {
            int i = r.GetOrdinal(column);
            return r.IsDBNull(i) ? 0 : Convert.ToDecimal(r.GetValue(i));
        }
               
        private static RevenueByGameTypeReportModel MapRevenueByGameType(DbDataReader r) => new()
        {
            GameTypeId = r.GetInt32(r.GetOrdinal("GameTypeId")),
            GameType = r.GetString(r.GetOrdinal("GameType")),
            SessionCount = r.GetInt32(r.GetOrdinal("SessionCount")),
            TotalRevenue = Money(r, "TotalRevenue"),
            AverageSessionFee = Money(r, "AverageSessionFee"),
            LastSessionTime = r.IsDBNull(r.GetOrdinal("LastSessionTime")) ? null : DateTime.Parse(r.GetString(r.GetOrdinal("LastSessionTime")))
        };

        private static PlayerPerformanceReportModel MapPlayerPerformance(DbDataReader r) => new()
        {
            PlayerId = r.GetInt32(r.GetOrdinal("PlayerId")),
            PlayerName = r.GetString(r.GetOrdinal("PlayerName")),
            TotalSessions = r.GetInt32(r.GetOrdinal("TotalSessions")),
            TotalSpent = Money(r, "TotalSpent"),
            AverageSessionFee = Money(r, "AverageSessionFee"),
            LastSessionDate = r.IsDBNull(r.GetOrdinal("LastVisitDate")) ? null : DateTime.Parse(r.GetString(r.GetOrdinal("LastVisitDate"))),
            CompletedSessions = r.GetInt32(r.GetOrdinal("CompletedSessions")),
            CancelledSessions = r.GetInt32(r.GetOrdinal("CancelledSessions"))
        };

        private static TableStatusReportModel MapTableStatus(DbDataReader r) => new()
        {
            TableId = r.GetInt32(r.GetOrdinal("TableId")),
            TableName = r.GetString(r.GetOrdinal("TableName")),
            GameType = r.GetString(r.GetOrdinal("GameType")),
            IsAvailable = r.GetBoolean(r.GetOrdinal("IsAvailable")),
            HourlyRate = Money(r, "HourlyRate"),
            SessionsToday = r.GetInt32(r.GetOrdinal("SessionsToday")),
            RevenueToday = Money(r, "RevenueToday")
        };
    }
}