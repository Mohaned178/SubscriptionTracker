using SubTracker.Application.DTOs.Auth;

namespace SubTracker.Application.Interfaces;

public interface IAuthService
{
    Task<AuthResponseDto> RegisterAsync(RegisterDto dto);
    Task<AuthResponseDto> LoginAsync(LoginDto dto);
    Task<AuthResponseDto> VerifyEmailAsync(string userId, string token);
    Task<AuthResponseDto> ResendConfirmationEmailAsync(string email);
    Task<AuthResponseDto> ForgotPasswordAsync(string email);
    Task<AuthResponseDto> ResetPasswordAsync(ResetPasswordDto dto);
}
