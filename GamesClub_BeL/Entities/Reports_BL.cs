using System;
using System.Data;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using GamesClubShared.Models;
using GamesClubShared.Interfaces.Repositories;

namespace GamesClub_BeL.Entities
{
    public class Reports_BL
    {
        private readonly IReportRepository _repository;

        public Reports_BL(IReportRepository repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        }

        // ─── Sync ───
        public List<LatestSessionReportModel> GetLatestSessions(int count = 20) => _repository.GetLatestSessions(count);

        public List<RevenueByGameTypeReportModel> GetRevenueByGameTypeToday() => _repository.GetRevenueByGameTypeToday();

        public List<PlayerPerformanceReportModel> GetPlayerPerformance() => _repository.GetPlayerPerformance();

        public List<TableStatusReportModel> GetTableStatus() => _repository.GetTableStatus();

        public DataTable GetSessionsByDateRange(DateTime from, DateTime to) => _repository.GetSessionsByDateRange(from, to);

        // خيار 1: أضف Validation
        //public DataTable GetSessionsByDateRange(DateTime from, DateTime to)
        //{
        //    if (from > to) (from, to) = (to, from); // Swap 
        //    if ((to - from).TotalDays > 365) throw new ArgumentException("النطاق لا يتجاوز 365 يوم");
        //    return _repository.GetSessionsByDateRange(from, to);
        //}

        public DataTable GetRevenueByDateRange(DateTime from, DateTime to) => _repository.GetRevenueByDateRange(from, to);

        public int GetAverageSessionDuration() => _repository.GetAverageSessionDuration();

        public int GetAvailableTablesCount() => _repository.GetAvailableTablesCount();

        public DataTable GetDailyRevenue(int days = 30) => _repository.GetDailyRevenue(days);

        public DataTable GetMonthlyRevenue() => _repository.GetMonthlyRevenue();

        public DataTable GetTableStats() => _repository.GetTableStats();

        public decimal GetTodayRevenue() => _repository.GetTodayRevenue();

        // خيار 2: أضف Caching 
        //private decimal? _cachedTodayRevenue;
        //private DateTime _revenueLastFetch;
        //public decimal GetTodayRevenue()
        //{
        //    if (_cachedTodayRevenue.HasValue && DateTime.Now - _revenueLastFetch < TimeSpan.FromMinutes(5)) return _cachedTodayRevenue.Value;
        //    // ✅ Cache 
        //    _cachedTodayRevenue = _repository.GetTodayRevenue();
        //    _revenueLastFetch = DateTime.Now;
        //    return _cachedTodayRevenue.Value;
        //}


        public decimal GetTotalRevenue() => _repository.GetTotalRevenue();

        public decimal GetTotalRevenueByDateRange(DateTime from, DateTime to) => _repository.GetTotalRevenueByDateRange(from, to);

        public int GetTotalTablesCount() => _repository.GetTotalTablesCount();

        // ─── Async ───
        public async Task<List<LatestSessionReportModel>> GetLatestSessionsAsync(int count = 20, CancellationToken ct = default) => await _repository.GetLatestSessionsAsync(count, ct);

        public async Task<List<RevenueByGameTypeReportModel>> GetRevenueByGameTypeTodayAsync(CancellationToken ct = default) => await _repository.GetRevenueByGameTypeTodayAsync(ct);

        public async Task<List<PlayerPerformanceReportModel>> GetPlayerPerformanceAsync(CancellationToken ct = default) => await _repository.GetPlayerPerformanceAsync(ct);

        public async Task<List<TableStatusReportModel>> GetTableStatusAsync(CancellationToken ct = default) => await _repository.GetTableStatusAsync(ct);

        public async Task<DataTable> GetSessionsByDateRangeAsync(DateTime from, DateTime to, CancellationToken ct = default) => await _repository.GetSessionsByDateRangeAsync(from, to, ct);

        public async Task<DataTable> GetRevenueByDateRangeAsync(DateTime from, DateTime to, CancellationToken ct = default) => await _repository.GetRevenueByDateRangeAsync(from, to, ct);

        public async Task<int> GetAvailableTablesCountAsync(CancellationToken ct = default) => await _repository.GetAvailableTablesCountAsync(ct);

        public async Task<decimal> GetTodayRevenueAsync(CancellationToken ct = default) => await _repository.GetTodayRevenueAsync(ct);

        public async Task<decimal> GetTotalRevenueAsync(CancellationToken ct = default) => await _repository.GetTotalRevenueAsync(ct);

        public async Task<DataTable> GetRevenueByGameTypeAsync(CancellationToken ct = default) => await _repository.GetRevenueByGameTypeAsync(ct);

        public async Task<DataTable> GetDailyRevenueAsync(int days = 30, CancellationToken ct = default) => await _repository.GetDailyRevenueAsync(days, ct);

        public async Task<int> GetTotalTablesCountAsync(CancellationToken ct = default) => await _repository.GetTotalTablesCountAsync(ct);

    }
}