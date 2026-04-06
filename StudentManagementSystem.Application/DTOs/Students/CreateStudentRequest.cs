using System.ComponentModel.DataAnnotations;

namespace StudentManagementSystem.Application.DTOs.Students;

public sealed class CreateStudentRequest
{
    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(150)]
    public string Email { get; set; } = string.Empty;

    [Range(1, 120)]
    public int Age { get; set; }

    [Required]
    [StringLength(100)]
    public string Course { get; set; } = string.Empty;
}
