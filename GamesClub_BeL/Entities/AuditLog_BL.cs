using GamesClubShared.Enums;
using GamesClubShared.Interfaces.Repositories;
using GamesClubShared.Models;
using System;
using System.Collections.Generic;

namespace GamesClub_BeL.Entities
{
    public class AuditLog_BL
    {
        public enMode Mode { get; private set; } = enMode.AddNew;

        // ─── خصائص سجل التدقيق ───
        public int AuditLogId { get; set; }
        public int UserId { get; set; }
        public string Action { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; }
        public string? EntityType { get; set; }
        public int? EntityId { get; set; }
        public string? OldValue { get; set; }
        public string? NewValue { get; set; }
        public string? Reason { get; set; }
        public string? IPAddress { get; set; }
        public string? Details { get; set; }

        private readonly IAuditLogRepository _repository;

        // ─── Constructor ───
        public AuditLog_BL(IAuditLogRepository repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            ResetToDefault();
            Mode = enMode.AddNew;
        }

        private AuditLog_BL(IAuditLogRepository repository, AuditLogModel log) : this(repository)
        {
            this.AuditLogId = log.AuditLogId;
            this.UserId = log.UserId;
            this.Action = log.Action;
            this.Timestamp = log.Timestamp;
            this.EntityType = log.EntityType;
            this.EntityId = log.EntityId;
            this.OldValue = log.OldValue;
            this.NewValue = log.NewValue;
            this.Reason = log.Reason;
            this.IPAddress = log.IPAddress;
            this.Details = log.Details;
            Mode = enMode.Update;
        }

        // ─── Find ───
        public AuditLog_BL? Find(int id)
        {
            var log = _repository.GetById(id);
            return log == null ? null : new AuditLog_BL(_repository, log);
        }

        // ─── دوال الحفظ ───
        private bool _AddNew()
        {
            var model = BuildModel();
            int newId = _repository.AddLog(model);
            if (newId > 0)
            {
                AuditLogId = newId;
                Mode = enMode.Update;
                return true;
            }
            return false;
        }

        private bool _Update()
        {
            // AuditLog لا يحتوي على تحديث، لكن نتركها للتوافق
            return false;
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    return _AddNew();
                case enMode.Update:
                    return _Update();
                default:
                    return false;
            }
        }

        // ─── دوال إضافة سريعة ───
        public int AddLog(string action, int userId, string? entityType = null, int? entityId = null,
                         string? oldValue = null, string? newValue = null, string? reason = null,
                         string? ipAddress = null, string? details = null)
        {
            var log = new AuditLogModel
            {
                UserId = userId,
                Action = action,
                EntityType = entityType,
                EntityId = entityId,
                OldValue = oldValue,
                NewValue = newValue,
                Reason = reason,
                IPAddress = ipAddress,
                Details = details,
                Timestamp = DateTime.Now
            };
            return _repository.AddLog(log);
        }

        public async Task<int> AddLogAsync(string action, int userId, string? entityType = null, int? entityId = null,
                                          string? oldValue = null, string? newValue = null, string? reason = null,
                                          string? ipAddress = null, string? details = null, CancellationToken ct = default)
        {
            var log = new AuditLogModel
            {
                UserId = userId,
                Action = action,
                EntityType = entityType,
                EntityId = entityId,
                OldValue = oldValue,
                NewValue = newValue,
                Reason = reason,
                IPAddress = ipAddress,
                Details = details,
                Timestamp = DateTime.Now
            };
            return await _repository.AddLogAsync(log, ct);
        }

        // ─── دوال الاستعلام العامة ───
        public List<AuditLogModel> GetByUserId(int userId) => _repository.GetByUserId(userId);
        public List<AuditLogModel> GetByDateRange(DateTime from, DateTime to) => _repository.GetByDateRange(from, to);
        public List<AuditLogModel> GetByAction(string action) => _repository.GetByAction(action);
        public List<AuditLogModel> GetByEntity(string entityType, int entityId) => _repository.GetByEntity(entityType, entityId);
        public List<AuditLogModel> GetAll(int limit = 1000) => _repository.GetAll(limit);
        public bool DeleteOldLogs(DateTime olderThan) => _repository.DeleteOldLogs(olderThan);

        // ─── دوال مساعدة ───
        private void ResetToDefault()
        {
            AuditLogId = -1;
            UserId = -1;
            Action = string.Empty;
            Timestamp = DateTime.Now;
            EntityType = null;
            EntityId = null;
            OldValue = null;
            NewValue = null;
            Reason = null;
            IPAddress = null;
            Details = null;
        }

        private AuditLogModel BuildModel(int? id = null)
        {
            return new AuditLogModel
            {
                AuditLogId = id ?? this.AuditLogId,
                UserId = this.UserId,
                Action = this.Action,
                Timestamp = this.Timestamp,
                EntityType = this.EntityType,
                EntityId = this.EntityId,
                OldValue = this.OldValue,
                NewValue = this.NewValue,
                Reason = this.Reason,
                IPAddress = this.IPAddress,
                Details = this.Details
            };
        }
    }
}