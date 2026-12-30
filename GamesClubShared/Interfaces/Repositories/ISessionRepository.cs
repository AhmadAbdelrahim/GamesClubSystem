using System;
using System.Data;
using System.Threading.Tasks;
using GamesClubShared.Models;
using GamesClubShared.Session;

namespace GamesClubShared.Interfaces.Repositories
{
    public interface ISessionRepository
    {
        /// <summary>
        /// حفظ جلسة منتهية (تستخدم من قبل العميل أو عند إنهاء الجلسة يدوياً)
        /// </summary>
        bool SaveSession(SessionCompletedEventArgs session);

        /// <summary>
        /// حفظ جلسة منتهية (نسخة غير متزامنة)
        /// </summary>
        Task<bool> SaveSessionAsync(SessionCompletedEventArgs session, CancellationToken ct = default);

        /// <summary>
        /// جلب آخر N جلسة (للـ Dashboard أو التقارير السريعة)
        /// </summary>
        DataTable GetRecentSessions(int count = 100);

        /// <summary>
        /// جلب آخر N جلسة (نسخة غير متزامنة)
        /// </summary>
        Task<DataTable> GetRecentSessionsAsync(int count = 100, CancellationToken ct = default);

        /// <summary>
        /// جلب الجلسات حسب نوع اللعبة (من خلال GameTypes.Name)
        /// </summary>
        DataTable GetSessionsByGameType(string gameType);

        /// <summary>
        /// جلب الجلسات حسب نوع اللعبة (نسخة غير متزامنة)
        /// </summary>
        Task<DataTable> GetSessionsByGameTypeAsync(string gameType, CancellationToken ct = default);


        // ─── Sync ───
        SessionModel? GetSessionById(int id);

        DataTable GetActiveSessions();

        DataTable GetSessionsByTable(int tableId);

        DataTable GetSessionsByPlayer(int playerId);

        DataTable GetSessionsByDateRange(DateTime from, DateTime to);    
        
        int StartSession(SessionModel session);


        bool EndSession(int sessionId, int userId, decimal discountAmount, string paymentMethod, decimal amountPaid, DateTime? endTimeOverride = null);

        (int TableId, decimal HourlyRate)? GetTableByStation(string stationCode);
        SessionModel? GetOpenSession(int tableId);
        bool ExistsByExternalId(string externalId);
        int GetPendingSessionId(string externalId);
        bool PayPendingSession(int sessionId, int userId, string paymentMethod);



        bool CancelSession(int sessionId, int canceledByUserId, string reason);

        bool UpdateSession(SessionModel session);

        bool DeleteSession(int id);

        bool DeleteAllSessions();

        bool IsSessionExists(int id);

        int GetSessionsCount();

        // ─── Async ───
        Task<SessionModel?> GetSessionByIdAsync(int id, CancellationToken ct = default);
        Task<DataTable> GetActiveSessionsAsync(CancellationToken ct = default);
        Task<DataTable> GetSessionsByDateRangeAsync(DateTime from, DateTime to, CancellationToken ct = default);
        Task<DataTable> GetSessionsByTableAsync(int tableId, CancellationToken ct = default);
        Task<DataTable> GetSessionsByPlayerAsync(int playerId, CancellationToken ct = default);
        Task<int> StartSessionAsync(SessionModel session, CancellationToken ct = default);
        Task<bool> EndSessionAsync(int sessionId, int userId, decimal discountAmount, string paymentMethod, decimal amountPaid, CancellationToken ct = default);
        Task<bool> CancelSessionAsync(int sessionId, int canceledByUserId, string reason, CancellationToken ct = default);
        Task<bool> UpdateSessionAsync(SessionModel session, CancellationToken ct = default);
        Task<bool> DeleteSessionAsync(int id, CancellationToken ct = default);
        Task<bool> DeleteAllSessionsAsync(CancellationToken ct = default);
        Task<bool> IsSessionExistsAsync(int id, CancellationToken ct = default);

        Task<int> GetSessionsCountAsync(CancellationToken ct = default);
    }
}
