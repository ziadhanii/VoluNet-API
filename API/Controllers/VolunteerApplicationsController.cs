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
    public async Task<ActionResult<List<VolunteerOpportunityResponse>>> GetCharityApplications(
        [FromQuery] VolunteerApplicationFilterRequest request)
        => HandleResult(await applicationService.GetCharityApplicationsAsync(request, User.GetId()));

    /// <summary>
    /// Retrieves all volunteer applications submitted by the current volunteer.
    /// </summary>
    [HttpGet("my-applications")]
    [Authorize(Roles = Roles.Volunteer)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    public async Task<ActionResult<PaginatedList<OpportunityApplicationResponse>>> GetVolunteerApplications(
        [FromQuery] PagedRequest specParams)
        => HandleResult(await applicationService.GetVolunteerApplicationsAsync(specParams, User.GetId()));

    /// <summary>
    /// Allows a volunteer to apply for a specific opportunity.
    /// </summary>
    [HttpPost("apply/{opportunityId:int}")]
    [Authorize(Roles = Roles.Volunteer)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    public async Task<ActionResult> SubmitApplication(int opportunityId)
        => HandleResult(await applicationService.SubmitApplicationAsync(
            opportunityId, User.GetId(), User.FindFirstValue("FullName")));

    /// <summary>
    /// Accepts a volunteer's application for a specific opportunity.
    /// </summary>
    [HttpPut("accept/{id:int}")]
    [Authorize(Roles = Roles.Charity)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Charity)]
    public async Task<ActionResult> ApproveApplication(int id)
        => HandleResult(await applicationService.ApproveApplicationAsync(id));

    /// <summary>
    /// Rejects a volunteer's application for a specific opportunity.
    /// </summary>
    [HttpPut("reject/{id:int}")]
    [Authorize(Roles = Roles.Charity)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Charity)]
    public async Task<ActionResult> RejectApplication(int id)
        => HandleResult(await applicationService.RejectApplicationAsync(id));

    /// <summary>
    /// Updates the rejection reason for a volunteer application.
    /// </summary>
    [HttpPut("rejection-reason/{id:int}")]
    [Authorize(Roles = Roles.Charity)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Charity)]
    public async Task<IActionResult> SetRejectionReason(int id, [FromBody] RejectionReasonRequest rejectionReason)
        => HandleResult(await applicationService.SetRejectionReasonAsync(id, rejectionReason));

    /// <summary>
    /// Cancels a volunteer's application for a specific opportunity.
    /// </summary>
    [HttpDelete("cancel/{opportunityId:int}")]
    [Authorize(Roles = Roles.Volunteer)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    public async Task<ActionResult> CancelApplication(int opportunityId)
        => HandleResult(await applicationService.CancelApplicationAsync(
            opportunityId, User.GetId(), User.FindFirstValue("FullName")));

    [HttpPut("rate/{id:int}")]
    [Authorize(Roles = Roles.Charity)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Charity)]
    public async Task<ActionResult> RateVolunteer(int id, [FromBody] RateVolunteerRequest request)
        => HandleResult(await applicationService.RateVolunteerAsync(id, request));
}
