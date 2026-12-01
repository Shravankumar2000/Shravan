namespace Shravan.API.Models.Domain
{
    public class Walk
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public double LengthInKM { get; set; }
        public string? WalkImageUrl { get; set; }

        public Guid DifficultyId { get; set; }
        public Guid RegionId { get; set; }

        // Navigation properties populated by Entity Framework Core.
        public Difficulty Difficulty { get; set; } = null!;
        public Region Region { get; set; } = null!;
    }
}