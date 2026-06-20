using Silent_Voice.DTOs.Auth;

namespace Silent_Voice.Services.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponseDto> RegisterAsync(RegisterDto dto);
        Task<AuthResponseDto> ConfirmEmailAsync(ConfirmEmailDto dto);
        Task<AuthResponseDto> ConfirmEmailFOAsync(ConfirmEmailDto dto);
        Task<AuthResponseDto> LoginAsync(LoginDto dto);
        Task<string> ForgotPasswordAsync(ForgotPasswordDto dto);
        Task<string> ResendEmailConfirmationOtpAsync(ResendEmailDto dto);
        Task<string> ResendPasswordResetOtpAsync(ResendEmailDto dto);

        Task<string> VerifyResetOtpAsync(VerifyResetOtpDto dto);

        Task<string> SetNewPasswordAsync(SetNewPasswordDto dto);

        Task<AuthResponseDto> GoogleLoginAsync(GoogleLoginDto dto);
    }
}
