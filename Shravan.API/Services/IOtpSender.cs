namespace Shravan.API.Services
{
    public interface IOtpSender
    {
        string Channel { get; }
        Task SendOtpAsync(string destination, string otpCode, string purpose);
    }
}
