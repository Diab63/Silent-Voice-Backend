using Microsoft.AspNetCore.Mvc;
using Silent_Voice.DTOs.Auth;
using Silent_Voice.Services.Interfaces;

namespace Silent_Voice.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            try
            {
                return Ok(await _authService.RegisterAsync(dto));
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("confirm-email")]
        public async Task<IActionResult> ConfirmEmail(ConfirmEmailDto dto)
        {
            try
            {
                return Ok(await _authService.ConfirmEmailAsync(dto));
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("confirm-email-fixed-otp")]
        public async Task<IActionResult> ConfirmEmailFixedOtp(ConfirmEmailDto dto)
        {
            try
            {
                return Ok(await _authService.ConfirmEmailFOAsync(dto));
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            try
            {
                return Ok(await _authService.LoginAsync(dto));
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordDto dto)
        {
            try
            {
                return Ok(new { message = await _authService.ForgotPasswordAsync(dto) });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("verify-reset-otp")]
        public async Task<IActionResult> VerifyResetOtp(VerifyResetOtpDto dto)
        {
            try
            {
                return Ok(new { message = await _authService.VerifyResetOtpAsync(dto) });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("set-new-password")]
        public async Task<IActionResult> SetNewPassword(SetNewPasswordDto dto)
        {
            try
            {
                return Ok(new { message = await _authService.SetNewPasswordAsync(dto) });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("resend-password-reset-otp")]
        public async Task<IActionResult> ResendPasswordResetOtp(ResendEmailDto dto)
        {
            try
            {
                return Ok(new { message = await _authService.ResendPasswordResetOtpAsync(dto) });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("resend-email-otp")]
        public async Task<IActionResult> ResendEmailOtp([FromBody] ResendEmailDto dto)
        {
            try
            {
                var message = await _authService.ResendEmailConfirmationOtpAsync(dto);
                return Ok(new { message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("google-login")]
        public async Task<IActionResult> GoogleLogin([FromBody] GoogleLoginDto dto)
        {
            try
            {
                return Ok(await _authService.GoogleLoginAsync(dto));
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
