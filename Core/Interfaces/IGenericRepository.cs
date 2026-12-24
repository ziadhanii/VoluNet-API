
namespace Core.Interfaces;

public interface IGenericRepository<T> where T : class
{
    Task<T?> GetByIdAsync<TKey>(TKey id);

    Task<IReadOnlyList<T>> GetAllAsync();
    Task<IReadOnlyList<T>> GetAllWithSpecAsync(ISpecifications<T> specification);
    Task<T?> GetEntityByIdWithSpecAsync(ISpecifications<T> specification);
    Task<T?> GetFirstWithSpecAsync(ISpecifications<T> specification);
    Task<int> GetCountWithSpecAsync(ISpecifications<T> specification);
    Task<int> GetCountAsync();

    Task<List<TResult>> GetListAsync<TResult>(IQuerySpecification<T, TResult> specification);
    Task<TResult?> GetSingleAsync<TResult>(IQuerySpecification<T, TResult> specification);
    Task<int> SumAsync(ISpecifications<T> specification, Expression<Func<T, int>> selector);
    Task<decimal> SumAsync(ISpecifications<T> specification, Expression<Func<T, decimal>> selector);

    Task AddAsync(T entity);
    void Update(T entity);
    void Delete(T entity);
    void RemoveRange(IEnumerable<T> entities);
}