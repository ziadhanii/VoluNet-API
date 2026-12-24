
namespace Infrastructure.Repositories;

public class GenericRepository<T> : IGenericRepository<T> where T : class
{
    private readonly Taw3nyContext _context;

    public GenericRepository(Taw3nyContext context)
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

    public async Task<IReadOnlyList<T>> GetAllWithSpecAsync(ISpecifications<T> specification)
    {
        return await ApplySpecification(specification).ToListAsync();
    }

    public async Task<T?> GetEntityByIdWithSpecAsync(ISpecifications<T> specification)
    {
        return await ApplySpecification(specification).SingleOrDefaultAsync();
    }

    public async Task<int> GetCountWithSpecAsync(ISpecifications<T> specification)
    {
        return await ApplySpecification(specification).CountAsync();
    }

    public async Task<int> GetCountAsync()
    {
        return await _context.Set<T>().CountAsync();
    }

    public async Task AddAsync(T entity) => await _context.AddAsync(entity);

    public void Update(T entity) => _context.Update(entity);

    public void Delete(T entity) => _context.Remove(entity);

    private IQueryable<T> ApplySpecification(ISpecifications<T> specification)

    {
        return SpecificationsEvaluator<T>.GetQuery(_context.Set<T>().AsQueryable(), specification);
    }
}