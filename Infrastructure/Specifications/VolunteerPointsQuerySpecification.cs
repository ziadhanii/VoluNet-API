namespace Infrastructure.Specifications;

public class VolunteerPointsQuerySpecification(string volunteerId)
    : BaseQuerySpecification<Volunteer, int>
{
    public override Func<IQueryable<Volunteer>, IQueryable<int>> Query =>
        query => query
            .Where(volunteer => volunteer.Id == volunteerId)
            .Select(volunteer => volunteer.TotalPoints);
}
