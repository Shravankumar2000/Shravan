using Microsoft.Extensions.Logging;

namespace Shravan.API.Services
{
    public class MockSmsOtpSender : IOtpSender
    {
        private readonly ILogger<MockSmsOtpSender> logger;

        public MockSmsOtpSender(ILogger<MockSmsOtpSender> logger)
        {
            this.logger = logger;
        }

        public string Channel => "Phone";

        public Task SendOtpAsync(string destination, string otpCode, string purpose)
        {
            logger.LogInformation("========== MOCK SMS OTP ==========");
            logger.LogInformation("Purpose: {Purpose}", purpose);
            logger.LogInformation("Mobile Number: {MobileNumber}", destination);
            logger.LogInformation("OTP: {OtpCode}", otpCode);
            logger.LogInformation("==================================");

            return Task.CompletedTask;
        }
    }
}