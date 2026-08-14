using GamesClubShared.Models;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace GamesClubShared.Interfaces.Repositories
{
    public interface IPlayerHistoryRepository
    {
        // ─── Sync ───
        PlayerHistoryModel? GetByPlayerId(int playerId);
        List<PlayerHistoryModel> GetAll();
        bool AddOrUpdate(PlayerHistoryModel history);
        bool DeleteByPlayerId(int playerId);

        // ─── Async ───
        Task<PlayerHistoryModel?> GetByPlayerIdAsync(int playerId, CancellationToken ct = default);
        Task<List<PlayerHistoryModel>> GetAllAsync(CancellationToken ct = default);
        Task<bool> AddOrUpdateAsync(PlayerHistoryModel history, CancellationToken ct = default);
        Task<bool> DeleteByPlayerIdAsync(int playerId, CancellationToken ct = default);
    }
}