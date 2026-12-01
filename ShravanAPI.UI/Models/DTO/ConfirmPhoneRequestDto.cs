namespace ShravanAPI.UI.Models.DTO
{
    public class ConfirmPhoneRequestDto
    {
        public string Username { get; set; } = string.Empty;
        public string OtpCode { get; set; } = string.Empty;
    }
}