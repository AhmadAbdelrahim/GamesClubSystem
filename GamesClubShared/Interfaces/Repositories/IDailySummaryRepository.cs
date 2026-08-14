using GamesClubShared.Models;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace GamesClubShared.Interfaces.Repositories
{
    public interface IDailySummaryRepository
    {
        // ─── Sync ───
        DailySummaryModel? GetByDate(DateTime date);
        List<DailySummaryModel> GetByDateRange(DateTime from, DateTime to);
        List<DailySummaryModel> GetAll();
        bool AddOrUpdate(DailySummaryModel summary);
        bool DeleteByDate(DateTime date);

        // ─── Async ───
        Task<DailySummaryModel?> GetByDateAsync(DateTime date, CancellationToken ct = default);
        Task<List<DailySummaryModel>> GetByDateRangeAsync(DateTime from, DateTime to, CancellationToken ct = default);
        Task<List<DailySummaryModel>> GetAllAsync(CancellationToken ct = default);
        Task<bool> AddOrUpdateAsync(DailySummaryModel summary, CancellationToken ct = default);
        Task<bool> DeleteByDateAsync(DateTime date, CancellationToken ct = default);
    }
}