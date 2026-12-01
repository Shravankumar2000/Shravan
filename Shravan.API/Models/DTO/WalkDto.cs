namespace Shravan.API.Models.DTO
{
    public class WalkDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public double LengthInKM { get; set; }
        public string? WalkImageUrl { get; set; }

        // Populated through AutoMapper.
        public RegionDto Region { get; set; } = null!;
        public DifficultyDto Difficulty { get; set; } = null!;
    }
}