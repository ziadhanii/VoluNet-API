using API.Abstractions;
using Core.DTOs.Volunteer;

namespace API.Controllers;

[Authorize(Roles = Roles.Charity)]
[ApiExplorerSettings(GroupName = SwaggerDocsConstant.Charity)]
public class VolunteerController(IVolunteerService volunteerService) : BaseApiController
{
    
    
    
    [HttpGet("opportunities")]
    public async Task<IActionResult> GetVolunteersInOpportunitiesByCharity()
    {
        var result = await volunteerService.GetVolunteersInOpportunitiesByCharityAsync(User.GetId());

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    
    
    
    [HttpGet("charities")]
    public async Task<IActionResult> GetVolunteersInCharityByCharity()
    {
        var result = await volunteerService.GetVolunteersInCharityByCharityAsync(User.GetId());

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    
    
    
    [HttpPost("notify")]
    public async Task<IActionResult> SendNotificationOrEmail([FromForm] SendNotificationRequest request)
    {
        var result = await volunteerService.SendNotificationOrEmailAsync(request, User.GetId());

        return result.IsSuccess ? NoContent() : result.ToProblem();
    }

    
    
    
    [HttpGet("{volunteerId}")]
    public async Task<IActionResult> GetVolunteerById(string volunteerId)
    {
        var result = await volunteerService.GetVolunteerByIdAsync(volunteerId, User.GetId());

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    [HttpDelete("{volunteerId}")]
    public async Task<IActionResult> DeleteVolunteer(string volunteerId)
    {
        var result = await volunteerService.DeleteVolunteerAsync(volunteerId, User.GetId());

        return result.IsSuccess ? NoContent() : result.ToProblem();
    }
}
