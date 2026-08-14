using System;

namespace GamesClubShared.Models
{
    public sealed record PlayerHistoryModel
    {
        public int Id { get; init; }
        public int PlayerId { get; init; }
        public int TotalSessionCount { get; init; }
        public decimal TotalSpentAmount { get; init; }
        public int AverageSessionDuration { get; init; } // seconds
        public string? MostPlayedGame { get; init; }
        public int? FavoritePeakHour { get; init; } // 0-23
        public DateTime? FirstVisitDate { get; init; }
        public DateTime? LastModifiedDate { get; init; }
        public DateTime UpdatedAt { get; init; }

        // خصائص مساعدة
        public string AverageDurationText => TimeSpan.FromSeconds(AverageSessionDuration).ToString(@"hh\:mm\:ss");
    }
}