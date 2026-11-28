using System.ComponentModel.DataAnnotations;

namespace Shravan.API.Models.DTO
{
    public class VerifyOtpRequestDto
    {
        [Required]
        [EmailAddress]
        public string Username { get; set; } = string.Empty;

        [Required]
        [StringLength(6, MinimumLength = 6, ErrorMessage = "OTP must be 6 digits.")]
        public string OtpCode { get; set; } = string.Empty;

        // Must match the channel used when generating the OTP ("Email" or "Phone")
        [Required]
        public string Channel { get; set; } = "Email";
    }
}
