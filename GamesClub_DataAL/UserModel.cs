namespace GamesClub_DataAL
{
    public sealed record UserModel
    {
        public int UserId { get; init; }
        public string Username { get; init; } = string.Empty;
        public string Password { get; init; } = string.Empty;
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
    }
}
