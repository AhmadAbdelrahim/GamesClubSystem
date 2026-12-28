using System;
using System.Data;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using GamesClubShared.Models;

namespace GamesClubShared.Interfaces.Repositories
{
    public interface IReportRepository
    {
        // ─── Sync ───
        // ─── دوال جديدة للتقارير حسب التاريخ ───

        /// <summary>
        /// جلب الجلسات في نطاق تاريخي (للتقارير والتصدير)
        /// </summary>
        DataTable GetSessionsByDateRange(DateTime from, DateTime to);
        /// <summary>
        /// جلب الإيرادات في نطاق تاريخي (للتقارير والتصدير)
        /// </summary>
        DataTable GetRevenueByDateRange(DateTime from, DateTime to);

        List<LatestSessionReportModel> GetLatestSessions(int count = 20);

        List<RevenueByGameTypeReportModel> GetRevenueByGameTypeToday();

        List<PlayerPerformanceReportModel> GetPlayerPerformance();

        List<TableStatusReportModel> GetTableStatus();

        /// <summary>
        /// حساب متوسط مدة الجلسة بالثواني (لكل الجلسات المنتهية)
        /// </summary>
        int GetAverageSessionDuration();

        /// <summary>
        /// جلب عدد الطاولات المتاحة من قاعدة البيانات.
        /// </summary>
        int GetAvailableTablesCount();

        DataTable GetDailyRevenue(int days = 30);

        DataTable GetMonthlyRevenue();

        DataTable GetTableStats();

        decimal GetTodayRevenue();

        decimal GetTotalRevenue();

        decimal GetTotalRevenueByDateRange(DateTime from, DateTime to);

        int GetTotalTablesCount();


        // ─── Async ───
        Task<List<LatestSessionReportModel>> GetLatestSessionsAsync(int count = 20, CancellationToken ct = default);

        Task<List<RevenueByGameTypeReportModel>> GetRevenueByGameTypeTodayAsync(CancellationToken ct = default);

        Task<DataTable> GetRevenueByGameTypeAsync(CancellationToken ct = default);

        Task<List<PlayerPerformanceReportModel>> GetPlayerPerformanceAsync(CancellationToken ct = default);

        Task<List<TableStatusReportModel>> GetTableStatusAsync(CancellationToken ct = default);

        Task<decimal> GetTodayRevenueAsync(CancellationToken ct = default);

        Task<decimal> GetTotalRevenueAsync(CancellationToken ct = default);

        Task<int> GetTotalTablesCountAsync(CancellationToken ct = default);

        Task<DataTable> GetDailyRevenueAsync(int days = 30, CancellationToken ct = default);

        /// <summary>
        /// جلب الجلسات في نطاق تاريخي (غير متزامن)
        /// </summary>
        Task<DataTable> GetSessionsByDateRangeAsync(DateTime from, DateTime to, CancellationToken ct = default);

        /// <summary>
        /// جلب الإيرادات في نطاق تاريخي (غير متزامن)
        /// </summary>
        Task<DataTable> GetRevenueByDateRangeAsync(DateTime from, DateTime to, CancellationToken ct = default);

        Task<int> GetAvailableTablesCountAsync(CancellationToken ct = default);

        Task<DataTable> GetMonthlyRevenueAsync(CancellationToken ct = default);

        Task<DataTable> GetTableStatsAsync(CancellationToken ct = default);

        Task<decimal> GetTotalRevenueByDateRangeAsync(DateTime from, DateTime to, CancellationToken ct = default);

        Task<int> GetAverageSessionDurationAsync(CancellationToken ct = default);

    }
}