using Core.Common;
using Core.DTOs.Statistics;
using Core.Errors;
using Core.Interfaces;
using Infrastructure.Data;

namespace Infrastructure.Services;

public class StatisticsService(Taw3nyContext context) : IStatisticsService
{
    public async Task<Result<TotalVolunteerHoursResponse>> GetTotalVolunteerHoursAsync()
    {
        var totalVolunteerHours = await context.Volunteers
            .SumAsync(v => v.TotalVolunteerHours);

        if (totalVolunteerHours == 0)
            return Result.Failure<TotalVolunteerHoursResponse>(StatisticsErrors.NoVolunteers);

        return Result.Success(new TotalVolunteerHoursResponse { TotalVolunteerHours = totalVolunteerHours });
    }

    public async Task<Result<IEnumerable<CategoryPercentageResponse>>> GetCategoryHoursPercentagesAsync()
    {
        var totalHours = await context.Opportunities
            .SumAsync(o => o.TotalHours);

        if (totalHours == 0)
            return Result.Failure<IEnumerable<CategoryPercentageResponse>>(StatisticsErrors.NoOpportunities);

        var categoryHourPercentages = await context.Opportunities
            .GroupBy(o => o.Category)
            .Select(g => new CategoryPercentageResponse
            {
                Category = g.Key.ToString(),
                Percentage = totalHours > 0 ? (int)Math.Round((double)g.Sum(o => o.TotalHours) / totalHours * 100) : 0
            })
            .ToListAsync();

        return Result.Success<IEnumerable<CategoryPercentageResponse>>(categoryHourPercentages);
    }

    public async Task<Result<IEnumerable<CategoryPercentageResponse>>> GetCategoryVolunteerCompletionPercentagesAsync()
    {
        var allOpportunities = await context.Opportunities
            .Include(o => o.VolunteerOpportunities)
            .ThenInclude(vo => vo.Volunteer)
            .ToListAsync();

        if (allOpportunities.Count == 0)
            return Result.Failure<IEnumerable<CategoryPercentageResponse>>(StatisticsErrors.NoOpportunities);

        var totalCompletedHours = allOpportunities
            .Sum(o => o.VolunteerOpportunities
                .Where(vo => vo.Status == VolunteerOpportunityStatus.Approved)
                .Sum(vo => Math.Min(vo.Volunteer.TotalVolunteerHours, o.TotalHours)));

        if (totalCompletedHours == 0)
            return Result.Success<IEnumerable<CategoryPercentageResponse>>(new List<CategoryPercentageResponse>());

        var categoryCompletionPercentages = allOpportunities
            .GroupBy(o => o.Category)
            .Select(g => new CategoryPercentageResponse
            {
                Category = g.Key.ToString(),
                Percentage = totalCompletedHours > 0
                    ? (int)Math.Round(
                        g.Sum(o => o.VolunteerOpportunities
                            .Where(vo => vo.Status == VolunteerOpportunityStatus.Approved)
                            .Sum(vo => Math.Min(vo.Volunteer.TotalVolunteerHours, o.TotalHours)))
                        / (double)totalCompletedHours * 100)
                    : 0
            })
            .ToList();

        return Result.Success<IEnumerable<CategoryPercentageResponse>>(categoryCompletionPercentages);
    }

    public async Task<Result<IEnumerable<VolunteerHoursPerYearResponse>>> GetVolunteerHoursPerYearAsync()
    {
        var volunteerHoursPerYear = await context.VolunteersInOpportunities
            .Include(vo => vo.Opportunity)
            .Include(vo => vo.Volunteer)
            .GroupBy(vo => vo.Opportunity.StartDate.Year)
            .Select(group => new
            {
                Year = group.Key,
                TotalVolunteerHours = group.Sum(vo => vo.Volunteer.TotalVolunteerHours)
            })
            .OrderBy(stat => stat.Year)
            .ToListAsync();

        if (volunteerHoursPerYear.Count == 0)
            return Result.Failure<IEnumerable<VolunteerHoursPerYearResponse>>(StatisticsErrors.NoVolunteerHoursData);

        var result = volunteerHoursPerYear.Select(v => new VolunteerHoursPerYearResponse
        {
            Year = v.Year,
            TotalVolunteerHours = v.TotalVolunteerHours
        }).ToList();

        return Result.Success<IEnumerable<VolunteerHoursPerYearResponse>>(result);
    }
}
