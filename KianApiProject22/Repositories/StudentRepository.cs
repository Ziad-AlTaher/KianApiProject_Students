using KianApiProject22.Entities;
using KianApiProject22.Presistence;
using Microsoft.EntityFrameworkCore;

namespace KianApiProject22.Repositories;

public class StudentRepository : BaseRepository<Student>, IStudentRepository
{
    public StudentRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<bool> IsExistsByEmailAsync(string email, int? id = null)
    {
        return await _context.Students
            .AnyAsync(s => s.Email == email &&
            (id == null || id != s.Id)
            );
    }
    public async Task<List<Student>> SearchAsync(string query)
    {
        return await _context.Students
            .Where(s => s.FirstName.Contains(query) || s.LastName.Contains(query) || s.Email.Contains(query))
            .ToListAsync();
    }
    public async Task<List<Student>> GetStudentWithEnrollmentAsync(List<int> ids)
    {
        return await _context.Students
            .Include(s => s.Enrollments)
                .ThenInclude(e => e.Course)
            .ToListAsync();
    }

}
