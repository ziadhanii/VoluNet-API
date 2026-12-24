
namespace Core.Interfaces;

public interface IGenericRepository<T> where T : class
{
    Task<T?> GetByIdAsync<TKey>(TKey id);

    Task<IReadOnlyList<T>> GetAllAsync();
    Task<IReadOnlyList<T>> GetAllWithSpecAsync(ISpecifications<T> specification);
    Task<T?> GetEntityByIdWithSpecAsync(ISpecifications<T> specification);
    Task<int> GetCountWithSpecAsync(ISpecifications<T> specification);
    Task<int> GetCountAsync();

    Task AddAsync(T entity);
    void Update(T entity);
    void Delete(T entity);
}