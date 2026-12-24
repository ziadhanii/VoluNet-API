namespace Infrastructure.Specifications;

public class CriteriaSpecification<T>(Expression<Func<T, bool>> criteria) : BaseSpecifications<T>(criteria)
    where T : class;
