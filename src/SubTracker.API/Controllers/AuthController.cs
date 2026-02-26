using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using SubTracker.Application.DTOs.Auth;
using SubTracker.Application.DTOs.Common;
using SubTracker.Application.Interfaces;

namespace SubTracker.API.Controllers;

[EnableRateLimiting("auth")]
public class AuthController : BaseApiController
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDto dto)
    {
        var result = await _authService.RegisterAsync(dto);
        if (!result.Success)
            return BadRequest(ApiResponse<AuthResponseDto>.FailResponse(result.Message ?? "Registration failed"));

        return Ok(ApiResponse<AuthResponseDto>.SuccessResponse(result, "Registration successful"));
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        var result = await _authService.LoginAsync(dto);
        if (!result.Success)
            return BadRequest(ApiResponse<AuthResponseDto>.FailResponse(result.Message ?? "Login failed"));

        return Ok(ApiResponse<AuthResponseDto>.SuccessResponse(result, "Login successful"));
    }

    [HttpPost("verify-email")]
    public async Task<IActionResult> VerifyEmail([FromBody] VerifyEmailDto dto)
    {
        if (string.IsNullOrEmpty(dto.UserId) || string.IsNullOrEmpty(dto.Token))
        {
            return BadRequest(ApiResponse<AuthResponseDto>.FailResponse("Invalid verification request"));
        }

        var result = await _authService.VerifyEmailAsync(dto.UserId, dto.Token);
        if (!result.Success)
            return BadRequest(ApiResponse<AuthResponseDto>.FailResponse(result.Message ?? "Email verification failed"));

        return Ok(ApiResponse<AuthResponseDto>.SuccessResponse(result, "Email verified successfully"));
    }

    [HttpPost("resend-confirmation")]
    public async Task<IActionResult> ResendConfirmationEmail([FromBody] ResendEmailDto dto)
    {
        if (string.IsNullOrEmpty(dto.Email))
        {
            return BadRequest(ApiResponse<AuthResponseDto>.FailResponse("Email is required"));
        }

        var result = await _authService.ResendConfirmationEmailAsync(dto.Email);
        return Ok(ApiResponse<AuthResponseDto>.SuccessResponse(result, result.Message ?? "Confirmation email sent"));
    }

    [HttpPost("forgot-password")]
    public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordDto dto)
    {
        if (string.IsNullOrEmpty(dto.Email))
            return BadRequest(ApiResponse<AuthResponseDto>.FailResponse("Email is required"));

        var result = await _authService.ForgotPasswordAsync(dto.Email);
        return Ok(ApiResponse<AuthResponseDto>.SuccessResponse(result, result.Message));
    }

    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ApiResponse<AuthResponseDto>.FailResponse("Invalid request data"));

        var result = await _authService.ResetPasswordAsync(dto);
        if (!result.Success)
            return BadRequest(ApiResponse<AuthResponseDto>.FailResponse(result.Message ?? "Reset password failed"));

        return Ok(ApiResponse<AuthResponseDto>.SuccessResponse(result, result.Message));
    }

    [HttpGet("ping")]
    [DisableRateLimiting]
    public IActionResult Ping()
    {
        return Ok("Pong");
    }
}
