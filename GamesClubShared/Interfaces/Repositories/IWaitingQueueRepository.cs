using GamesClubShared.Models;
using System.Data;
using System.Threading;
using System.Threading.Tasks;

namespace GamesClubShared.Interfaces.Repositories
{
    public interface IWaitingQueueRepository
    {
        // ─── Sync ───
        void InitWaitingQueueDatabase();
        int AddToQueue(string playerName, string tablePref = "Any", int? playerId = null, int gameTypeId = 1);
        bool RemoveFromQueue(int queueId);
        bool UpdateQueueItem(WaitingQueueModel item);
        bool UpdateQueueStatus(int queueId, string newStatus);
        bool UpdateQueuePosition(int queueId, int newPosition);
        WaitingQueueModel? GetQueueItemById(int queueId);
        DataTable GetWaitingQueue();
        DataTable GetAllQueueItems();
        int GetCurrentQueuePosition(string playerName);
        bool IsPlayerInQueue(string playerName);             
        int GetQueueCount();
        List<WaitingQueueModel> GetAllQueueItemsAsModels();
        bool UpdateQueueStatusWithReason(int queueId, string newStatus, string reason);

        // ─── Async ───
        Task<int> AddToQueueAsync(string playerName, string tablePref = "Any", int? playerId = null, int gameTypeId = 1, CancellationToken ct = default);
        Task<bool> RemoveFromQueueAsync(int queueId, CancellationToken ct = default);
        Task<bool> UpdateQueueItemAsync(WaitingQueueModel item, CancellationToken ct = default);
        Task<bool> UpdateQueueStatusAsync(int queueId, string newStatus, CancellationToken ct = default);
        Task<bool> UpdateQueuePositionAsync(int queueId, int newPosition, CancellationToken ct = default);
        Task<WaitingQueueModel?> GetQueueItemByIdAsync(int queueId, CancellationToken ct = default);
        Task<DataTable> GetWaitingQueueAsync(CancellationToken ct = default);
        Task<DataTable> GetAllQueueItemsAsync(CancellationToken ct = default);
        Task<int> GetCurrentQueuePositionAsync(string playerName, CancellationToken ct = default);
        Task<bool> IsPlayerInQueueAsync(string playerName, CancellationToken ct = default);       
        Task<int> GetQueueCountAsync(CancellationToken ct = default);
        Task<List<WaitingQueueModel>> GetAllQueueItemsAsModelsAsync(CancellationToken ct = default);
        Task<bool> UpdateQueueStatusWithReasonAsync(int queueId, string newStatus, string reason, CancellationToken ct = default);
    }
}