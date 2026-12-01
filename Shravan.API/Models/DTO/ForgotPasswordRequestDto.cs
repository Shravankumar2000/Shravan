using System.ComponentModel.DataAnnotations;

namespace Shravan.API.Models.DTO
{
    public class ForgotPasswordRequestDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
    }
}