namespace RaizesDoNordeste.Domain.Interfaces;

/// <summary>
/// Interface genérica de repositório para operações CRUD
/// </summary>
public interface IRepository<T> where T : class
{
    Task<T?> GetByIdAsync(Guid id);
    Task<IEnumerable<T>> GetAllAsync();
    Task<T> AddAsync(T entity);
    Task<T> UpdateAsync(T entity);
    Task DeleteAsync(Guid id);
    Task<bool> SaveChangesAsync();
}
