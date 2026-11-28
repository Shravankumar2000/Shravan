using System.ComponentModel.DataAnnotations;

namespace Shravan.API.Models.DTO
{
    public class LoginRequestDto
    {
        [Required]
        [DataType(DataType.EmailAddress)]
        public string Username { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        // Delivery channel chosen by the user: "Email" (default) or "Phone"
        public string OtpChannel { get; set; } = "Email";
    }
}
