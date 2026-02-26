using System.ComponentModel.DataAnnotations;

namespace SubTracker.Application.DTOs.Profile;

public class ProfileResponseDto
{
    public string UserId { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? ProfilePicture { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public string? Country { get; set; }
    public string? City { get; set; }
    public string? Address { get; set; }
    public string? Phone { get; set; }
    public string? Bio { get; set; }
    public int TotalSubscriptions { get; set; }
    public int ActiveSubscriptions { get; set; }
    public decimal MonthlySpending { get; set; }
    public DateTime AccountCreatedAt { get; set; }
}

public class UpdateProfileDto
{
    public string? FullName { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public string? Country { get; set; }
    public string? City { get; set; }
    public string? Address { get; set; }
    [Phone]
    public string? Phone { get; set; }
    public string? Bio { get; set; }
}
