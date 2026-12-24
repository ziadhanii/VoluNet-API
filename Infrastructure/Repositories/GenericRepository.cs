
namespace Infrastructure.Repositories;

public class GenericRepository<T>(Taw3nyContext context) : IGenericRepository<T> where T : class
{

    public async Task<T?> GetByIdAsync<TKey>(TKey id)
    {
        return await context.Set<T>().FindAsync(id);
    }

    public async Task<IReadOnlyList<T>> GetAllAsync()
    {
        return await context.Set<T>().ToListAsync();
    }

    public async Task<IReadOnlyList<T>> GetAllWithSpecAsync(ISpecifications<T> specification)
    {
        return await ApplySpecification(specification).ToListAsync();
    }

    public async Task<T?> GetEntityByIdWithSpecAsync(ISpecifications<T> specification)
    {
        return await ApplySpecification(specification).SingleOrDefaultAsync();
    }

    public async Task<T?> GetFirstWithSpecAsync(ISpecifications<T> specification)
    {
        return await ApplySpecification(specification).FirstOrDefaultAsync();
    }

    public async Task<int> GetCountWithSpecAsync(ISpecifications<T> specification)
    {
        return await ApplySpecification(specification).CountAsync();
    }

    public async Task<int> GetCountAsync()
    {
        return await context.Set<T>().CountAsync();
    }

    public async Task<List<TResult>> GetListAsync<TResult>(IQuerySpecification<T, TResult> specification)
        => await specification.Query(context.Set<T>().AsQueryable()).ToListAsync();

    public async Task<TResult?> GetSingleAsync<TResult>(IQuerySpecification<T, TResult> specification)
        => await specification.Query(context.Set<T>().AsQueryable()).FirstOrDefaultAsync();

    public async Task<int> SumAsync(ISpecifications<T> specification, Expression<Func<T, int>> selector)
        => await ApplySpecification(specification).SumAsync(selector);

    public async Task<decimal> SumAsync(ISpecifications<T> specification, Expression<Func<T, decimal>> selector)
        => await ApplySpecification(specification).SumAsync(selector);

    public async Task AddAsync(T entity) => await context.AddAsync(entity);

    public void Update(T entity) => context.Update(entity);

    public void Delete(T entity) => context.Remove(entity);

    public void RemoveRange(IEnumerable<T> entities) => context.Set<T>().RemoveRange(entities);

    private IQueryable<T> ApplySpecification(ISpecifications<T> specification)

    {
        return SpecificationsEvaluator<T>.GetQuery(context.Set<T>().AsQueryable(), specification);
    }
}