using KianApiProject22.Entities;

namespace KianApiProject22.Repositories;

public interface IBaseRepository<T> where T : class
{
    Task<List<T>> GetAllAsync();
    Task<T?> GetByIdAsync(int id);
    void Add(T entity);
    void Add(List<T> entities);
    Task<bool> IsExistsByIdAsync(int id);
    void Update(T entity);
    void Remove(int id);
    void Remove(List<T> entities);
    Task SaveChangesAsync();
    Task<List<T>> GetPagedAsync(int pageNumber, int pageSize);
    Task<int> CountAsync();
}
