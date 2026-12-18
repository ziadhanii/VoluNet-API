using System.Linq.Expressions;

namespace Core.Specifications;

public interface ISpecifications<T>
{
    Expression<Func<T, bool>>? Criteria { get; }

    public List<Expression<Func<T, object>>> Includes { get; }
    Expression<Func<T, object>> OrderBy { get; }
    Expression<Func<T, object>> OrderByDescending { get; }

    public int Skip { set; get; }
    public int Take { set; get; }
    public bool IsPagingEnabled { set; get; }

    /// <summary>
    /// Set only by a query that has a reason to see soft-deleted rows, such as the
    /// admin lists. Everything else keeps the global filter.
    /// </summary>
    bool IgnoreQueryFilters { get; }
}