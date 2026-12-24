namespace Infrastructure.Specifications;

public class VolunteerByIdQuerySpecification(string volunteerId, TypeAdapterConfig mapperConfig)
    : BaseQuerySpecification<Volunteer, VolunteerResponse>
{
    public override Func<IQueryable<Volunteer>, IQueryable<VolunteerResponse>> Query =>
        query => query
            .Where(volunteer => volunteer.Id == volunteerId)
            .ProjectToType<VolunteerResponse>(mapperConfig);
}
