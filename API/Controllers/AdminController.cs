using Core.Contracts.Requests.Admin;

namespace API.Controllers;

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
    [InvalidateCache(CacheResource.Statistics)]
    public async Task<IActionResult> SuspendCharity(string charityId, [FromBody] SuspendAccountRequest request)
    {
        var result = await adminService.SuspendCharityAsync(charityId, request.Reason);
        return result.IsSuccess ? NoContent() : result.ToProblem();
    }

    [HttpPost("volunteers/{volunteerId}/suspend")]
    [Authorize(Roles = Roles.Admin)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Admin)]
    [InvalidateCache(CacheResource.Statistics)]
    public async Task<IActionResult> SuspendVolunteer(string volunteerId, [FromBody] SuspendAccountRequest request)
    {
        var result = await adminService.SuspendVolunteerAsync(volunteerId, request.Reason);
        return result.IsSuccess ? NoContent() : result.ToProblem();
    }

    [HttpGet("charities/{charityId}")]
    [Authorize(Roles = Roles.Admin)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Admin)]
    public async Task<IActionResult> GetCharity(string charityId)
    {
        var result = await adminService.GetCharityAsync(charityId);

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    [HttpPost("charities/{charityId}/restore")]
    [Authorize(Roles = Roles.Admin)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Admin)]
    [InvalidateCache(CacheResource.Statistics)]
    public async Task<IActionResult> RestoreCharity(string charityId)
    {
        var result = await adminService.RestoreCharityAsync(charityId);

        return result.IsSuccess ? NoContent() : result.ToProblem();
    }

    [HttpGet("volunteers/{volunteerId}")]
    [Authorize(Roles = Roles.Admin)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Admin)]
    public async Task<IActionResult> GetVolunteer(string volunteerId)
    {
        var result = await adminService.GetVolunteerAsync(volunteerId);

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    [HttpPost("volunteers/{volunteerId}/restore")]
    [Authorize(Roles = Roles.Admin)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Admin)]
    [InvalidateCache(CacheResource.Statistics)]
    public async Task<IActionResult> RestoreVolunteer(string volunteerId)
    {
        var result = await adminService.RestoreVolunteerAsync(volunteerId);

        return result.IsSuccess ? NoContent() : result.ToProblem();
    }

    [HttpGet("opportunities")]
    [Authorize(Roles = Roles.Admin)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Admin)]
    public async Task<IActionResult> GetOpportunities([FromQuery] AdminOpportunityFilterRequest request)
    {
        var result = await adminService.GetOpportunitiesAsync(request);

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    [HttpPost("opportunities/{opportunityId:int}/restore")]
    [Authorize(Roles = Roles.Admin)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Admin)]
    [InvalidateCache(CacheResource.Statistics)]
    public async Task<IActionResult> RestoreOpportunity(int opportunityId)
    {
        var result = await adminService.RestoreOpportunityAsync(opportunityId);

        return result.IsSuccess ? NoContent() : result.ToProblem();
    }

    [HttpGet("rewards")]
    [Authorize(Roles = Roles.Admin)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Admin)]
    public async Task<IActionResult> GetRewards()
    {
        var result = await adminService.GetRewardsAsync();

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    [HttpGet("lookups")]
    [Authorize(Roles = Roles.Admin)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Admin)]
    public async Task<IActionResult> GetLookups()
    {
        var result = await adminService.GetLookupsAsync();

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    [HttpGet("audit")]
    [Authorize(Roles = Roles.Admin)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Admin)]
    public async Task<IActionResult> GetAuditTrail([FromQuery] AuditFilterRequest request)
    {
        var result = await adminService.GetAuditTrailAsync(request);

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    [HttpGet("statistics")]
    [Authorize(Roles = Roles.Admin)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Admin)]
    public async Task<IActionResult> GetStatistics()
    {
        var result = await adminService.GetStatisticsAsync();

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    [HttpPost("charities/{charityId}/verification/approve")]
    [Authorize(Roles = Roles.Admin)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Admin)]
    [InvalidateCache(CacheResource.Statistics)]
    public async Task<IActionResult> ApproveCharity(string charityId)
    {
        var result = await adminService.ApproveCharityAsync(charityId);
        return result.IsSuccess ? NoContent() : result.ToProblem();
    }

    [HttpPost("charities/{charityId}/verification/reject")]
    [Authorize(Roles = Roles.Admin)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Admin)]
    [InvalidateCache(CacheResource.Statistics)]
    public async Task<IActionResult> RejectCharity(string charityId,
        [FromBody] RejectCharityVerificationRequest request)
    {
        var result = await adminService.RejectCharityAsync(charityId, request.Reason);
        return result.IsSuccess ? NoContent() : result.ToProblem();
    }

    [HttpDelete("opportunities/{opportunityId:int}")]
    [Authorize(Roles = Roles.Admin)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Admin)]
    [InvalidateCache(CacheResource.Statistics)]
    public async Task<IActionResult> RemoveOpportunity(int opportunityId, [FromQuery] string reason)
    {
        var result = await adminService.RemoveOpportunityAsync(opportunityId, reason);
        return result.IsSuccess ? NoContent() : result.ToProblem();
    }

    [HttpGet("reports")]
    [Authorize(Roles = Roles.Admin)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Admin)]
    public async Task<IActionResult> GetReports([FromQuery] OpportunityReportStatus? status)
    {
        var result = await adminService.GetReportsAsync(status);

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    [HttpPut("reports/{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Admin)]
    public async Task<IActionResult> UpdateReportStatus(int id, UpdateReportStatusRequest request)
    {
        var result = await adminService.UpdateReportStatusAsync(id, request.Status);

        return result.IsSuccess ? NoContent() : result.ToProblem();
    }
}
