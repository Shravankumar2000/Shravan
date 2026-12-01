using System.Net;
using System.Net.Mail;
using System.Text.Encodings.Web;

namespace Shravan.API.Services
{
    public class EmailOtpSender : IOtpSender , IEmailSender
    {
        private readonly IConfiguration configuration;
        private readonly ILogger<EmailOtpSender> logger;

        public string Channel => "Email";

        public EmailOtpSender(IConfiguration configuration, ILogger<EmailOtpSender> logger)
        {
            this.configuration = configuration;
            this.logger = logger;
        }

        public async Task SendEmailAsync(string destination, string subject, string htmlBody)

        {
            var smtpHost = configuration["EmailSettings:SmtpHost"];
            var smtpPortValue = configuration["EmailSettings:SmtpPort"];
            var smtpUsername = configuration["EmailSettings:SmtpUsername"];
            var senderEmail = configuration["EmailSettings:SenderEmail"];
            var smtpPassword = configuration["EmailSettings:AppPassword"];

            if (string.IsNullOrWhiteSpace(smtpHost) ||
                !int.TryParse(smtpPortValue, out var smtpPort) ||
                string.IsNullOrWhiteSpace(smtpUsername) ||
                string.IsNullOrWhiteSpace(senderEmail) ||
                string.IsNullOrWhiteSpace(smtpPassword))
            {
                throw new InvalidOperationException("Email SMTP configuration is missing or invalid.");

            }

            using var client = new SmtpClient(smtpHost, smtpPort)
            {
                Credentials = new NetworkCredential(smtpUsername, smtpPassword),
                EnableSsl = true
            };

            using var mailMessage = new MailMessage
            {
                From = new MailAddress(senderEmail, "Bharat Trails Security"),
                Subject = subject,
                Body = htmlBody,
                IsBodyHtml = true
            };

            mailMessage.To.Add(destination);

            await client.SendMailAsync(mailMessage);

            logger.LogInformation("Email sent successfully to {Email}", destination);


        }

        public async Task SendOtpAsync(string destination, string otpCode, string purpose)
        {
            // Read SMTP configuration.
            var smtpHost = configuration["EmailSettings:SmtpHost"];
            var smtpPortValue = configuration["EmailSettings:SmtpPort"];
            var smtpUsername = configuration["EmailSettings:SmtpUsername"];
            var senderEmail = configuration["EmailSettings:SenderEmail"];
            var smtpPassword = configuration["EmailSettings:AppPassword"];

            // Validate configuration before attempting delivery.
            if (string.IsNullOrWhiteSpace(smtpHost) ||
                !int.TryParse(smtpPortValue, out var smtpPort) ||
                string.IsNullOrWhiteSpace(smtpUsername) ||
                string.IsNullOrWhiteSpace(senderEmail) ||
                string.IsNullOrWhiteSpace(smtpPassword))
            {
                throw new InvalidOperationException("Email SMTP configuration is missing or invalid.");

            }

            // Configure SMTP client.
            using var client = new SmtpClient(smtpHost, smtpPort)
            {
                Credentials = new NetworkCredential(smtpUsername,smtpPassword),

                EnableSsl = true
            };

            // Encode dynamic HTML content.
            var safePurpose = HtmlEncoder.Default.Encode(purpose);
            var safeOtpCode = HtmlEncoder.Default.Encode(otpCode);

            using var mailMessage = new MailMessage
            {
                From = new MailAddress(senderEmail, "Bharat Trails Security"),



                Subject = "Your Bharat Trails Verification Code",

                IsBodyHtml = true,

                Body = $@"
                    <div style='font-family:Segoe UI,Arial,sans-serif;
                                max-width:480px;margin:auto;padding:20px;
                                border:1px solid #e2e8f0;border-radius:8px;'>

                        <h2 style='color:#1e3a8a;margin-top:0;'>
                            Bharat Trails Verification
                        </h2>

                        <p>
                            Use the following 6-digit code to complete
                            your <strong>{safePurpose}</strong>:
                        </p>

                        <div style='font-size:28px;font-weight:bold;
                                    letter-spacing:6px;color:#0f172a;
                                    background:#f1f5f9;padding:12px;
                                    text-align:center;border-radius:6px;
                                    margin:16px 0;'>

                            {safeOtpCode}

                        </div>

                        <p style='color:#64748b;font-size:12px;'>
                            This code expires shortly.
                            If you did not request this, please ignore this email.
                        </p>

                    </div>"
            };

            mailMessage.To.Add(destination);

            // Send email asynchronously.
            await client.SendMailAsync(mailMessage);

            logger.LogInformation("OTP email sent successfully to {Email} for {Purpose}", destination, purpose);

        }
    }
}