using GamesClubShared.Models;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace GamesClubShared.Interfaces.Repositories
{
    public interface IAuditLogRepository
    {
        // ─── Sync ───
        AuditLogModel? GetById(int id);
        List<AuditLogModel> GetByUserId(int userId);
        List<AuditLogModel> GetByDateRange(DateTime from, DateTime to);
        List<AuditLogModel> GetByAction(string action);
        List<AuditLogModel> GetByEntity(string entityType, int entityId);
        List<AuditLogModel> GetAll(int limit = 1000);
        int AddLog(AuditLogModel log);
        bool DeleteOldLogs(DateTime olderThan);

        // ─── Async ───
        Task<AuditLogModel?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<List<AuditLogModel>> GetByUserIdAsync(int userId, CancellationToken ct = default);
        Task<List<AuditLogModel>> GetByDateRangeAsync(DateTime from, DateTime to, CancellationToken ct = default);
        Task<List<AuditLogModel>> GetByActionAsync(string action, CancellationToken ct = default);
        Task<List<AuditLogModel>> GetByEntityAsync(string entityType, int entityId, CancellationToken ct = default);
        Task<List<AuditLogModel>> GetAllAsync(int limit = 1000, CancellationToken ct = default);
        Task<int> AddLogAsync(AuditLogModel log, CancellationToken ct = default);
        Task<bool> DeleteOldLogsAsync(DateTime olderThan, CancellationToken ct = default);
    }
}