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
    public async Task<ActionResult<List<VolunteerResponse>>> GetVolunteersInOpportunitiesByCharity()
        => HandleResult(await volunteerService.GetVolunteersInOpportunitiesByCharityAsync(User.GetId()));

    /// <summary>
    /// Retrieves a list of volunteers directly associated with the charity.
    /// </summary>
    [HttpGet("charities")]
    public async Task<ActionResult<List<VolunteerResponse>>> GetVolunteersInCharityByCharity()
        => HandleResult(await volunteerService.GetVolunteersInCharityByCharityAsync(User.GetId()));

    /// <summary>
    /// Sends a notification or an email to a volunteer.
    /// </summary>
    [HttpPost("notify")]
    public async Task<IActionResult> SendNotificationOrEmail([FromForm] SendNotificationRequest request)
        => HandleResult(await volunteerService.SendNotificationOrEmailAsync(request, User.GetId()));

    /// <summary>
    /// Retrieves detailed information about a specific volunteer by ID.
    /// </summary>
    [HttpGet("{volunteerId}")]
    public async Task<ActionResult<VolunteerResponse>> GetVolunteerById(string volunteerId)
        => HandleResult(await volunteerService.GetVolunteerByIdAsync(volunteerId, User.GetId()));

    [HttpDelete("{volunteerId}")]
    public async Task<IActionResult> DeleteVolunteer(string volunteerId)
        => HandleResult(await volunteerService.DeleteVolunteerAsync(volunteerId, User.GetId()));
}
