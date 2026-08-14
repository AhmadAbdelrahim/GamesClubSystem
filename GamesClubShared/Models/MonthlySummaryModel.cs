using System;

namespace GamesClubShared.Models
{
    public sealed record MonthlySummaryModel
    {
        public int MonthlySummaryId { get; init; }
        public int Year { get; init; }
        public int Month { get; init; }
        public string SummaryMonth { get; init; } = string.Empty; // YYYY-MM
        public int TotalSessions { get; init; }
        public decimal TotalRevenue { get; init; }
        public decimal TotalDiscount { get; init; }
        public decimal TotalPending { get; init; }
        public decimal CashPayments { get; init; }
        public decimal CardPayments { get; init; }
        public decimal DigitalPayments { get; init; }
        public decimal NetProfit { get; init; }
        public int? GeneratedByUserId { get; init; }
        public DateTime CreatedAt { get; init; }
        public string? TopGame { get; init; }
        public string? TopPlayer { get; init; }
        public int AverageSessionDuration { get; init; }

        // خصائص مساعدة للعرض
        public string MonthName => new DateTime(Year, Month, 1).ToString("MMMM yyyy");
        public string RevenueText => TotalRevenue.ToString("F2");
        public string ProfitText => NetProfit.ToString("F2");
        public string AvgDurationText => TimeSpan.FromSeconds(AverageSessionDuration).ToString(@"hh\:mm\:ss");
    }
}