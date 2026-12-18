namespace Infrastructure.Specifications;

public class AllCharitiesForAdminSpecification : BaseSpecifications<Charity>
{
    public AllCharitiesForAdminSpecification() : base(c => true)
    {
        Includes.Add(c => c.User);
        Includes.Add(c => c.VolunteerOpportunities);
        IgnoreQueryFilters = true;
    }
}
