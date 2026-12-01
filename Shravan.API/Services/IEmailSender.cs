namespace Shravan.API.Services
{
    public interface IEmailSender
    {
        Task SendEmailAsync(string destination, string subject, string htmlBody);

    }
}