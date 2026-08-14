// في GamesClubShared → QueueItemModel.cs
namespace GamesClubShared.Models
{
    public sealed record WaitingQueueModel
    {
        public int QueueId { get; init; }
        public string PlayerName { get; init; } = string.Empty;
        public int? PlayerId { get; init; }
        public int GameTypeId { get; init; }
        public string? TablePref { get; init; }
        public int Position { get; init; }
        public string Status { get; init; } = "Waiting"; // Waiting, Called, Served, Cancelled
        public int? EstimatedWaitTime { get; init; }
        public bool NotificationSent { get; init; }
        public DateTime AddedAt { get; init; } = DateTime.Now;
        public DateTime? CalledAt { get; init; }
        public DateTime? ServedAt { get; init; }
        public DateTime? CancelledAt { get; init; }
        public string? CancelledReason { get; init; }

        public bool IsWaiting => Status == "Waiting";
        public override string ToString() => $"{PlayerName} (Position:{Position})";
    }
}