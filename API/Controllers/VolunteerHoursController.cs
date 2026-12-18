using API.Abstractions;
using Core.DTOs.Volunteer;

namespace API.Controllers;

[ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
public class VolunteerHoursController(IVolunteerHoursService volunteerHoursService)
    : BaseApiController
{
    
    
    
    
    
    [HttpGet("honor-board")]
    public async Task<IActionResult> GetHonorBoard(int topCount = 10)
    {
        var result = await volunteerHoursService.GetHonorBoardAsync(topCount);

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    
    
    
    
    
    [HttpGet("{userId}")]
    public async Task<IActionResult> GetVolunteerHoursByUserId(string userId)
    {
        var result = await volunteerHoursService.GetVolunteerHoursByUserIdAsync(userId);

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    
    
    
    
    [HttpGet("my-hours")]
    [Authorize(Roles = Roles.Volunteer)]
    public async Task<IActionResult> GetMyVolunteerHours()
    {
        var result = await volunteerHoursService.GetMyVolunteerHoursAsync(User.GetId());

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
}
