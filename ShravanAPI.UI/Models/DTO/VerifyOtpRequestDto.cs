namespace ShravanAPI.UI.Models.DTO
{
    public class VerifyOtpRequestDto
    {
        public string Username { get; set; } = string.Empty;
        public string OtpCode { get; set; } = string.Empty;
        public string Channel { get; set; } = "Email";
    }
}