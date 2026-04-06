using Microsoft.Extensions.Logging;
using StudentManagementSystem.Application.DTOs.Students;
using StudentManagementSystem.Application.Exceptions;
using StudentManagementSystem.Application.Interfaces;
using StudentManagementSystem.Domain.Entities;

namespace StudentManagementSystem.Application.Services;

public sealed class StudentService(
    IStudentRepository studentRepository,
    ILogger<StudentService> logger) : IStudentService
{
    public async Task<IReadOnlyList<StudentResponse>> GetAllAsync(CancellationToken cancellationToken)
    {
        var students = await studentRepository.GetAllAsync(cancellationToken);
        logger.LogInformation("Fetched {Count} students from repository.", students.Count);

        return students.Select(Map).ToList();
    }

    public async Task<StudentResponse> CreateAsync(CreateStudentRequest request, CancellationToken cancellationToken)
    {
        ValidateStudent(request.Name, request.Email, request.Age, request.Course);

        var student = new Student
        {
            Name = request.Name.Trim(),
            Email = request.Email.Trim(),
            Age = request.Age,
            Course = request.Course.Trim()
        };

        var createdStudent = await studentRepository.CreateAsync(student, cancellationToken);
        logger.LogInformation("Created student with id {StudentId}.", createdStudent.Id);

        return Map(createdStudent);
    }

    public async Task<StudentResponse> UpdateAsync(int id, UpdateStudentRequest request, CancellationToken cancellationToken)
    {
        ValidateStudent(request.Name, request.Email, request.Age, request.Course);

        var student = new Student
        {
            Id = id,
            Name = request.Name.Trim(),
            Email = request.Email.Trim(),
            Age = request.Age,
            Course = request.Course.Trim()
        };

        var updatedStudent = await studentRepository.UpdateAsync(student, cancellationToken)
            ?? throw new NotFoundException($"Student with id {id} was not found.");

        logger.LogInformation("Updated student with id {StudentId}.", id);

        return Map(updatedStudent);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var deleted = await studentRepository.DeleteAsync(id, cancellationToken);
        if (!deleted)
        {
            throw new NotFoundException($"Student with id {id} was not found.");
        }

        logger.LogInformation("Deleted student with id {StudentId}.", id);
    }

    private static void ValidateStudent(string name, string email, int age, string course)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ValidationException("Student name is required.");
        }

        if (string.IsNullOrWhiteSpace(email))
        {
            throw new ValidationException("Student email is required.");
        }

        if (age <= 0)
        {
            throw new ValidationException("Student age must be greater than zero.");
        }

        if (string.IsNullOrWhiteSpace(course))
        {
            throw new ValidationException("Student course is required.");
        }
    }

    private static StudentResponse Map(Student student) =>
        new()
        {
            Id = student.Id,
            Name = student.Name,
            Email = student.Email,
            Age = student.Age,
            Course = student.Course,
            CreatedDate = student.CreatedDate
        };
}
