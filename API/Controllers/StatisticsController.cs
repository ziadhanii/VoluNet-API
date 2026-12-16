using API.Abstractions;
using Core.Abstractions;
using Core.Abstractions.Errors;

namespace API.Controllers;

[ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
public class StatisticsController(Taw3nyContext context) : BaseApiController
{
    /// <summary>
    /// Gets the total volunteer hours from all volunteers.
    /// إجمالي ساعات العمل التطوعية من جميع المتطوعين
    /// </summary>
    /// <returns>The total volunteer hours wrapped in a <see cref="TotalVolunteerHoursResponse"/>.</returns>
    [HttpGet("total-volunteer-hours")]
    public async Task<ActionResult<TotalVolunteerHoursResponse>> GetTotalVolunteerHours()
    {
        var totalVolunteerHours = await context.Volunteers
            .SumAsync(v => v.TotalVolunteerHours);

        if (totalVolunteerHours == 0)
            return Result.Failure<TotalVolunteerHoursResponse>(StatisticsErrors.NoVolunteers).ToProblem();

        return HandleResult(Result.Success(new TotalVolunteerHoursResponse { TotalVolunteerHours = totalVolunteerHours }));
    }

    /// <summary>
    /// Gets the percentage of hours completed in each category.
    /// النسب المئوية للفرص في كل فئة
    /// </summary>
    /// <returns>A list of category hours with percentage of completion.</returns>
    [HttpGet("category-hours-percentages")]
    public async Task<ActionResult<IEnumerable<CategoryPercentageResponse>>> GetCategoryHoursPercentages()
    {
        var totalHours = await context.Opportunities
            .SumAsync(o => o.TotalHours);

        if (totalHours == 0)
            return Result.Failure<IEnumerable<CategoryPercentageResponse>>(StatisticsErrors.NoOpportunities).ToProblem();

        var categoryHourPercentages = await context.Opportunities
            .GroupBy(o => o.Category)
            .Select(g => new CategoryPercentageResponse
            {
                Category = g.Key.ToString(),
                Percentage = totalHours > 0 ? (int)Math.Round((double)g.Sum(o => o.TotalHours) / totalHours * 100) : 0
            })
            .ToListAsync();

        return Ok(categoryHourPercentages);
    }

    /// <summary>
    /// Gets the completion percentage of volunteer opportunities per category.
    /// النسبة المئوية للفرص التطوعية المكتملة حسب الفئة
    /// </summary>
    /// <returns>A list of <see cref="CategoryPercentageResponse"/> containing category-wise completion percentages.</returns>
    [HttpGet("category-volunteer-completion-percentages")]
    public async Task<ActionResult<IEnumerable<CategoryPercentageResponse>>> GetCategoryVolunteerCompletionPercentages()
    {
        var allOpportunities = await context.Opportunities
            .Include(o => o.VolunteerOpportunities)
            .ThenInclude(vo => vo.Volunteer)
            .ToListAsync();

        if (allOpportunities.Count == 0)
            return Result.Failure<IEnumerable<CategoryPercentageResponse>>(StatisticsErrors.NoOpportunities).ToProblem();

        var totalCompletedHours = allOpportunities
            .Sum(o => o.VolunteerOpportunities
                .Where(vo => vo.Status == VolunteerOpportunityStatus.Approved)
                .Sum(vo => Math.Min(vo.Volunteer.TotalVolunteerHours, o.TotalHours)));

        if (totalCompletedHours == 0)
            return Ok(new List<CategoryPercentageResponse>());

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


        return Ok(categoryCompletionPercentages);
    }

    /// <summary>
    /// Gets the total volunteer hours contributed per year.
    /// إجمالي الساعات التطوعية حسب السنة
    /// </summary>
    /// <returns>A list of <see cref="VolunteerHoursPerYearResponse"/> containing volunteer hours for each year.</returns>
    [HttpGet("volunteer-hours-per-year")]
    public async Task<IActionResult> GetVolunteerHoursPerYear()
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
            return Result.Failure<IEnumerable<VolunteerHoursPerYearResponse>>(StatisticsErrors.NoVolunteerHoursData).ToProblem();

        var result = volunteerHoursPerYear.Select(v => new VolunteerHoursPerYearResponse
        {
            Year = v.Year,
            TotalVolunteerHours = v.TotalVolunteerHours
        }).ToList();

        return Ok(result);
    }
}