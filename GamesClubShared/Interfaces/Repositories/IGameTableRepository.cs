using GamesClubShared.Models;
using System.Data;
using System.Threading;
using System.Threading.Tasks;

namespace GamesClubShared.Interfaces.Repositories
{
    public interface IGameTableRepository
    {
        // ══════════════════════════════════════
        // READ (Sync)
        // ══════════════════════════════════════
        GameTableModel? GetTableById(int tableId);
        GameTableModel? GetTableByName(string tableName);
        DataTable GetAllTables();
        DataTable GetAvailableTables();
        DataTable GetTablesByGameType(int gameTypeId);

        // ══════════════════════════════════════
        // READ (Async)
        // ══════════════════════════════════════
        Task<GameTableModel?> GetTableByIdAsync(int tableId, CancellationToken ct = default);
        Task<GameTableModel?> GetTableByNameAsync(string tableName, CancellationToken ct = default);
        Task<DataTable> GetAllTablesAsync(CancellationToken ct = default);
        Task<DataTable> GetAvailableTablesAsync(CancellationToken ct = default);
        Task<DataTable> GetTablesByGameTypeAsync(int gameTypeId, CancellationToken ct = default);

        // ══════════════════════════════════════
        // WRITE (Sync) - تعيد الـ ID الجديد
        // ══════════════════════════════════════
        int AddTable(GameTableModel table);
        bool UpdateTable(GameTableModel table);
        bool DeleteTable(int tableId);
        bool SetTableAvailability(int tableId, bool isAvailable);

        // ══════════════════════════════════════
        // WRITE (Async)
        // ══════════════════════════════════════
        Task<int> AddTableAsync(GameTableModel table, CancellationToken ct = default);
        Task<bool> UpdateTableAsync(GameTableModel table, CancellationToken ct = default);
        Task<bool> DeleteTableAsync(int tableId, CancellationToken ct = default);
        Task<bool> SetTableAvailabilityAsync(int tableId, bool isAvailable, CancellationToken ct = default);

        // ══════════════════════════════════════
        // EXISTS (Sync)
        // ══════════════════════════════════════
        bool IsTableExists(int tableId);
        bool IsTableExists(string tableName);

        // ══════════════════════════════════════
        // EXISTS (Async)
        // ══════════════════════════════════════
        Task<bool> IsTableExistsAsync(int tableId, CancellationToken ct = default);
        Task<bool> IsTableExistsAsync(string tableName, CancellationToken ct = default);
    }
}