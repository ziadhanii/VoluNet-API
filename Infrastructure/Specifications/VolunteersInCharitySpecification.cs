namespace Infrastructure.Specifications;

public class VolunteersInCharitySpecification(string charityId, TypeAdapterConfig mapperConfig)
    : BaseQuerySpecification<VolunteerInCharity, VolunteerResponse>
{
    public override Func<IQueryable<VolunteerInCharity>, IQueryable<VolunteerResponse>> Query =>
        query => query
            .Where(membership => membership.CharityId == charityId)
            .Select(membership => membership.Volunteer)
            .ProjectToType<VolunteerResponse>(mapperConfig);
}
