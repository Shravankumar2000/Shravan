using System.ComponentModel.DataAnnotations;

namespace ShravanAPI.UI.Models
{
    public class LoginViewModel
    {
        [Required]
        [EmailAddress]
        public string Username { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Required]
        public string OtpChannel { get; set; } = "Email";
    }
}