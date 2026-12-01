using System.ComponentModel.DataAnnotations;

namespace Shravan.API.Models.DTO
{
    public class VerifyOtpRequestDto
    {
        [Required]
        [EmailAddress]
        public string Username { get; set; } = string.Empty;

        [Required]
        [RegularExpression(@"^\d{6}$",
            ErrorMessage = "Enter a valid 6-digit OTP.")]
        public string OtpCode { get; set; } = string.Empty;

        [Required]
        public string Channel { get; set; } = "Email";
    }
}