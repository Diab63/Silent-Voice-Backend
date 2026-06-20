using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using Silent_Voice.Helpers;
using Silent_Voice.Services.Interfaces;

namespace Silent_Voice.Services.Implementations
{
    public class EmailService : IEmailService
    {
        private readonly string _smtpHost;
        private readonly int _smtpPort;
        private readonly string _smtpUsername;
        private readonly string _smtpPassword;
        private readonly string _fromEmail;
        private readonly string _fromName;

        public EmailService(IConfiguration configuration)
        {
            _smtpHost = "smtp.gmail.com";
            _smtpPort = 587;

            _smtpUsername = configuration["Email:SmtpUsername"]
                ?? throw new Exception("Missing Email:SmtpUsername in configuration");

            _smtpPassword = configuration["Email:SmtpPassword"]
                ?? throw new Exception("Missing Email:SmtpPassword in configuration");

            _fromEmail = configuration["Email:FromEmail"]
                ?? _smtpUsername;

            _fromName = "Silent Voice Team";
        }

        public async Task SendEmailConfirmationOtpAsync(string toEmail, string userName, string otp)
        {
            var subject = "Confirm Your Email - Silent Voice";
            var body = $@"
                <html>
                <body style='font-family: Arial, sans-serif;'>
                    <h2>Welcome to Silent Voice, {userName}!</h2>
                    <p>Thank you for registering. Please confirm your email address by entering the OTP below:</p>
                    <div style='background-color: #f0f0f0; padding: 15px; text-align: center; font-size: 24px; font-weight: bold; letter-spacing: 5px;'>
                        {otp}
                    </div>
                    <p>This OTP will expire in <strong>10 minutes</strong>.</p>
                    <p>If you didn't create an account, please ignore this email.</p>
                    <br>
                    <p>Best regards,<br>Silent Voice Team</p>
                </body>
                </html>";

            await SendEmailAsync(toEmail, subject, body);
        }

        public async Task SendPasswordResetOtpAsync(string toEmail, string userName, string otp)
        {
            var subject = "Reset Your Password - Silent Voice";
            var body = $@"
                <html>
                <body style='font-family: Arial, sans-serif;'>
                    <h2>Password Reset Request</h2>
                    <p>Hello {userName},</p>
                    <p>We received a request to reset your password. Use the OTP below to proceed:</p>
                    <div style='background-color: #f0f0f0; padding: 15px; text-align: center; font-size: 24px; font-weight: bold; letter-spacing: 5px;'>
                        {otp}
                    </div>
                    <p>This OTP will expire in <strong>10 minutes</strong>.</p>
                    <p>If you didn't request a password reset, please ignore this email.</p>
                    <br>
                    <p>Best regards,<br>Silent Voice Team</p>
                </body>
                </html>";

            await SendEmailAsync(toEmail, subject, body);
        }

        private async Task SendEmailAsync(string toEmail, string subject, string body)
        {
            Console.WriteLine($"DEBUG - Host: '{_smtpHost}'");
            Console.WriteLine($"DEBUG - Port: {_smtpPort}");
            Console.WriteLine($"DEBUG - Username: '{_smtpUsername ?? "NULL"}'");
            Console.WriteLine($"DEBUG - Password: '{(_smtpPassword == null ? "NULL" : "SET")}'");
            Console.WriteLine($"DEBUG - FromEmail: '{_fromEmail ?? "NULL"}'");
            Console.WriteLine($"DEBUG - FromName: '{_fromName ?? "NULL"}'");

            try
            {
                var message = new MimeMessage();
                message.From.Add(new MailboxAddress(_fromName, _fromEmail));
                message.To.Add(new MailboxAddress("", toEmail));
                message.Subject = subject;
                message.Body = new TextPart("html") { Text = body };

                using var client = new SmtpClient();
                await client.ConnectAsync(_smtpHost, _smtpPort, SecureSocketOptions.StartTls);
                await client.AuthenticateAsync(_smtpUsername, _smtpPassword);
                await client.SendAsync(message);
                await client.DisconnectAsync(true);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Email failed: {ex.Message} | Inner: {ex.InnerException?.Message}");
                throw new Exception($"Failed to send email: {ex.Message}");
            }
        }
    }
}