namespace Infrastructure.Specifications;

public class UpcomingOpportunitiesForVolunteerQuerySpecification(string volunteerId, DateOnly today)
    : BaseQuerySpecification<Opportunity, TopOpportunityResponse>
{
    public override Func<IQueryable<Opportunity>, IQueryable<TopOpportunityResponse>> Query =>
        query => query
            .Where(opportunity => opportunity.StartDate >= today
                                  && opportunity.VolunteerOpportunities.All(application =>
                                      application.VolunteerId != volunteerId))
            .OrderBy(opportunity => opportunity.StartDate)
            .Take(5)
            .Select(opportunity => new TopOpportunityResponse(opportunity.Id, opportunity.Title,
                opportunity.StartDate, opportunity.VolunteerOpportunities.Count));
}
