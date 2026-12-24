using API.Caching;
using Core.Caching;
using Core.Contracts.Requests.Dashboard;
using Core.Interfaces;

namespace API.Controllers;

public class DashboardController(IDashboardService dashboardService) : BaseApiController
{
    [HttpGet("charity")]
    [Authorize(Roles = Roles.Charity)]
    [Cache(CacheResource.Statistics, 60)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Charity)]
    public async Task<IActionResult> GetCharityDashboard([FromQuery] DashboardFilterRequest filter)
    {
        var result = await dashboardService.GetCharityDashboardAsync(User.GetId(), filter);

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    [HttpGet("volunteer")]
    [Authorize(Roles = Roles.Volunteer)]
    [Cache(CacheResource.Statistics, 60)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    public async Task<IActionResult> GetVolunteerDashboard([FromQuery] DashboardFilterRequest filter)
    {
        var result = await dashboardService.GetVolunteerDashboardAsync(User.GetId(), filter);

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    [HttpGet("admin")]
    [Authorize(Roles = Roles.Admin)]
    [Cache(CacheResource.Statistics, 60)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Admin)]
    public async Task<IActionResult> GetAdminDashboard([FromQuery] DashboardFilterRequest filter)
    {
        var result = await dashboardService.GetAdminDashboardAsync(filter);

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
}
