using AutoMapper;
using SubTracker.Application.DTOs.Auth;
using SubTracker.Application.Interfaces;
using SubTracker.Domain.Constants;
using SubTracker.Domain.Models;

namespace SubTracker.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly ITokenService _tokenService;
    private readonly IEmailService _emailService;
    private readonly IMapper _mapper;
    private readonly string _frontendUrl;

    public AuthService(
        IUserRepository userRepository,
        ITokenService tokenService,
        IEmailService emailService,
        IMapper mapper,
        Microsoft.Extensions.Configuration.IConfiguration configuration)
    {
        _userRepository = userRepository;
        _tokenService = tokenService;
        _emailService = emailService;
        _mapper = mapper;
        _frontendUrl = configuration["FrontendUrl"] ?? "http://localhost:3000";
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto)
    {
        var existingUser = await _userRepository.FindByEmailAsync(dto.Email);
        if (existingUser != null)
        {
            return new AuthResponseDto { Success = false, Message = "Email is already registered" };
        }

        var user = new ApplicationUser
        {
            UserName = dto.Email,
            Email = dto.Email,
            EmailConfirmed = false,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        var (succeeded, errors) = await _userRepository.CreateAsync(user, dto.Password);
        if (!succeeded)
        {
            return new AuthResponseDto
            {
                Success = false,
                Message = "Registration failed",
            };
        }

        await _userRepository.AddToRoleAsync(user, Roles.User);
        await _userRepository.AddClaimAsync(user, new System.Security.Claims.Claim("FullName", dto.FullName));

        var token = await _userRepository.GenerateEmailConfirmationTokenAsync(user);
        var verificationLink = $"{_frontendUrl}/verify-email.html?userId={user.Id}&token={System.Net.WebUtility.UrlEncode(token)}";

        await _emailService.SendEmailAsync(user.Email, "Verify your email",
            $"Please verify your email by clicking <a href='{verificationLink}'>here</a>.");

        return new AuthResponseDto
        {
            Success = true,
            Message = "Registration successful. Please check your email to verify your account."
        };
    }

    public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
    {
        var user = await _userRepository.FindByEmailAsync(dto.Email);
        if (user == null)
        {
            return new AuthResponseDto { Success = false, Message = "Invalid email or password" };
        }

        if (!user.IsActive)
        {
            return new AuthResponseDto { Success = false, Message = "Your account has been deactivated" };
        }

        if (!await _userRepository.IsEmailConfirmedAsync(user))
        {
            return new AuthResponseDto { Success = false, Message = "Email not confirmed" };
        }

        var isValidPassword = await _userRepository.CheckPasswordAsync(user, dto.Password);
        if (!isValidPassword)
        {
            return new AuthResponseDto { Success = false, Message = "Invalid email or password" };
        }

        return await GenerateAuthResponse(user);
    }

    public async Task<AuthResponseDto> VerifyEmailAsync(string userId, string token)
    {
        var user = await _userRepository.FindByIdAsync(userId);
        if (user == null)
        {
            return new AuthResponseDto { Success = false, Message = "User not found" };
        }

        var result = await _userRepository.ConfirmEmailAsync(user, token);
        if (!result)
        {
            return new AuthResponseDto { Success = false, Message = "Email verification failed" };
        }

        return new AuthResponseDto { Success = true, Message = "Email verified successfully" };
    }

    public async Task<AuthResponseDto> ResendConfirmationEmailAsync(string email)
    {
        var user = await _userRepository.FindByEmailAsync(email);
        if (user == null)
        {
            return new AuthResponseDto { Success = true, Message = "If your email is registered, you will receive a verification link." };
        }

        if (await _userRepository.IsEmailConfirmedAsync(user))
        {
            return new AuthResponseDto { Success = true, Message = "Email is already verified." };
        }

        var token = await _userRepository.GenerateEmailConfirmationTokenAsync(user);
        var verificationLink = $"{_frontendUrl}/verify-email.html?userId={user.Id}&token={System.Net.WebUtility.UrlEncode(token)}";

        await _emailService.SendEmailAsync(user.Email, "Verify your email",
            $"Please verify your email by clicking <a href='{verificationLink}'>here</a>.");

        return new AuthResponseDto { Success = true, Message = "Verification email sent." };
    }

    public async Task<AuthResponseDto> ForgotPasswordAsync(string email)
    {
        var user = await _userRepository.FindByEmailAsync(email);
        if (user == null || !(await _userRepository.IsEmailConfirmedAsync(user)))
        {
            return new AuthResponseDto { Success = true, Message = "If your email is registered, you will receive a password reset link." };
        }

        var token = await _userRepository.GeneratePasswordResetTokenAsync(user);
        var resetLink = $"{_frontendUrl}/reset-password.html?email={System.Net.WebUtility.UrlEncode(email)}&token={System.Net.WebUtility.UrlEncode(token)}";

        string body = $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='UTF-8'>
    <style>
        body {{ font-family: 'Segoe UI', sans-serif; background-color: #f4f4f5; padding: 20px; }}
        .container {{ max-width: 600px; margin: 0 auto; background: #ffffff; padding: 40px; border-radius: 8px; }}
        .btn {{ display: inline-block; background-color: #4f46e5; color: white; padding: 12px 24px; text-decoration: none; border-radius: 4px; margin-top: 20px; }}
    </style>
</head>
<body>
    <div class='container'>
        <h2 style='color:#111827'>Reset Your Password</h2>
        <p style='color:#4b5563'>We received a request to reset your password. Click the button below to proceed:</p>
        <a href='{resetLink}' class='btn'>Reset Password</a>
        <p style='margin-top:30px; font-size:12px; color:#9ca3af'>If you didn't request this, you can ignore this email.</p>
    </div>
</body>
</html>";

        await _emailService.SendEmailAsync(email, "Reset Password", body);

        return new AuthResponseDto { Success = true, Message = "Password reset link sent to your email." };
    }

    public async Task<AuthResponseDto> ResetPasswordAsync(ResetPasswordDto dto)
    {
        var user = await _userRepository.FindByEmailAsync(dto.Email);
        if (user == null)
        {
            return new AuthResponseDto { Success = false, Message = "Invalid request" };
        }

        var (succeeded, errors) = await _userRepository.ResetPasswordAsync(user, dto.Token, dto.NewPassword);
        if (!succeeded)
        {
            var errorMsg = string.Join(", ", errors);
            return new AuthResponseDto { Success = false, Message = $"Password reset failed: {errorMsg}" };
        }

        return new AuthResponseDto { Success = true, Message = "Password has been reset successfully." };
    }

    private async Task<AuthResponseDto> GenerateAuthResponse(ApplicationUser user)
    {
        var roles = await _userRepository.GetRolesAsync(user);
        var claims = await _userRepository.GetClaimsAsync(user);
        var fullName = claims.FirstOrDefault(c => c.Type == "FullName")?.Value ?? user.Email ?? "";

        var token = _tokenService.GenerateToken(user, roles, fullName);
        var expiration = DateTime.UtcNow.AddDays(7);

        var response = _mapper.Map<AuthResponseDto>(user);
        response.Success = true;
        response.Token = token;
        response.Expiration = expiration;
        response.FullName = fullName;
        response.Role = roles.FirstOrDefault() ?? Roles.User;
        response.Message = "Authentication successful";

        return response;
    }
}
