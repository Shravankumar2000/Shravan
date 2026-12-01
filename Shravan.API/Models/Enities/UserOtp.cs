namespace Shravan.API.Models.Entities
{
    public class UserOtp
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public string UserId { get; set; } = string.Empty;

        public string Purpose { get; set; } = string.Empty;

        public string Channel { get; set; } = string.Empty;

        public string CodeHash { get; set; } = string.Empty;

        public DateTime CreatedAtUtc { get; set; }

        public DateTime ExpiresAtUtc { get; set; }

        public DateTime? ConsumedAtUtc { get; set; }

        public int FailedAttempts { get; set; }

        public int ResendCount { get; set; }

        public bool IsConsumed { get; set; }

        // Distinguishes an invalidated OTP from a successfully consumed OTP.
        public bool IsInvalidated { get; set; }
    }
}