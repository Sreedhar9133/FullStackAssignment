using System.ComponentModel.DataAnnotations;

namespace StudentManagementSystem.Application.DTOs.Auth;

public sealed class AuthRequest
{
    [Required]
    public string Username { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}
