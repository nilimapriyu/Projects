using System.ComponentModel.DataAnnotations;
using BE.Common;

namespace BE.Models;

public class UserDto
{
    public Guid Id { get; set; }
    public string UserCode => $"USR-{Id.ToString().Substring(0, 6).ToUpper()}";
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public UserRole Role { get; set; }
    public string? PhoneNumber { get; set; }
    public string Token { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
    public string? VehicleNumber { get; set; }
    public bool? IsAvailable { get; set; }
    public string? ProfileImageUrl { get; set; }
}

public class TokenRequestDto
{
    public string AccessToken { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
}

public class UserUpdateDto
{
    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Role { get; set; } = string.Empty;

     [StringLength(500)]
    public string? ProfileImageUrl { get; set; }
}
