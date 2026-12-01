using System.ComponentModel.DataAnnotations;

namespace Shravan.API.Models.DTO
{
    public class ConfirmEmailRequestDto
    {
        [Required]
        [EmailAddress]
        public string Username { get; set; } = string.Empty;

        [Required]
        [RegularExpression(@"^\d{6}$")]
        public string OtpCode { get; set; } = string.Empty;
    }
}