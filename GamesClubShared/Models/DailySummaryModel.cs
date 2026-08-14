using System;

namespace GamesClubShared.Models
{
    public sealed record DailySummaryModel
    {
        public int DailySummaryId { get; init; }
        public DateTime SummaryDate { get; init; }
        public int TotalSessions { get; init; }
        public decimal TotalRevenue { get; init; }
        public decimal TotalDiscount { get; init; }
        public decimal TotalPending { get; init; }
        public decimal CashPayments { get; init; }
        public decimal CardPayments { get; init; }
        public decimal DigitalPayments { get; init; }
        public decimal NetProfit { get; init; }
        public int? GeneratedByUserId { get; init; }
        public DateTime GeneratedAt { get; init; }

        // خصائص مساعدة للعرض
        public string DateText => SummaryDate.ToString("dd/MM/yyyy");
        public string RevenueText => TotalRevenue.ToString("F2");
        public string ProfitText => NetProfit.ToString("F2");
    }
}