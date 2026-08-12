using System.ComponentModel.DataAnnotations;
using BE.Common;

namespace BE.Models;

public class RegisterDto
{
    [Required]
    [StringLength(100, MinimumLength = 3)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [StringLength(100, MinimumLength = 6)]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Role is required")]
    public UserRole Role { get; set; }

    public string? VehicleNumber { get; set; }

    [Required]
[StringLength(10, MinimumLength = 10, ErrorMessage = "Phone number must be 10 digits")]
public string PhoneNumber { get; set; } = string.Empty;
}
