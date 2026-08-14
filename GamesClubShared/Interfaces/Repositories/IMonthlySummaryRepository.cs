using GamesClubShared.Models;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace GamesClubShared.Interfaces.Repositories
{
    public interface IMonthlySummaryRepository
    {
        // ─── Sync ───
        MonthlySummaryModel? GetByMonth(int year, int month);
        MonthlySummaryModel? GetByMonth(string yearMonth); // YYYY-MM
        List<MonthlySummaryModel> GetByYear(int year);
        List<MonthlySummaryModel> GetByDateRange(DateTime from, DateTime to);
        List<MonthlySummaryModel> GetAll();
        bool AddOrUpdate(MonthlySummaryModel summary);
        bool DeleteByMonth(int year, int month);
        bool DeleteByMonth(string yearMonth);

        // ─── Async ───
        Task<MonthlySummaryModel?> GetByMonthAsync(int year, int month, CancellationToken ct = default);
        Task<MonthlySummaryModel?> GetByMonthAsync(string yearMonth, CancellationToken ct = default);
        Task<List<MonthlySummaryModel>> GetByYearAsync(int year, CancellationToken ct = default);
        Task<List<MonthlySummaryModel>> GetByDateRangeAsync(DateTime from, DateTime to, CancellationToken ct = default);
        Task<List<MonthlySummaryModel>> GetAllAsync(CancellationToken ct = default);
        Task<bool> AddOrUpdateAsync(MonthlySummaryModel summary, CancellationToken ct = default);
        Task<bool> DeleteByMonthAsync(int year, int month, CancellationToken ct = default);
        Task<bool> DeleteByMonthAsync(string yearMonth, CancellationToken ct = default);
    }
}