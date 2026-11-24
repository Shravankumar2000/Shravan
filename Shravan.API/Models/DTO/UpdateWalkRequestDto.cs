using System.ComponentModel.DataAnnotations;

namespace Shravan.API.Models.DTO
{
    public class UpdateWalkRequestDto
    {

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [MaxLength(5000)]
        public string Description { get; set; } = string.Empty;

        [Required]
        [Range(0, 50)]
        public double LengthInKM { get; set; }

        [Required]
        //[Url]
        public string? WalkImageUrl { get; set; }

        [Required]
        public Guid DifficultyId { get; set; }

        [Required]
        public Guid RegionId { get; set; }
    }
}
