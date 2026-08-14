using System;

namespace GamesClubShared.Models
{
    public sealed record LatestSessionReportModel
    {
        public int Id { get; init; }
        public string GameType { get; init; } = string.Empty;
        public string? Icon { get; init; }
        public string TableName { get; init; } = string.Empty;
        public string PlayerName { get; init; } = string.Empty;
        public int? PlayerId { get; init; }
        public DateTime SessionStartTime { get; init; }
        public DateTime? SessionEndTime { get; init; }
        public int DurationSeconds { get; init; }
        public decimal HourlyRate { get; init; }
        public decimal TotalFees { get; init; }
        public decimal DiscountAmount { get; init; }
        public decimal NetAmount { get; init; }
        public string PaymentStatus { get; init; } = string.Empty;
        public string? PaymentMethod { get; init; }

        public string DurationText => TimeSpan.FromSeconds(DurationSeconds).ToString(@"hh\:mm\:ss");
    }
}