using System;
using System.Collections.Generic;
using System.Text;

namespace GamesClub_DataAL
{
    /// <summary>
    /// نموذج بيانات اللاعب — بديل الـ 15 معامل ref
    /// record: immutable بشكل افتراضي + Equals/ToString مجاني
    /// </summary>
    public sealed record PlayerModel
    {
        public int PlayerId { get; init; }
        public string PlayerName { get; init; } = string.Empty;
        public string? PhoneNumber { get; init; }   // nullable — اختياري
        public string? Email { get; init; }
        public int TotalSessions { get; init; }
        public decimal TotalSpent { get; init; }
        public bool IsRegular { get; init; }
        public double DiscountPercentage { get; init; }
        public int? PreferredGameTypeId { get; init; }   // FK — int? مش string
        public int? PreferredTableId { get; init; }   // FK — int? مش string
        public bool IsActive { get; init; } = true;
        public DateTime CreatedAt { get; init; } = DateTime.Now;
        public DateTime? LastSessionDate { get; init; }   // nullable — قد لا يلعب بعد
        public DateTime UpdatedAt { get; init; } = DateTime.Now;
        public string? Notes { get; init; }
    }
}
