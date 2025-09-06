using KianApiProject22.Entities;

namespace KianApiProject22.Repositories;

public interface IStudentRepository : IBaseRepository<Student>
{
    Task<List<Student>> GetStudentWithEnrollmentAsync(List<int> ids);
    Task<bool> IsExistsByEmailAsync(string email ,int? id =null);
    Task<List<Student>> SearchAsync(string query);
}
