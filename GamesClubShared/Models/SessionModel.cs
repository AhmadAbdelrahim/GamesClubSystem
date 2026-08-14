using System;

namespace GamesClubShared.Models
{
    public sealed record SessionModel
    {
        public int Id { get; init; }
        public int GameTableId { get; init; }
        public int? PlayerId { get; init; }
        public string PlayerName { get; init; } = string.Empty;
        public DateTime SessionStartTime { get; init; }
        public DateTime? SessionEndTime { get; init; }
        public int DurationSeconds { get; init; }
        public decimal HourlyRate { get; init; }
        public decimal TotalFees { get; init; }
        public decimal DiscountAmount { get; init; }
        public decimal NetAmount { get; init; }
        public string PaymentStatus { get; init; } = "Pending"; // Pending, Paid, Partially Paid, Cancelled
        public string? PaymentMethod { get; init; }
        public string? Notes { get; init; }
        public bool IsCancelled { get; init; }
        public DateTime? CanceledAt { get; init; }
        public int? CanceledByUserId { get; init; }
        public int? UpdatedBy { get; init; }
        public string? CancellationReason { get; init; }
        public DateTime CreatedAt { get; init; } = DateTime.Now;
        public DateTime UpdatedAt { get; init; } = DateTime.Now;

        // خصائص مساعدة (غير مخزنة في الجدول)
        public bool IsActive => SessionEndTime == null && !IsCancelled;
        public string DurationText => TimeSpan.FromSeconds(DurationSeconds).ToString(@"hh\:mm\:ss");
        public override string ToString() => $"{PlayerName} - {GameTableId} - {SessionStartTime:HH:mm}";
    }
}