namespace Infrastructure.Specifications;

public class OpportunityForAdminSpecification : BaseSpecifications<Opportunity>
{
    public OpportunityForAdminSpecification(int opportunityId)
        : base(o => o.Id == opportunityId)
    {
        Includes.Add(o => o.Charity);
        IgnoreQueryFilters = true;
    }
}
