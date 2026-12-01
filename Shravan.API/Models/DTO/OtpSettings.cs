namespace Shravan.API.Models.DTO
{
    public class OtpSettings
    {
        public int Length { get; set; } = 6;
        public int ExpiryMinutes { get; set; } = 3;
        public int MaxFailedAttempts { get; set; } = 5;
        public int MaxResends { get; set; } = 3;
        public int ResendWindowMinutes { get; set; } = 15;
        public string HashKey { get; set; } = string.Empty;
    }
}