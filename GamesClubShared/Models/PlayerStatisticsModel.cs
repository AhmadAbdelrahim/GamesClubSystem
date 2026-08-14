using System;

namespace GamesClubShared.Models
{
    public sealed record PlayerStatisticsModel
    {
        public int PlayerStatisticId { get; init; }
        public int PlayerId { get; init; }
        public int TotalSessionsCount { get; init; }
        public int TotalHoursPlayed { get; init; } // بالثواني
        public decimal TotalSpent { get; init; }
        public decimal TotalDiscountReceived { get; init; }
        public string? FavoriteGameType { get; init; }
        public int? MostUsedTable { get; init; }
        public int AverageSessionDuration { get; init; } // بالثواني
        public DateTime? FirstSessionDate { get; init; }
        public DateTime? LastSessionDate { get; init; }
        public int DaysSinceLastPlay { get; init; }
        public DateTime UpdatedAt { get; init; }

        // خصائص مساعدة للعرض
        public string TotalHoursText => TimeSpan.FromSeconds(TotalHoursPlayed).ToString(@"hh\:mm");
        public string AverageDurationText => TimeSpan.FromSeconds(AverageSessionDuration).ToString(@"hh\:mm\:ss");
        public string DaysSinceText => DaysSinceLastPlay == 0 ? "اليوم" : $"{DaysSinceLastPlay} يوم";
    }
}