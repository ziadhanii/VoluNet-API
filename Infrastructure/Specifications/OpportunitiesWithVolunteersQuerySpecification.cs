namespace Infrastructure.Specifications;

public class OpportunitiesWithVolunteersQuerySpecification
    : BaseQuerySpecification<Opportunity, Opportunity>
{
    public override Func<IQueryable<Opportunity>, IQueryable<Opportunity>> Query =>
        query => query
            .Include(opportunity => opportunity.VolunteerOpportunities)
            .ThenInclude(application => application.Volunteer);
}
