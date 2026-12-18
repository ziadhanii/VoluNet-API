using API.Abstractions;
using Core.DTOs.VolunteerOpportunity;
using Core.Enums;
using Core.Specifications;

namespace API.Controllers;

public class VolunteerApplicationsController(IVolunteerApplicationService applicationService)
    : BaseApiController
{
    /// <summary>
    /// Retrieves volunteer applications for a charity organization.
    /// </summary>
    [HttpGet]
    [Authorize(Roles = Roles.Charity)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Charity)]
    public async Task<IActionResult> GetCharityApplications(
        [FromQuery] VolunteerApplicationFilterRequest request)
    {
        var result = await applicationService.GetCharityApplicationsAsync(request, User.GetId());

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    /// <summary>
    /// Retrieves all volunteer applications submitted by the current volunteer.
    /// </summary>
    [HttpGet("my-applications")]
    [Authorize(Roles = Roles.Volunteer)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    public async Task<IActionResult> GetVolunteerApplications(
        [FromQuery] PagedRequest specParams)
    {
        var result = await applicationService.GetVolunteerApplicationsAsync(specParams, User.GetId());

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    /// <summary>
    /// Allows a volunteer to apply for a specific opportunity.
    /// </summary>
    [HttpPost("apply/{opportunityId:int}")]
    [Authorize(Roles = Roles.Volunteer)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    public async Task<IActionResult> SubmitApplication(int opportunityId)
    {
        var result = await applicationService.SubmitApplicationAsync(
            opportunityId, User.GetId(), User.FindFirstValue("FullName"));

        return result.IsSuccess ? NoContent() : result.ToProblem();
    }

    /// <summary>
    /// Accepts a volunteer's application for a specific opportunity.
    /// </summary>
    [HttpPut("accept/{id:int}")]
    [Authorize(Roles = Roles.Charity)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Charity)]
    public async Task<IActionResult> ApproveApplication(int id)
    {
        var result = await applicationService.ApproveApplicationAsync(id);

        return result.IsSuccess ? NoContent() : result.ToProblem();
    }

    /// <summary>
    /// Rejects a volunteer's application for a specific opportunity.
    /// </summary>
    [HttpPut("reject/{id:int}")]
    [Authorize(Roles = Roles.Charity)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Charity)]
    public async Task<IActionResult> RejectApplication(int id)
    {
        var result = await applicationService.RejectApplicationAsync(id);

        return result.IsSuccess ? NoContent() : result.ToProblem();
    }

    /// <summary>
    /// Updates the rejection reason for a volunteer application.
    /// </summary>
    [HttpPut("rejection-reason/{id:int}")]
    [Authorize(Roles = Roles.Charity)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Charity)]
    public async Task<IActionResult> SetRejectionReason(int id, [FromBody] RejectionReasonRequest rejectionReason)
    {
        var result = await applicationService.SetRejectionReasonAsync(id, rejectionReason);

        return result.IsSuccess ? NoContent() : result.ToProblem();
    }

    /// <summary>
    /// Cancels a volunteer's application for a specific opportunity.
    /// </summary>
    [HttpDelete("cancel/{opportunityId:int}")]
    [Authorize(Roles = Roles.Volunteer)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    public async Task<IActionResult> CancelApplication(int opportunityId)
    {
        var result = await applicationService.CancelApplicationAsync(
            opportunityId, User.GetId(), User.FindFirstValue("FullName"));

        return result.IsSuccess ? NoContent() : result.ToProblem();
    }

    [HttpPut("rate/{id:int}")]
    [Authorize(Roles = Roles.Charity)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Charity)]
    public async Task<IActionResult> RateVolunteer(int id, [FromBody] RateVolunteerRequest request)
    {
        var result = await applicationService.RateVolunteerAsync(id, request);

        return result.IsSuccess ? NoContent() : result.ToProblem();
    }
}
