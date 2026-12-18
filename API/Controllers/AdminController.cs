using Core.DTOs.Charity;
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
    public async Task<IActionResult> GetCharities()
    {
        var result = await adminService.GetCharitiesAsync();

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    [HttpGet("volunteers")]
    [Authorize(Roles = Roles.Admin)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Admin)]
    public async Task<IActionResult> GetVolunteers()
    {
        var result = await adminService.GetVolunteersAsync();

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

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

    [HttpPost("charities/{charityId}/verification/approve")]
    [Authorize(Roles = Roles.Admin)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Admin)]
    public async Task<IActionResult> ApproveCharity(string charityId)
    {
        var result = await adminService.ApproveCharityAsync(charityId);
        return result.IsSuccess ? NoContent() : result.ToProblem();
    }

    [HttpPost("charities/{charityId}/verification/reject")]
    [Authorize(Roles = Roles.Admin)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Admin)]
    public async Task<IActionResult> RejectCharity(string charityId,
        [FromBody] RejectCharityVerificationRequest request)
    {
        var result = await adminService.RejectCharityAsync(charityId, request.Reason);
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
