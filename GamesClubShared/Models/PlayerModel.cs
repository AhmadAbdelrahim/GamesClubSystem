namespace GamesClubShared.Models
{
    /// <summary>
    /// نموذج بيانات اللاعب الكامل (DTO)
    /// يُستخدم لنقل البيانات بين جميع الطبقات
    /// </summary>
    public sealed record PlayerModel
    {
        // ══════════════════════════════════════
        // خصائص قاعدة البيانات
        // ══════════════════════════════════════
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
        public byte[]? ProfileImage { get; init; }

        // ══════════════════════════════════════
        // خصائص مساعدة (تحتاج إلى بيانات إضافية من جداول أخرى، لكن يمكن إضافتها لاحقاً)
        // ══════════════════════════════════════
        public bool IsActiveDisplay => IsActive;

        public string Status => IsActive ? "Active" : "Inactive";

        // خاصية مساعدة للعرض
        public string DisplayName => $"{PlayerName} ({(IsActive ? "نشط" : "غير نشط")})";

        // ══════════════════════════════════════
        // ToString للمساعدة في الـ Debug
        // ══════════════════════════════════════
        public override string ToString() => $"{PlayerName} -{TotalSessions} جلسات";
    }
}