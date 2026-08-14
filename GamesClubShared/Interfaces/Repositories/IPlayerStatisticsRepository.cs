using GamesClubShared.Models;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace GamesClubShared.Interfaces.Repositories
{
    public interface IPlayerStatisticsRepository
    {
        // ─── Sync ───
        PlayerStatisticsModel? GetByPlayerId(int playerId);
        List<PlayerStatisticsModel> GetAll();
        bool UpdateOrInsert(PlayerStatisticsModel stats);
        bool DeleteByPlayerId(int playerId);

        // ─── Async ───
        Task<PlayerStatisticsModel?> GetByPlayerIdAsync(int playerId, CancellationToken ct = default);
        Task<List<PlayerStatisticsModel>> GetAllAsync(CancellationToken ct = default);
        Task<bool> UpdateOrInsertAsync(PlayerStatisticsModel stats, CancellationToken ct = default);
        Task<bool> DeleteByPlayerIdAsync(int playerId, CancellationToken ct = default);
    }
}