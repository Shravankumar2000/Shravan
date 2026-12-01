namespace ShravanAPI.UI.Models.DTO
{
    public class ConfirmEmailRequestDto
    {
        public string Username { get; set; } = string.Empty;
        public string OtpCode { get; set; } = string.Empty;
    }
}