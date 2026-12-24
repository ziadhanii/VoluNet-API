namespace Infrastructure.Specifications;

public class VolunteersInOpportunitiesByCharitySpecification(string charityId, TypeAdapterConfig mapperConfig)
    : BaseQuerySpecification<VolunteerInOpportunity, VolunteerResponse>
{
    public override Func<IQueryable<VolunteerInOpportunity>, IQueryable<VolunteerResponse>> Query =>
        query => query
            .Where(application => application.Opportunity.CharityId == charityId)
            .Select(application => application.Volunteer)
            .Distinct()
            .ProjectToType<VolunteerResponse>(mapperConfig);
}
