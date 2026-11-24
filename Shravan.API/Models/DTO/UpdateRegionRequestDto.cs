using System.ComponentModel.DataAnnotations;

namespace Shravan.API.Models.DTO
{
    public class UpdateRegionRequestDto
    {
        [Required]
        [MinLength(3, ErrorMessage = "Code should be 3 characters")]
        [MaxLength(3, ErrorMessage = "Code should be 3 characters")]
        public string Code { get; set; } = string.Empty;


        [Required]
        [MaxLength(100, ErrorMessage = "Code should be 100 characters")]
        public string Name { get; set; } = string.Empty;

        //[Url]
        public string? RegionImageUrl { get; set; } = string.Empty;
    }
}
