using API.Abstractions;
using Core.DTOs.Admin;
using Core.Interfaces;

namespace API.Controllers;

/// <summary>
/// The platform's own controls. Every action here requires the Admin role.
/// </summary>
public class AdminController(IAdminService adminService) : BaseApiController
{
    [HttpGet("charities")]
    [Authorize(Roles = Roles.Admin)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Admin)]
    public async Task<ActionResult<List<AdminAccountResponse>>> GetCharities()
        => HandleResult(await adminService.GetCharitiesAsync());

    [HttpGet("volunteers")]
    [Authorize(Roles = Roles.Admin)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Admin)]
    public async Task<ActionResult<List<AdminAccountResponse>>> GetVolunteers()
        => HandleResult(await adminService.GetVolunteersAsync());

    [HttpPost("charities/{charityId}/suspend")]
    [Authorize(Roles = Roles.Admin)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Admin)]
    public async Task<IActionResult> SuspendCharity(string charityId, [FromBody] SuspendAccountRequest request)
    {
        var result = await adminService.SuspendCharityAsync(charityId, request.Reason);
        return result.IsSuccess ? NoContent() : result.ToProblem();
    }

    [HttpPost("volunteers/{volunteerId}/suspend")]
    [Authorize(Roles = Roles.Admin)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Admin)]
    public async Task<IActionResult> SuspendVolunteer(string volunteerId, [FromBody] SuspendAccountRequest request)
    {
        var result = await adminService.SuspendVolunteerAsync(volunteerId, request.Reason);
        return result.IsSuccess ? NoContent() : result.ToProblem();
    }

    [HttpDelete("opportunities/{opportunityId:int}")]
    [Authorize(Roles = Roles.Admin)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Admin)]
    public async Task<IActionResult> RemoveOpportunity(int opportunityId, [FromQuery] string reason)
    {
        var result = await adminService.RemoveOpportunityAsync(opportunityId, reason);
        return result.IsSuccess ? NoContent() : result.ToProblem();
    }
}
