namespace Infrastructure.Specifications;

public class TopCharitiesQuerySpecification : BaseQuerySpecification<Charity, TopCharityResponse>
{
    public override Func<IQueryable<Charity>, IQueryable<TopCharityResponse>> Query =>
        query => query
            .Select(charity => new TopCharityResponse(charity.Id, charity.User.FullName,
                charity.VolunteerOpportunities.Count, charity.VolunteerCharities.Count))
            .OrderByDescending(charity => charity.Opportunities)
            .Take(5);
}
