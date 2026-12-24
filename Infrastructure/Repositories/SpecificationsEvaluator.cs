namespace Infrastructure.Repositories;

internal static class SpecificationsEvaluator<T> where T : class
{
    public static IQueryable<T> GetQuery(IQueryable<T> inputquery, ISpecifications<T> specification)
    {
        var query = specification.IgnoreQueryFilters
            ? inputquery.IgnoreQueryFilters()
            : inputquery;

        if (specification.Criteria != null)
            query = query.Where(specification.Criteria);

        if (specification.OrderBy is not null)
            query = query.OrderBy(specification.OrderBy);

        else if (specification.OrderByDescending is not null)
            query = query.OrderByDescending(specification.OrderByDescending);

        if (specification.IsPagingEnabled)
            query = query.Skip(specification.Skip).Take(specification.Take);

        query = specification.Includes.Aggregate(query,
            (currentQuery, includeExpression) => currentQuery.Include(includeExpression));

        return query;
    }
}