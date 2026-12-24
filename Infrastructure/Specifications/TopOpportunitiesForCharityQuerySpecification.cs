namespace Infrastructure.Specifications;

public class TopOpportunitiesForCharityQuerySpecification(string charityId)
    : BaseQuerySpecification<Opportunity, TopOpportunityResponse>
{
    public override Func<IQueryable<Opportunity>, IQueryable<TopOpportunityResponse>> Query =>
        query => query
            .Where(opportunity => opportunity.CharityId == charityId)
            .OrderByDescending(opportunity => opportunity.VolunteerOpportunities.Count)
            .Take(5)
            .Select(opportunity => new TopOpportunityResponse(opportunity.Id, opportunity.Title,
                opportunity.StartDate, opportunity.VolunteerOpportunities.Count));
}
