using System;

namespace GamesClubShared.Models
{
    public sealed record RevenueByGameTypeReportModel
    {
        public int GameTypeId { get; init; }
        public string GameType { get; init; } = string.Empty;
        public int SessionCount { get; init; }
        public decimal TotalRevenue { get; init; }
        public decimal AverageSessionFee { get; init; }
        public DateTime? LastSessionTime { get; init; }
    }
}