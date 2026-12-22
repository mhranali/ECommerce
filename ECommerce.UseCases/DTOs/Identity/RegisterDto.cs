using System.ComponentModel.DataAnnotations;

namespace ECommerce.UseCases.DTOs.Identity;

public class RegisterDto
{
    [Required, EmailAddress]
    public string Email { get; set; } = default!;
    [Required]
    public string Password { get; set; } = default!;
    [Required]
    public string Username { get; set; } = default!;
    [Required]
    public string DisplayName { get; set; } = default!;
    public string? PhoneNumber { get; set; } 
}
