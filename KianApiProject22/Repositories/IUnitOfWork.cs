using KianApiProject22.Entities;

namespace KianApiProject22.Repositories;

public interface IUnitOfWork
{
    IStudentRepository Students { get; }
    ICourseRepository Courses { get; }
    IBaseRepository<Enrollment> Enrollments { get; }
    Task<int> SaveChangesAsync();
}
