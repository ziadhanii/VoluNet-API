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
    public async Task<ActionResult<TotalVolunteerHoursResponse>> GetTotalVolunteerHours()
        => HandleResult(await statisticsService.GetTotalVolunteerHoursAsync());

    /// <summary>
    /// Gets the percentage of hours completed in each category.
    /// النسب المئوية للفرص في كل فئة
    /// </summary>
    /// <returns>A list of category hours with percentage of completion.</returns>
    [HttpGet("category-hours-percentages")]
    public async Task<ActionResult<IEnumerable<CategoryPercentageResponse>>> GetCategoryHoursPercentages()
        => HandleResult(await statisticsService.GetCategoryHoursPercentagesAsync());

    /// <summary>
    /// Gets the completion percentage of volunteer opportunities per category.
    /// النسبة المئوية للفرص التطوعية المكتملة حسب الفئة
    /// </summary>
    /// <returns>A list of <see cref="CategoryPercentageResponse"/> containing category-wise completion percentages.</returns>
    [HttpGet("category-volunteer-completion-percentages")]
    public async Task<ActionResult<IEnumerable<CategoryPercentageResponse>>> GetCategoryVolunteerCompletionPercentages()
        => HandleResult(await statisticsService.GetCategoryVolunteerCompletionPercentagesAsync());

    /// <summary>
    /// Gets the total volunteer hours contributed per year.
    /// إجمالي الساعات التطوعية حسب السنة
    /// </summary>
    /// <returns>A list of <see cref="VolunteerHoursPerYearResponse"/> containing volunteer hours for each year.</returns>
    [HttpGet("volunteer-hours-per-year")]
    public async Task<ActionResult<IEnumerable<VolunteerHoursPerYearResponse>>> GetVolunteerHoursPerYear()
        => HandleResult(await statisticsService.GetVolunteerHoursPerYearAsync());
}
