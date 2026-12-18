using API.Abstractions;
using Core.DTOs.Volunteer;

namespace API.Controllers;

[Authorize(Roles = Roles.Charity)]
[ApiExplorerSettings(GroupName = SwaggerDocsConstant.Charity)]
public class VolunteerController(IVolunteerService volunteerService) : BaseApiController
{
    /// <summary>
    /// Retrieves a list of volunteers participating in opportunities created by the charity.
    /// </summary>
    [HttpGet("opportunities")]
    public async Task<IActionResult> GetVolunteersInOpportunitiesByCharity()
    {
        var result = await volunteerService.GetVolunteersInOpportunitiesByCharityAsync(User.GetId());

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    /// <summary>
    /// Retrieves a list of volunteers directly associated with the charity.
    /// </summary>
    [HttpGet("charities")]
    public async Task<IActionResult> GetVolunteersInCharityByCharity()
    {
        var result = await volunteerService.GetVolunteersInCharityByCharityAsync(User.GetId());

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    /// <summary>
    /// Sends a notification or an email to a volunteer.
    /// </summary>
    [HttpPost("notify")]
    public async Task<IActionResult> SendNotificationOrEmail([FromForm] SendNotificationRequest request)
    {
        var result = await volunteerService.SendNotificationOrEmailAsync(request, User.GetId());

        return result.IsSuccess ? NoContent() : result.ToProblem();
    }

    /// <summary>
    /// Retrieves detailed information about a specific volunteer by ID.
    /// </summary>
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
