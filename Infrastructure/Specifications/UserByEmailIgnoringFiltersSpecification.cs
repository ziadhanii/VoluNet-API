namespace Infrastructure.Specifications;

public class UserByEmailIgnoringFiltersSpecification : BaseSpecifications<AppUser>
{
    public UserByEmailIgnoringFiltersSpecification(string email)
        : base(user => user.Email == email)
        => IgnoreQueryFilters = true;
}
