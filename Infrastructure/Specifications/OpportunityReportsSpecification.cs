namespace Infrastructure.Specifications;

public class OpportunityReportsSpecification : BaseSpecifications<OpportunityReport>
{
    public OpportunityReportsSpecification(OpportunityReportStatus? status)
        : base(r => status == null || r.Status == status)
    {
        Includes.Add(r => r.Opportunity);
        Includes.Add(r => r.Volunteer);
        AddOrderByDescending(r => r.CreatedAt);
    }
}
