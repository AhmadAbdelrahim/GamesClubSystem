using System;

namespace GamesClubShared.Models
{
    /// <summary>
    /// نموذج بيانات الطاولة (الجهاز)
    /// </summary>
    public sealed record GameTableModel
    {
        public int GameTableId { get; init; }
        public int GameTypeId { get; init; }
        public int TableNumber { get; init; }
        public string TableName { get; init; } = string.Empty;
        public string? Location { get; init; }
        public decimal HourlyRate { get; init; }
        public bool IsAvailable { get; init; } = true;
        public int MaxPlayers { get; init; } = 2;
        public string? Notes { get; init; }
        public DateTime CreatedAt { get; init; } = DateTime.Now;
        public DateTime UpdatedAt { get; init; } = DateTime.Now;

        // خصائص مساعدة للعرض
        public string Status => IsAvailable ? "Available" : "Occupied";
        public string DisplayName => $"{TableName} ({GameTypeId})";

        public override string ToString() => TableName;
    }
}