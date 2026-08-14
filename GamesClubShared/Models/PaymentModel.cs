using System;

namespace GamesClubShared.Models
{
    public sealed record PaymentModel
    {
        public int PaymentId { get; init; }
        public int PaidByUserId { get; init; }
        public int SessionId { get; init; }
        public string? TransactionRef { get; init; }
        public string? ReceiptNumber { get; init; }
        public decimal Amount { get; init; }
        public DateTime PaymentDate { get; init; } = DateTime.Now;
        public string PaymentMethod { get; init; } = "Cash"; // Cash, Card, Online
        public string Status { get; init; } = "Pending"; // Pending, Completed, Failed
        public DateTime CreatedAt { get; init; } = DateTime.Now;
        public DateTime UpdatedAt { get; init; } = DateTime.Now;
        public int? CreatedBy { get; init; }
        public int? UpdatedBy { get; init; }
        public string? Notes { get; init; }

        public override string ToString() => $"Payment #{PaymentId} -{Amount:C} -{Status}";
    }
}