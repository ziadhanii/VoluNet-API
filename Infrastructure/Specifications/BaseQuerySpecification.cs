namespace Infrastructure.Specifications;

public abstract class BaseQuerySpecification<TEntity, TResult> : IQuerySpecification<TEntity, TResult>
    where TEntity : class
{
    public abstract Func<IQueryable<TEntity>, IQueryable<TResult>> Query { get; }
}
