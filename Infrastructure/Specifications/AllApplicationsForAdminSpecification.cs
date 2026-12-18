namespace Infrastructure.Specifications;

public class AllApplicationsForAdminSpecification : BaseSpecifications<VolunteerInOpportunity>
{
    public AllApplicationsForAdminSpecification() : base(a => true)
    {
        IgnoreQueryFilters = true;
    }
}
