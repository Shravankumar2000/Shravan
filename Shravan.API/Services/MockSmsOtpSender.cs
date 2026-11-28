namespace Shravan.API.Services
{
    public class MockSmsOtpSender : IOtpSender
    {

        private readonly ILogger<MockSmsOtpSender> logger;

        public string Channel => "Phone";

        public MockSmsOtpSender(ILogger<MockSmsOtpSender> logger)
        {
            this.logger = logger;
        }

        public Task SendOtpAsync(string destination, string otpCode, string purpose)
        {
            logger.LogInformation("==================================================");
            logger.LogInformation("[SIMULATED SMS GATEWAY] To: {PhoneNumber}", destination);
            logger.LogInformation("[SMS BODY] Bharat Trails {Purpose} OTP: {OtpCode}. Valid for 5 mins.", purpose, otpCode);
            logger.LogInformation("==================================================");

            return Task.CompletedTask;
        }

    }
}
