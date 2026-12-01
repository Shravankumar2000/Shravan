using System.ComponentModel.DataAnnotations;

namespace Shravan.API.Models.DTO
{
    public class ResendLoginOtpRequestDto
    {
        [Required]
        [EmailAddress]
        public string Username { get; set; } = string.Empty;

        [Required]
        public string Channel { get; set; } = "Email";
    }
}