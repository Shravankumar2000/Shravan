using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Shravan.API.Services
{
    public class MockSmsOtpSender : IOtpSender
    {
        private readonly ILogger<MockSmsOtpSender> logger;
        private readonly IWebHostEnvironment environment;

        public MockSmsOtpSender(ILogger<MockSmsOtpSender> logger, IWebHostEnvironment environment)
        {
            this.logger = logger;
            this.environment = environment;
        }

        public string Channel => "Phone";

        public Task SendOtpAsync(string destination, string otpCode, string purpose)
        {
            // Never simulate SMS delivery outside Development.
            if (!environment.IsDevelopment())
                throw new InvalidOperationException("Mock SMS sender is available only in Development.");

            logger.LogInformation("========== MOCK SMS OTP ==========");
            logger.LogInformation("Purpose: {Purpose}", purpose);
            logger.LogInformation("Mobile Number: {MobileNumber}", destination);
            logger.LogInformation("OTP: {OtpCode}", otpCode);
            logger.LogInformation("==================================");

            return Task.CompletedTask;
        }
    }
}