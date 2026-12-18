namespace Core.Specifications;

public class AllOpportunitiesForAdminSpecification : BaseSpecifications<Opportunity>
{
    public AllOpportunitiesForAdminSpecification() : base(o => true)
    {
        IgnoreQueryFilters = true;
    }
}
