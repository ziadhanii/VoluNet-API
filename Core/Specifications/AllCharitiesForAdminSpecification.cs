namespace Core.Specifications;

/// <summary>
/// Every charity, suspended ones included, with its opportunities counted.
/// </summary>
public class AllCharitiesForAdminSpecification : BaseSpecifications<Charity>
{
    public AllCharitiesForAdminSpecification() : base(c => true)
    {
        Includes.Add(c => c.User);
        Includes.Add(c => c.VolunteerOpportunities);
        IgnoreQueryFilters = true;
    }
}
