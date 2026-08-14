using System;

namespace GamesClubShared.Models
{
    public sealed record TableStatusReportModel
    {
        public int TableId { get; init; }
        public string TableName { get; init; } = string.Empty;
        public string GameType { get; init; } = string.Empty;
        public bool IsAvailable { get; init; }
        public decimal HourlyRate { get; init; }
        public int SessionsToday { get; init; }
        public decimal RevenueToday { get; init; }
    }
}