using StudentManagementSystem.Domain.Entities;

namespace StudentManagementSystem.Application.Interfaces;

public interface IStudentRepository
{
    Task<IReadOnlyList<Student>> GetAllAsync(CancellationToken cancellationToken);

    Task<Student?> GetByIdAsync(int id, CancellationToken cancellationToken);

    Task<Student> CreateAsync(Student student, CancellationToken cancellationToken);

    Task<Student?> UpdateAsync(Student student, CancellationToken cancellationToken);

    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken);
}
