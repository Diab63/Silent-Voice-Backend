namespace Silent_Voice.Services.Interfaces
{
    public interface IEmailService
    {
        Task SendEmailConfirmationOtpAsync(string toEmail, string userName, string otp);
        Task SendPasswordResetOtpAsync(string toEmail, string userName, string otp);
    }
}
