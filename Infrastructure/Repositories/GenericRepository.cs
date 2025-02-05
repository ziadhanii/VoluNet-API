using System.Linq.Expressions;

namespace Infrastructure.Repositories;

public class GenericRepository<T> : IGenericRepository<T> where T : class
{
    private readonly VoluNetContext _context;

    public GenericRepository(VoluNetContext context)
    {
        _context = context;
    }

    public async Task<T?> GetByIdAsync<TKey>(TKey id)
    {
        return await _context.Set<T>().FindAsync(id);
    }

    public async Task<IReadOnlyList<T>> GetAllAsync()
    {
        return await _context.Set<T>().ToListAsync();
    }

    public async Task<IReadOnlyList<T>> GetAllWithSpecAsync(ISpecifications<T> spec)
    {
        return await ApplySpecification(spec).ToListAsync();
    }

    public async Task<T?> GetEntityByIdWithSpecAsync(ISpecifications<T> spec)
    {
        return await ApplySpecification(spec).SingleOrDefaultAsync();
    }

    public async Task<int> GetCountWithSpecAsync(ISpecifications<T> spec)
    {
        return await ApplySpecification(spec).CountAsync();
    }

    public async Task<int> GetCountAsync()
    {
        return await _context.Set<T>().CountAsync();
    }

    public async Task<T> GetFirstOrDefaultAsync(Expression<Func<T, bool>> predicate)
    {
        return await _context.Set<T>().FirstOrDefaultAsync(predicate);
    }


    public async Task AddAsync(T entity) => await _context.AddAsync(entity);

    public void Update(T entity) => _context.Update(entity);

    public void Delete(T entity) => _context.Remove(entity);

    private IQueryable<T> ApplySpecification(ISpecifications<T> spec)

    {
        return SpecifiactionsEvaluator<T>.GetQuery(_context.Set<T>().AsQueryable(), spec);
    }
}