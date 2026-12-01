namespace Shravan.API.Services
{
    public interface IOtpService
    {
        Task<(string Code, DateTime ExpiresAtUtc)> GenerateOtpAsync(string userId, string purpose, string channel);
        Task<bool> VerifyOtpAsync(string userId, string purpose, string channel, string code);
    }
}