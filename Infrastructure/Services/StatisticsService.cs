namespace Infrastructure.Services;

public class StatisticsService(IUnitOfWork unitOfWork) : IStatisticsService
{
    public async Task<Result<TotalVolunteerHoursResponse>> GetTotalVolunteerHoursAsync()
    {
        var totalVolunteerHours = await unitOfWork.Repository<Volunteer>()
            .SumAsync(new AllVolunteersSpecification(), volunteer => volunteer.TotalVolunteerHours);

        if (totalVolunteerHours == 0)
            return Result.Failure<TotalVolunteerHoursResponse>(StatisticsErrors.NoVolunteers);

        return Result.Success(new TotalVolunteerHoursResponse { TotalVolunteerHours = totalVolunteerHours });
    }

    public async Task<Result<IEnumerable<CategoryPercentageResponse>>> GetCategoryHoursPercentagesAsync()
    {
        var totalHours = await unitOfWork.Repository<Opportunity>()
            .SumAsync(new AllOpportunitiesSpecification(), opportunity => opportunity.TotalHours);

        if (totalHours == 0)
            return Result.Failure<IEnumerable<CategoryPercentageResponse>>(StatisticsErrors.NoOpportunities);

        var categoryHourPercentages = await unitOfWork.Repository<Opportunity>()
            .GetListAsync(new CategoryHoursPercentagesQuerySpecification(totalHours));

        return Result.Success<IEnumerable<CategoryPercentageResponse>>(categoryHourPercentages);
    }

    public async Task<Result<IEnumerable<CategoryPercentageResponse>>> GetCategoryVolunteerCompletionPercentagesAsync()
    {
        var allOpportunities = await unitOfWork.Repository<Opportunity>()
            .GetListAsync(new OpportunitiesWithVolunteersQuerySpecification());

        if (allOpportunities.Count == 0)
            return Result.Failure<IEnumerable<CategoryPercentageResponse>>(StatisticsErrors.NoOpportunities);

        var totalCompletedHours = allOpportunities
            .Sum(opportunity => opportunity.VolunteerOpportunities
                .Where(application => application.Status == VolunteerOpportunityStatus.Approved)
                .Sum(application => Math.Min(application.Volunteer.TotalVolunteerHours, opportunity.TotalHours)));

        if (totalCompletedHours == 0)
            return Result.Success<IEnumerable<CategoryPercentageResponse>>(new List<CategoryPercentageResponse>());

        var categoryCompletionPercentages = allOpportunities
            .GroupBy(opportunity => opportunity.Category)
            .Select(group => new CategoryPercentageResponse
            {
                Category = group.Key.ToString(),
                Percentage = totalCompletedHours > 0
                    ? (int)Math.Round(
                        group.Sum(opportunity => opportunity.VolunteerOpportunities
                            .Where(application => application.Status == VolunteerOpportunityStatus.Approved)
                            .Sum(application => Math.Min(application.Volunteer.TotalVolunteerHours,
                                opportunity.TotalHours)))
                        / (double)totalCompletedHours * 100)
                    : 0
            })
            .ToList();

        return Result.Success<IEnumerable<CategoryPercentageResponse>>(categoryCompletionPercentages);
    }

    public async Task<Result<IEnumerable<VolunteerHoursPerYearResponse>>> GetVolunteerHoursPerYearAsync()
    {
        var volunteerHoursPerYear = await unitOfWork.Repository<VolunteerInOpportunity>()
            .GetListAsync(new VolunteerHoursPerYearQuerySpecification());

        if (volunteerHoursPerYear.Count == 0)
            return Result.Failure<IEnumerable<VolunteerHoursPerYearResponse>>(StatisticsErrors.NoVolunteerHoursData);

        return Result.Success<IEnumerable<VolunteerHoursPerYearResponse>>(volunteerHoursPerYear);
    }
}
