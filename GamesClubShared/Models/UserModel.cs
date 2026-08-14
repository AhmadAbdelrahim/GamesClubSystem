namespace GamesClubShared.Models
{
    /// <summary>
    /// نموذج بيانات المستخدم الكامل (DTO)
    /// يُستخدم لنقل البيانات بين جميع الطبقات
    /// </summary>
    public sealed record UserModel
    {
        // ══════════════════════════════════════
        // خصائص قاعدة البيانات
        // ══════════════════════════════════════
        public int UserId { get; init; }
        public string Username { get; init; } = string.Empty;
        public string Password { get; init; } = string.Empty; // مشفر
        public string FullName { get; init; } = string.Empty;
        public string Email { get; init; } = string.Empty;
        public string PhoneNumber { get; init; } = string.Empty;
        public string Role { get; init; } = string.Empty;
        public bool IsActive { get; init; } = true;
        public DateTime LastLoginAt { get; init; } = DateTime.Now;
        public DateTime CreatedAt { get; init; } = DateTime.Now;
        public DateTime UpdatedAt { get; init; } = DateTime.Now;
        public int CreatedBy { get; init; }
        public int UpdatedBy { get; init; }

        // ══════════════════════════════════════
        // دوال مساعدة للصلاحيات
        // ══════════════════════════════════════
        // خصائص مساعدة تعتمد على البيانات فقط
        public bool IsAdmin => Role == "Admin";
        public bool IsCashier => Role is "Cashier" or "Admin";

        // ══════════════════════════════════════
        // ToString للمساعدة في الـ Debug
        // ══════════════════════════════════════
        public override string ToString() => $"{Username} ({Role})";
    }
}