using System.ComponentModel.DataAnnotations;

namespace Shravan.API.Models.DTO
{
    public class RegisterRequestDto
    {
        [Required]
        [DataType(DataType.EmailAddress)]
        public string Username { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        // Optional phone number so users can choose SMS OTP during 2FA login
        [Phone]
        public string? PhoneNumber { get; set; }

        public string[] Roles { get; set; } = Array.Empty<string>();
    }
}
