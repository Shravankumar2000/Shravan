using Microsoft.Extensions.Logging;

namespace Shravan.API.Services
{
    public class MockSmsOtpSender : IOtpSender
    {
        private readonly ILogger<MockSmsOtpSender> logger;
        private readonly IWebHostEnvironment environment;
        private readonly IConfiguration configuration;

        public MockSmsOtpSender(
            ILogger<MockSmsOtpSender> logger,
            IWebHostEnvironment environment,
            IConfiguration configuration)
        {
            this.logger = logger;
            this.environment = environment;
            this.configuration = configuration;
        }

        public string Channel => "Phone";

        public Task SendOtpAsync(string destination, string otpCode, string purpose)
        {
            bool allowMockSmsInProduction =
                configuration.GetValue<bool>("OtpSettings:AllowMockSmsInProduction");

            if (!environment.IsDevelopment() && !allowMockSmsInProduction)
            {
                throw new InvalidOperationException(
                    "Mock SMS sender is disabled outside Development.");
            }

            logger.LogWarning("========== MOCK SMS OTP (TEST ONLY) ==========");
            logger.LogWarning("Purpose: {Purpose}", purpose);
            logger.LogWarning("Mobile Number: {MobileNumber}", destination);
            logger.LogWarning("OTP: {OtpCode}", otpCode);
            logger.LogWarning("==============================================");

            return Task.CompletedTask;
        }
    }
}