using System;

namespace GamesClubShared.Models
{
    public sealed record PlayerPerformanceReportModel
    {
        public int PlayerId { get; init; }
        public string PlayerName { get; init; } = string.Empty;
        public int TotalSessions { get; init; }
        public decimal TotalSpent { get; init; }
        public decimal AverageSessionFee { get; init; }
        public DateTime? LastSessionDate { get; init; }
        public int CompletedSessions { get; init; }
        public int CancelledSessions { get; init; }
    }
}