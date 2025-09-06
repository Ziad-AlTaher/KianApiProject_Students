using KianApiProject22.Entities;
using KianApiProject22.Presistence;

namespace KianApiProject22.Repositories;

public class CourseRepository : BaseRepository<Course>, ICourseRepository
{
    public CourseRepository(ApplicationDbContext context) : base(context)
    {
    }
}
