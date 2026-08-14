using System;

namespace GamesClubShared.Models
{
    public sealed record AuditLogModel
    {
        public int AuditLogId { get; init; }
        public int UserId { get; init; }
        public string Action { get; init; } = string.Empty;
        public DateTime Timestamp { get; init; }
        public string? EntityType { get; init; }
        public int? EntityId { get; init; }
        public string? OldValue { get; init; }
        public string? NewValue { get; init; }
        public string? Reason { get; init; }
        public string? IPAddress { get; init; }
        public string? Details { get; init; }

        // خصائص مساعدة للعرض
        public string TimestampText => Timestamp.ToString("dd/MM/yyyy HH:mm:ss");
        public string ActionDisplay => Action;
        public string EntityDisplay => string.IsNullOrEmpty(EntityType) ? "-" : $"{EntityType} #{EntityId}";
    }
}