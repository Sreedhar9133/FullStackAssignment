using System.ComponentModel.DataAnnotations;

namespace StudentManagementSystem.Application.Options;

public sealed class DemoUserOptions
{
    public const string SectionName = "DemoUser";

    [Required]
    public string Username { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}
