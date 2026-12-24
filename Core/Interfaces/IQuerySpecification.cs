namespace Core.Interfaces;

public interface IQuerySpecification<TEntity, TResult> where TEntity : class
{
    Func<IQueryable<TEntity>, IQueryable<TResult>> Query { get; }
}
