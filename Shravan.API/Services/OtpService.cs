using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Shravan.API.Data;
using Shravan.API.Models.DTO;
using Shravan.API.Models.Entities;
using System.Security.Cryptography;
using System.Text;

namespace Shravan.API.Services
{
    public class OtpService : IOtpService
    {
        private readonly NZWalksAuthDbContext dbContext;
        private readonly OtpSettings settings;

        public OtpService(NZWalksAuthDbContext dbContext, IOptions<OtpSettings> options)
        {
            this.dbContext = dbContext;
            settings = options.Value;

            if (settings.Length != 6 || settings.ExpiryMinutes <= 0 || settings.MaxFailedAttempts <= 0 || settings.MaxResends < 0 || settings.ResendWindowMinutes <= 0 || Encoding.UTF8.GetByteCount(settings.HashKey) < 32)
                throw new InvalidOperationException("OTP configuration is invalid.");
        }

        public async Task<(string Code, DateTime ExpiresAtUtc)> GenerateOtpAsync(string userId, string purpose, string channel)
        {
            var now = DateTime.UtcNow;

            // Retrieve the latest OTP for this operation.
            var previousOtp = await dbContext.UserOtps.Where(x => x.UserId == userId && x.Purpose == purpose && x.Channel == channel).OrderByDescending(x => x.CreatedAtUtc).FirstOrDefaultAsync();

            var resendCount = 0;

            if (previousOtp != null && previousOtp.IsInvalidated && now <= previousOtp.CreatedAtUtc.AddMinutes(settings.ResendWindowMinutes))
            {
                resendCount = previousOtp.ResendCount;

                if (resendCount >= settings.MaxResends)
                    throw new InvalidOperationException("Maximum OTP resend limit reached. Please try again later.");

                resendCount++;
            }

            // Invalidate the previous active OTP.
            var activeOtps = await dbContext.UserOtps.Where(x => x.UserId == userId && x.Purpose == purpose && x.Channel == channel && !x.IsConsumed).ToListAsync();

            foreach (var otp in activeOtps)
            {
                otp.IsConsumed = true;
                otp.IsInvalidated = true;
                otp.ConsumedAtUtc = now;
            }

            var code = RandomNumberGenerator.GetInt32(0, 1_000_000).ToString("D6");
            var expiresAt = now.AddMinutes(settings.ExpiryMinutes);

            dbContext.UserOtps.Add(new UserOtp
            {
                UserId = userId,
                Purpose = purpose,
                Channel = channel,
                CodeHash = HashCode(userId, purpose, channel, code),
                CreatedAtUtc = now,
                ExpiresAtUtc = expiresAt,
                FailedAttempts = 0,
                ResendCount = resendCount,
                IsConsumed = false,
                IsInvalidated = false
            });

            await dbContext.SaveChangesAsync();

            return (code, expiresAt);
        }

        public async Task<bool> VerifyOtpAsync(string userId, string purpose, string channel, string code)
        {
            if (string.IsNullOrWhiteSpace(code) || code.Length != 6 || !code.All(char.IsDigit))
                return false;

            var now = DateTime.UtcNow;

            var otp = await dbContext.UserOtps.Where(x => x.UserId == userId && x.Purpose == purpose && x.Channel == channel && !x.IsConsumed && !x.IsInvalidated).OrderByDescending(x => x.CreatedAtUtc).FirstOrDefaultAsync();

            if (otp == null || otp.ExpiresAtUtc <= now || otp.FailedAttempts >= settings.MaxFailedAttempts)
                return false;

            var suppliedHash = HashCode(userId, purpose, channel, code);
            var expectedHash = Convert.FromHexString(otp.CodeHash);
            var actualHash = Convert.FromHexString(suppliedHash);

            if (!CryptographicOperations.FixedTimeEquals(expectedHash, actualHash))
            {
                otp.FailedAttempts++;

                if (otp.FailedAttempts >= settings.MaxFailedAttempts)
                {
                    otp.IsConsumed = true;
                    otp.ConsumedAtUtc = now;
                }

                await dbContext.SaveChangesAsync();
                return false;
            }

            // Consume the OTP after successful verification.
            otp.IsConsumed = true;
            otp.ConsumedAtUtc = now;

            await dbContext.SaveChangesAsync();

            return true;
        }

        private string HashCode(string userId, string purpose, string channel, string code)
        {
            var input = $"{userId}:{purpose}:{channel}:{code}";
            var key = Encoding.UTF8.GetBytes(settings.HashKey);
            var bytes = HMACSHA256.HashData(key, Encoding.UTF8.GetBytes(input));

            return Convert.ToHexString(bytes);
        }
    }
}