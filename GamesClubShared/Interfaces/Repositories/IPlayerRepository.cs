using GamesClubShared.Models;
using System.Data;
using System.Threading;
using System.Threading.Tasks;

namespace GamesClubShared.Interfaces.Repositories
{
    public interface IPlayerRepository
    {
        // ══════════════════════════════════════
        // READ (Sync)
        // ══════════════════════════════════════
        PlayerModel? GetPlayerById(int playerId);
        PlayerModel? GetPlayerByName(string playerName);
        DataTable GetAllPlayers();

        // ══════════════════════════════════════
        // READ (Async) - مع CancellationToken
        // ══════════════════════════════════════
        Task<PlayerModel?> GetPlayerByIdAsync(int playerId, CancellationToken ct = default);
        Task<PlayerModel?> GetPlayerByNameAsync(string playerName, CancellationToken ct = default);
        Task<DataTable> GetAllPlayersAsync(CancellationToken ct = default);

        // ══════════════════════════════════════
        // ★ دوال جديدة للتقارير والإحصائيات
        // ══════════════════════════════════════
        /// <summary>
        /// جلب أفضل N لاعب حسب إجمالي الإنفاق (TotalSpent)
        /// </summary>
        DataTable GetTopPlayers(int count);

        /// <summary>
        /// جلب أفضل N لاعب حسب إجمالي الإنفاق (نسخة غير متزامنة)
        /// </summary>
        Task<DataTable> GetTopPlayersAsync(int count, CancellationToken ct = default);

        /// <summary>
        /// جلب اللاعبين الدائمين (IsRegular = true)
        /// </summary>
        DataTable GetRegularPlayers();

        /// <summary>
        /// جلب اللاعبين الدائمين (نسخة غير متزامنة)
        /// </summary>
        Task<DataTable> GetRegularPlayersAsync(CancellationToken ct = default);

        /// <summary>
        /// جلب اللاعبين حسب نوع اللعبة المفضل
        /// </summary>
        DataTable GetPlayersByGameType(int gameTypeId);

        /// <summary>
        /// جلب اللاعبين حسب نوع اللعبة المفضل (نسخة غير متزامنة)
        /// </summary>
        Task<DataTable> GetPlayersByGameTypeAsync(int gameTypeId, CancellationToken ct = default);

        /// <summary>
        /// تحديث إحصائيات اللاعب (TotalSessions و TotalSpent) بناءً على جلساته في جدول Sessions
        /// </summary>
        bool UpdatePlayerStatistics(int playerId);

        /// <summary>
        /// تحديث إحصائيات اللاعب (نسخة غير متزامنة)
        /// </summary>
        Task<bool> UpdatePlayerStatisticsAsync(int playerId, CancellationToken ct = default);

        // ══════════════════════════════════════
        // WRITE (Sync) - تعيد الـ ID الجديد
        // ══════════════════════════════════════
        int AddPlayer(PlayerModel player);
        bool UpdatePlayer(PlayerModel player);
        bool DeactivatePlayer(int playerId);
        bool DeletePlayer(int playerId);

        // ══════════════════════════════════════
        // WRITE (Async) - مع CancellationToken
        // ══════════════════════════════════════
        Task<int> AddPlayerAsync(PlayerModel player, CancellationToken ct = default);
        Task<bool> UpdatePlayerAsync(PlayerModel player, CancellationToken ct = default);
        Task<bool> DeactivatePlayerAsync(int playerId, CancellationToken ct = default);
        Task<bool> DeletePlayerAsync(int playerId, CancellationToken ct = default);

        // ══════════════════════════════════════
        // EXISTS (Sync)
        // ══════════════════════════════════════
        bool IsPlayerExists(int playerId);
        bool IsPlayerExists(string playerName);

        // ══════════════════════════════════════
        // EXISTS (Async) - مع CancellationToken
        // ══════════════════════════════════════
        Task<bool> IsPlayerExistsAsync(int playerId, CancellationToken ct = default);
        Task<bool> IsPlayerExistsAsync(string playerName, CancellationToken ct = default);

        // ══════════════════════════════════════
        // دوال مساعدة إضافية (لتحديث آخر جلسة)
        // ══════════════════════════════════════
        bool UpdatePlayerLastSession(int playerId, DateTime lastSessionDate);
        Task<bool> UpdatePlayerLastSessionAsync(int playerId, DateTime lastSessionDate, CancellationToken ct = default);
    }
}