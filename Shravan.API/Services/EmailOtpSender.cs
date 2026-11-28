using System.Net;
using System.Net.Mail;

namespace Shravan.API.Services
{
    public class EmailOtpSender : IOtpSender
    {
        private readonly IConfiguration configuration;
        private readonly ILogger<EmailOtpSender> logger;

        public string Channel => "Email";

        public EmailOtpSender(IConfiguration configuration, ILogger<EmailOtpSender> logger)
        {
            this.configuration = configuration;
            this.logger = logger;
        }

        public async Task SendOtpAsync(string destination, string otpCode, string purpose)
        {
            var smtpHost = configuration["EmailSettings:SmtpHost"] ?? "smtp.gmail.com";
            var smtpPort = int.Parse(configuration["EmailSettings:SmtpPort"] ?? "587");
            var senderEmail = configuration["EmailSettings:SenderEmail"];
            var appPassword = configuration["EmailSettings:AppPassword"];

            if (string.IsNullOrWhiteSpace(senderEmail) || string.IsNullOrWhiteSpace(appPassword))
            {
                logger.LogWarning("[DEV EMAIL OTP FALLBACK] To: {Email} | Purpose: {Purpose} | OTP Code: {OtpCode}",
                    destination, purpose, otpCode);
                return;
            }

            using var client = new SmtpClient(smtpHost, smtpPort)
            {
                Credentials = new NetworkCredential(senderEmail, appPassword),
                EnableSsl = true
            };

            var mailMessage = new MailMessage
            {
                From = new MailAddress(senderEmail, "Bharat Trails Security"),
                Subject = $"Your Bharat Trails Verification Code: {otpCode}",
                IsBodyHtml = true,
                Body = $@"
                    <div style='font-family:Segoe UI,Arial,sans-serif;max-width:480px;margin:auto;padding:20px;border:1px solid #e2e8f0;border-radius:8px;'>
                        <h2 style='color:#1e3a8a;margin-top:0;'>Bharat Trails Verification</h2>
                        <p>Use the following 6-digit code to complete your <strong>{purpose}</strong>:</p>
                        <div style='font-size:28px;font-weight:bold;letter-spacing:6px;color:#0f172a;background:#f1f5f9;padding:12px;text-align:center;border-radius:6px;margin:16px 0;'>
                            {otpCode}
                        </div>
                        <p style='color:#64748b;font-size:12px;'>This code expires shortly. If you did not request this, please ignore this email.</p>
                    </div>"
            };
            mailMessage.To.Add(destination);

            await client.SendMailAsync(mailMessage);
            logger.LogInformation("OTP Email sent successfully to {Email} for {Purpose}", destination, purpose);
        }
    }
}
