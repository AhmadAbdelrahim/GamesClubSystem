using GamesClubShared.Models;
using System.Data;
using System.Threading;
using System.Threading.Tasks;

namespace GamesClubShared.Interfaces.Repositories
{
    public interface IGameTypeRepository
    {
        // Sync
        GameTypeModel? GetGameTypeById(int id);
        GameTypeModel? GetGameTypeByName(string name);
        DataTable GetAllGameTypes();
        DataTable GetActiveGameTypes();
        int AddGameType(GameTypeModel gameType);
        bool UpdateGameType(GameTypeModel gameType);
        bool DeleteGameType(int id);
        bool IsGameTypeExists(int id);
        bool IsGameTypeExists(string name);

        // Async
        Task<GameTypeModel?> GetGameTypeByIdAsync(int id, CancellationToken ct = default);
        Task<GameTypeModel?> GetGameTypeByNameAsync(string name, CancellationToken ct = default);
        Task<DataTable> GetAllGameTypesAsync(CancellationToken ct = default);
        Task<int> AddGameTypeAsync(GameTypeModel gameType, CancellationToken ct = default);
        Task<bool> UpdateGameTypeAsync(GameTypeModel gameType, CancellationToken ct = default);
        Task<bool> DeleteGameTypeAsync(int id, CancellationToken ct = default);
        Task<bool> IsGameTypeExistsAsync(int id, CancellationToken ct = default);
        Task<bool> IsGameTypeExistsAsync(string name, CancellationToken ct = default);
    }
}