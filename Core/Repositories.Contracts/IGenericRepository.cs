using System.Linq.Expressions;
using Core.Specifications;

namespace Core.Repositories.Contracts;

public interface IGenericRepository<T> where T : class
{
    Task<T?> GetByIdAsync<TKey>(TKey id);

    Task<IReadOnlyList<T>> GetAllAsync();
    Task<IReadOnlyList<T>> GetAllWithSpecAsync(ISpecifications<T> spec);
    Task<T?> GetEntityByIdWithSpecAsync(ISpecifications<T> spec);
    Task<int> GetCountWithSpecAsync(ISpecifications<T> spec);
    Task<int> GetCountAsync();
    Task<T> GetFirstOrDefaultAsync(Expression<Func<T, bool>> predicate);

    Task AddAsync(T entity);
    void Update(T entity);
    void Delete(T entity);
}