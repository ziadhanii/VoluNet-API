namespace Infrastructure.Specifications;

public class VolunteerHoursPerYearQuerySpecification
    : BaseQuerySpecification<VolunteerInOpportunity, VolunteerHoursPerYearResponse>
{
    public override Func<IQueryable<VolunteerInOpportunity>, IQueryable<VolunteerHoursPerYearResponse>> Query =>
        query => query
            .GroupBy(application => application.Opportunity.StartDate.Year)
            .Select(group => new VolunteerHoursPerYearResponse
            {
                Year = group.Key,
                TotalVolunteerHours = group.Sum(application => application.Volunteer.TotalVolunteerHours)
            })
            .OrderBy(statistics => statistics.Year);
}
