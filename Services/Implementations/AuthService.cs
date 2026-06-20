using Google.Apis.Auth;
using Silent_Voice.Data;
using Silent_Voice.DTOs.Auth;
using Silent_Voice.Helpers;
using Silent_Voice.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Silent_Voice.Services.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly ApplicationDbContext _context;
        private readonly IEmailService _emailService;
        private readonly JwtHelper _jwtHelper;
        private readonly IConfiguration _configuration;

        private const int OTP_EXPIRY_MINUTES = 10;
        private const int OTP_MAX_ATTEMPTS = 5;

        public AuthService(
            ApplicationDbContext context,
            IEmailService emailService,
            JwtHelper jwtHelper, IConfiguration configuration)
        {
            _context = context;
            _emailService = emailService;
            _jwtHelper = jwtHelper;
            _configuration = configuration;
        }

      
        public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto)
        {
            var existingUser = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == dto.Email);

            if (existingUser != null)
            {
                if (existingUser.IsEmailConfirmed)
                    throw new Exception("Email already registered and confirmed. Please login.");
                else
                    throw new Exception("Email already registered but not confirmed. Please check your email for OTP or request a new one.");
            }

            var otp = "123456";
            //var otp = GenerateOtp();

            var user = new Models.AppUser
            {
                FName = dto.FName,
                LName = dto.LName,
                Email = dto.Email,
                Password = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                IsEmailConfirmed = false,
                EmailConfirmationOtp = otp,
                EmailOtpExpiry = DateTime.UtcNow.AddMinutes(OTP_EXPIRY_MINUTES),
                CreatedAt = DateTime.UtcNow
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            await _emailService.SendEmailConfirmationOtpAsync(user.Email, user.FName, otp);

            return new AuthResponseDto
            {
                UserID = user.UserID,
                FName = user.FName,
                LName = user.LName,
                Email = user.Email,
                Token = string.Empty,
                Message = "Registration successful! Please check your email for the OTP to confirm your account."
            };
        }

        
        public async Task<AuthResponseDto> ConfirmEmailAsync(ConfirmEmailDto dto)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == dto.Email);

            if (user == null)
                throw new Exception("User not found.");

            if (user.IsEmailConfirmed)
                throw new Exception("Email already confirmed. Please login.");

            if (user.EmailConfirmationOtp != dto.Otp)
                throw new Exception("Invalid OTP.");

            if (user.EmailOtpExpiry < DateTime.UtcNow)
                throw new Exception("OTP has expired. Please request a new one.");

            user.IsEmailConfirmed = true;
            user.EmailConfirmationOtp = null;
            user.EmailOtpExpiry = null;
            user.LastLoginAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            var token = _jwtHelper.GenerateToken(user);

            return new AuthResponseDto
            {
                UserID = user.UserID,
                FName = user.FName,
                LName = user.LName,
                Email = user.Email,
                Token = token,
                Message = "Email confirmed successfully! You are now logged in."
            };
        }

        public async Task<AuthResponseDto> ConfirmEmailFOAsync(ConfirmEmailDto dto)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == dto.Email);

            if (user == null)
                throw new Exception("User not found.");

            if (user.IsEmailConfirmed)
                throw new Exception("Email already confirmed. Please login.");

            if (user.EmailConfirmationOtp != dto.Otp)
                throw new Exception("Invalid OTP.");

            if (user.EmailOtpExpiry < DateTime.UtcNow)
                throw new Exception("OTP has expired. Please request a new one.");

            user.IsEmailConfirmed = true;
            user.EmailConfirmationOtp = null;
            user.EmailOtpExpiry = null;
            user.LastLoginAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            var token = _jwtHelper.GenerateToken(user);

            return new AuthResponseDto
            {
                UserID = user.UserID,
                FName = user.FName,
                LName = user.LName,
                Email = user.Email,
                Token = token,
                Message = "Email confirmed successfully! You are now logged in."
            };
        }


       
        public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == dto.Email);

            if (user == null)
                throw new Exception("Invalid email or password.");

            if (!user.IsEmailConfirmed)
                throw new Exception("Email not confirmed. Please check your email for the OTP.");

            bool isPasswordValid = BCrypt.Net.BCrypt.Verify(dto.Password, user.Password);
            if (!isPasswordValid)
                throw new Exception("Invalid email or password.");

            user.LastLoginAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            var token = _jwtHelper.GenerateToken(user);

            return new AuthResponseDto
            {
                UserID = user.UserID,
                FName = user.FName,
                LName = user.LName,
                Email = user.Email,
                Token = token,
                Message = "Login successful!"
            };
        }

       
        public async Task<string> ForgotPasswordAsync(ForgotPasswordDto dto)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == dto.Email);

            if (user == null)
                throw new Exception("User not found.");

            if (!user.IsEmailConfirmed)
                throw new Exception("Email not confirmed. Please confirm your email first.");

            

            var otp = GenerateOtp();

            user.PasswordResetOtp = otp;
            user.PasswordResetOtpExpiry = DateTime.UtcNow.AddMinutes(OTP_EXPIRY_MINUTES);
            user.IsPasswordResetOtpVerified = false;
            user.PasswordResetOtpAttempts = 0;
            user.PasswordResetOtpLastSent = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            await _emailService.SendPasswordResetOtpAsync(user.Email, user.FName, otp);

            return "Password reset OTP sent to your email. Please check your inbox.";
        }

        public async Task<string> VerifyResetOtpAsync(VerifyResetOtpDto dto)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == dto.Email);

            if (user == null)
                throw new Exception("User not found.");

            if (user.IsPasswordResetOtpVerified)
                throw new Exception("OTP already verified.");

            if (user.PasswordResetOtpExpiry < DateTime.UtcNow)
                throw new Exception("OTP has expired.");

            if (user.PasswordResetOtpAttempts >= OTP_MAX_ATTEMPTS)
                throw new Exception("Too many invalid OTP attempts.");

            if (user.PasswordResetOtp != dto.Otp)
            {
                user.PasswordResetOtpAttempts++;
                await _context.SaveChangesAsync();
                throw new Exception("Invalid OTP.");
            }

            user.IsPasswordResetOtpVerified = true;
            user.PasswordResetOtpAttempts = 0;

            await _context.SaveChangesAsync();

            return "OTP verified successfully. You can now reset your password.";
        }

        public async Task<string> SetNewPasswordAsync(SetNewPasswordDto dto)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == dto.Email);

            if (user == null)
                throw new Exception("User not found.");

            if (!user.IsPasswordResetOtpVerified)
                throw new Exception("OTP not verified.");

            user.Password = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);

            user.PasswordResetOtp = null;
            user.PasswordResetOtpExpiry = null;
            user.IsPasswordResetOtpVerified = false;
            user.PasswordResetOtpAttempts = 0;
            user.PasswordResetOtpLastSent = null;

            await _context.SaveChangesAsync();

            return "Password reset successful. You can now login.";
        }

        public async Task<string> ResendEmailConfirmationOtpAsync(ResendEmailDto dto)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == dto.Email);

            if (user == null)
                throw new Exception("User not found.");

            if (user.IsEmailConfirmed)
                throw new Exception("Email already confirmed. Please login.");

            var otp = GenerateOtp();
            user.EmailConfirmationOtp = otp;
            user.EmailOtpExpiry = DateTime.UtcNow.AddMinutes(OTP_EXPIRY_MINUTES);

            await _context.SaveChangesAsync();

            await _emailService.SendEmailConfirmationOtpAsync(user.Email, user.FName, otp);

            return "OTP resent successfully! Please check your email.";
        }

        public async Task<string> ResendPasswordResetOtpAsync(ResendEmailDto dto)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == dto.Email);

            if (user == null)
                throw new Exception("User not found.");

            if (!user.IsEmailConfirmed)
                throw new Exception("Email not confirmed. Please confirm your email first.");


            var otp = GenerateOtp();

            user.PasswordResetOtp = otp;
            user.PasswordResetOtpExpiry = DateTime.UtcNow.AddMinutes(OTP_EXPIRY_MINUTES);
            user.PasswordResetOtpAttempts = 0;
            user.IsPasswordResetOtpVerified = false;
            user.PasswordResetOtpLastSent = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            await _emailService.SendPasswordResetOtpAsync(user.Email, user.FName, otp);

            return "Password reset OTP resent successfully! Please check your email.";
        }

        public async Task<AuthResponseDto> GoogleLoginAsync(GoogleLoginDto dto)
        {
            GoogleJsonWebSignature.Payload payload;
            try
            {
                payload = await GoogleJsonWebSignature.ValidateAsync(
                    dto.IdToken,
                    new GoogleJsonWebSignature.ValidationSettings
                    {
                        Audience = new[] { _configuration["Google:ClientId"] }
                    }
                );
            }
            catch (InvalidJwtException)
            {
                throw new Exception("Invalid Google token. Please try again.");
            }

            string googleId = payload.Subject;
            string email = payload.Email;
            string fName = payload.GivenName ?? payload.Name ?? "User";
            string lName = payload.FamilyName ?? "";

            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == email);

            if (user == null)
            {
                user = new Models.AppUser
                {
                    FName = fName,
                    LName = lName,
                    Email = email,
                    Password = BCrypt.Net.BCrypt.HashPassword(Guid.NewGuid().ToString()),
                    GoogleId = googleId,
                    IsGoogleAccount = true,
                    IsEmailConfirmed = true,   
                    CreatedAt = DateTime.UtcNow,
                    LastLoginAt = DateTime.UtcNow
                };

                _context.Users.Add(user);
                await _context.SaveChangesAsync();
            }
            else
            {
                if (!user.IsEmailConfirmed)
                    throw new Exception("This email is registered but not confirmed. Please confirm it first.");

                if (user.GoogleId == null)
                {
                    user.GoogleId = googleId;
                    user.IsGoogleAccount = true;
                }

                user.LastLoginAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
            }

            var token = _jwtHelper.GenerateToken(user);

            return new AuthResponseDto
            {
                UserID = user.UserID,
                FName = user.FName,
                LName = user.LName,
                Email = user.Email,
                Token = token,
                Message = "Google login successful!"
            };
        }

        private string GenerateOtp()
        {
            return new Random().Next(100000, 999999).ToString();
        }
    }
}
