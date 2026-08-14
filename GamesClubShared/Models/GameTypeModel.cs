namespace GamesClubShared.Models
{
    public sealed record GameTypeModel
    {
        public int Id { get; init; }
        public string Name { get; init; } = string.Empty; // 'Pool', 'PlayStation', 'TableTennis'
        public string? Description { get; init; }
        public string? Icon { get; init; }
        public string? Color { get; init; }
        public bool IsActive { get; init; } = true;
        public int DisplayOrder { get; init; }
        public DateTime CreatedAt { get; init; } = DateTime.Now;
        public DateTime UpdatedAt { get; init; } = DateTime.Now;

        public override string ToString() => Name;
    }
}