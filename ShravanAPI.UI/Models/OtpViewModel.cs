using System.ComponentModel.DataAnnotations;

namespace ShravanAPI.UI.Models
{
    public class OtpViewModel
    {
        [Required]
        [RegularExpression(@"^\d{6}$", ErrorMessage = "Enter a valid 6-digit OTP.")]
        public string OtpCode { get; set; } = string.Empty;
    }
}