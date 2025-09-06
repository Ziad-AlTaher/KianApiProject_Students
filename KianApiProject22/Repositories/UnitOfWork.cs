using KianApiProject22.Entities;
using KianApiProject22.Presistence;

namespace KianApiProject22.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;
    public UnitOfWork(ApplicationDbContext context)
    {
        _context = context;
    }

    public IStudentRepository Students => new StudentRepository(_context);
    public ICourseRepository Courses => new CourseRepository(_context);
    public IBaseRepository<Enrollment> Enrollments => new BaseRepository<Enrollment>(_context);

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }
}
