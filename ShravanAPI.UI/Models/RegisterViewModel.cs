using System.ComponentModel.DataAnnotations;

namespace ShravanAPI.UI.Models
{
    public class RegisterViewModel
    {
        [Required]
        [EmailAddress]
        public string Username { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Password)]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters.")]
        public string Password { get; set; } = string.Empty;

        [Required]
        [Phone]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required]
        public List<string> Roles { get; set; } = new List<string>();
    }
}