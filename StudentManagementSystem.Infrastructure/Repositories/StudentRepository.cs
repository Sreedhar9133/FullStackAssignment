using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using StudentManagementSystem.Application.Exceptions;
using StudentManagementSystem.Application.Interfaces;
using StudentManagementSystem.Domain.Entities;

namespace StudentManagementSystem.Infrastructure.Repositories;

public sealed class StudentRepository(IConfiguration configuration) : IStudentRepository
{
    private readonly string _connectionString =
        configuration.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is missing.");

    public async Task<IReadOnlyList<Student>> GetAllAsync(CancellationToken cancellationToken)
    {
        const string sql = """
                           SELECT Id, Name, Email, Age, Course, CreatedDate
                           FROM Students
                           ORDER BY Id DESC;
                           """;

        var students = new List<Student>();

        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);

        await using var command = new SqlCommand(sql, connection);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);

        while (await reader.ReadAsync(cancellationToken))
        {
            students.Add(MapStudent(reader));
        }

        return students;
    }

    public async Task<Student?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        const string sql = """
                           SELECT Id, Name, Email, Age, Course, CreatedDate
                           FROM Students
                           WHERE Id = @Id;
                           """;

        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);

        await using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Id", id);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        return await reader.ReadAsync(cancellationToken) ? MapStudent(reader) : null;
    }

    public async Task<Student> CreateAsync(Student student, CancellationToken cancellationToken)
    {
        const string sql = """
                           INSERT INTO Students (Name, Email, Age, Course, CreatedDate)
                           OUTPUT INSERTED.Id, INSERTED.Name, INSERTED.Email, INSERTED.Age, INSERTED.Course, INSERTED.CreatedDate
                           VALUES (@Name, @Email, @Age, @Course, SYSUTCDATETIME());
                           """;

        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);

        await using var command = new SqlCommand(sql, connection);
        AddStudentParameters(command, student);

        try
        {
            await using var reader = await command.ExecuteReaderAsync(cancellationToken);
            if (await reader.ReadAsync(cancellationToken))
            {
                return MapStudent(reader);
            }
        }
        catch (SqlException ex) when (ex.Number is 2601 or 2627)
        {
            throw new ValidationException("A student with the same email already exists.");
        }

        throw new InvalidOperationException("Student insert did not return a row.");
    }

    public async Task<Student?> UpdateAsync(Student student, CancellationToken cancellationToken)
    {
        const string sql = """
                           UPDATE Students
                           SET Name = @Name,
                               Email = @Email,
                               Age = @Age,
                               Course = @Course
                           WHERE Id = @Id;
                           """;

        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);

        await using var command = new SqlCommand(sql, connection);
        AddStudentParameters(command, student);
        command.Parameters.AddWithValue("@Id", student.Id);

        try
        {
            var rowsAffected = await command.ExecuteNonQueryAsync(cancellationToken);
            if (rowsAffected == 0)
            {
                return null;
            }
        }
        catch (SqlException ex) when (ex.Number is 2601 or 2627)
        {
            throw new ValidationException("A student with the same email already exists.");
        }

        return await GetByIdAsync(student.Id, cancellationToken);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken)
    {
        const string sql = """
                           DELETE FROM Students
                           WHERE Id = @Id;
                           """;

        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);

        await using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Id", id);

        var rowsAffected = await command.ExecuteNonQueryAsync(cancellationToken);
        return rowsAffected > 0;
    }

    private static void AddStudentParameters(SqlCommand command, Student student)
    {
        command.Parameters.AddWithValue("@Name", student.Name);
        command.Parameters.AddWithValue("@Email", student.Email);
        command.Parameters.AddWithValue("@Age", student.Age);
        command.Parameters.AddWithValue("@Course", student.Course);
    }

    private static Student MapStudent(SqlDataReader reader) =>
        new()
        {
            Id = reader.GetInt32(reader.GetOrdinal(nameof(Student.Id))),
            Name = reader.GetString(reader.GetOrdinal(nameof(Student.Name))),
            Email = reader.GetString(reader.GetOrdinal(nameof(Student.Email))),
            Age = reader.GetInt32(reader.GetOrdinal(nameof(Student.Age))),
            Course = reader.GetString(reader.GetOrdinal(nameof(Student.Course))),
            CreatedDate = reader.GetDateTime(reader.GetOrdinal(nameof(Student.CreatedDate)))
        };
}
