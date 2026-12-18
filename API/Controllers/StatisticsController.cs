using Core.DTOs.Statistics;

using Core.DTOs.Statistics;
namespace API.Controllers;

[ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
public class StatisticsController(IStatisticsService statisticsService) : BaseApiController
{
    
    
    
    
    
    [HttpGet("total-volunteer-hours")]
    public async Task<IActionResult> GetTotalVolunteerHours()
    {
        var result = await statisticsService.GetTotalVolunteerHoursAsync();

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    
    
    
    
    
    [HttpGet("category-hours-percentages")]
    public async Task<IActionResult> GetCategoryHoursPercentages()
    {
        var result = await statisticsService.GetCategoryHoursPercentagesAsync();

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    
    
    
    
    
    [HttpGet("category-volunteer-completion-percentages")]
    public async Task<IActionResult> GetCategoryVolunteerCompletionPercentages()
    {
        var result = await statisticsService.GetCategoryVolunteerCompletionPercentagesAsync();

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    
    
    
    
    
    [HttpGet("volunteer-hours-per-year")]
    public async Task<IActionResult> GetVolunteerHoursPerYear()
    {
        var result = await statisticsService.GetVolunteerHoursPerYearAsync();

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
}
