using API.Abstractions;
using Core.DTOs.Statistics;

namespace API.Controllers;

[ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
public class StatisticsController(IStatisticsService statisticsService) : BaseApiController
{
    /// <summary>
    /// Gets the total volunteer hours from all volunteers.
    /// إجمالي ساعات العمل التطوعية من جميع المتطوعين
    /// </summary>
    /// <returns>The total volunteer hours wrapped in a <see cref="TotalVolunteerHoursResponse"/>.</returns>
    [HttpGet("total-volunteer-hours")]
    public async Task<IActionResult> GetTotalVolunteerHours()
    {
        var result = await statisticsService.GetTotalVolunteerHoursAsync();

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    /// <summary>
    /// Gets the percentage of hours completed in each category.
    /// النسب المئوية للفرص في كل فئة
    /// </summary>
    /// <returns>A list of category hours with percentage of completion.</returns>
    [HttpGet("category-hours-percentages")]
    public async Task<IActionResult> GetCategoryHoursPercentages()
    {
        var result = await statisticsService.GetCategoryHoursPercentagesAsync();

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    /// <summary>
    /// Gets the completion percentage of volunteer opportunities per category.
    /// النسبة المئوية للفرص التطوعية المكتملة حسب الفئة
    /// </summary>
    /// <returns>A list of <see cref="CategoryPercentageResponse"/> containing category-wise completion percentages.</returns>
    [HttpGet("category-volunteer-completion-percentages")]
    public async Task<IActionResult> GetCategoryVolunteerCompletionPercentages()
    {
        var result = await statisticsService.GetCategoryVolunteerCompletionPercentagesAsync();

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    /// <summary>
    /// Gets the total volunteer hours contributed per year.
    /// إجمالي الساعات التطوعية حسب السنة
    /// </summary>
    /// <returns>A list of <see cref="VolunteerHoursPerYearResponse"/> containing volunteer hours for each year.</returns>
    [HttpGet("volunteer-hours-per-year")]
    public async Task<IActionResult> GetVolunteerHoursPerYear()
    {
        var result = await statisticsService.GetVolunteerHoursPerYearAsync();

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
}
