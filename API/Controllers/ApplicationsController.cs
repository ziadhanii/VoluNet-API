
namespace API.Controllers;

public class ApplicationsController(IVolunteerApplicationService applicationService)
    : BaseApiController
{
    
    
    
    [HttpGet]
    [Authorize(Roles = Roles.Charity)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Charity)]
    public async Task<IActionResult> GetCharityApplications(
        [FromQuery] VolunteerApplicationFilterRequest request)
    {
        var result = await applicationService.GetCharityApplicationsAsync(request, User.GetId());

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    
    
    
    [HttpGet("mine")]
    [Authorize(Roles = Roles.Volunteer)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    public async Task<IActionResult> GetVolunteerApplications(
        [FromQuery] PagedRequest specificationParams)
    {
        var result = await applicationService.GetVolunteerApplicationsAsync(specificationParams, User.GetId());

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    
    
    
    [HttpPost("{opportunityId:int}")]
    [Authorize(Roles = Roles.Volunteer)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    [InvalidateCache(CacheResource.Statistics)]
    public async Task<IActionResult> SubmitApplication(int opportunityId)
    {
        var result = await applicationService.SubmitApplicationAsync(
            opportunityId, User.GetId(), User.FindFirstValue("FullName"));

        return result.IsSuccess ? NoContent() : result.ToProblem();
    }

    
    
    
    [HttpGet("{id:int}/volunteer-record")]
    [Authorize(Roles = Roles.Charity)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Charity)]
    [ProducesResponseType(typeof(ApplicationVolunteerRecordResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetApplicationVolunteerRecord(int id)
    {
        var result = await applicationService.GetApplicationVolunteerRecordAsync(id, User.GetId());

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    [HttpPost("{id:int}/approval")]
    [Authorize(Roles = Roles.Charity)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Charity)]
    [InvalidateCache(CacheResource.Statistics)]
    public async Task<IActionResult> ApproveApplication(int id)
    {
        var result = await applicationService.ApproveApplicationAsync(id, User.GetId());

        return result.IsSuccess ? NoContent() : result.ToProblem();
    }

    
    
    
    [HttpPost("{id:int}/rejection")]
    [Authorize(Roles = Roles.Charity)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Charity)]
    [InvalidateCache(CacheResource.Statistics)]
    public async Task<IActionResult> RejectApplication(int id)
    {
        var result = await applicationService.RejectApplicationAsync(id, User.GetId());

        return result.IsSuccess ? NoContent() : result.ToProblem();
    }

    
    
    
    [HttpPut("{id:int}/rejection")]
    [Authorize(Roles = Roles.Charity)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Charity)]
    public async Task<IActionResult> SetRejectionReason(int id, [FromBody] RejectionReasonRequest rejectionReason)
    {
        var result = await applicationService.SetRejectionReasonAsync(id, rejectionReason);

        return result.IsSuccess ? NoContent() : result.ToProblem();
    }

    
    
    
    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roles.Volunteer)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    [InvalidateCache(CacheResource.Statistics)]
    public async Task<IActionResult> CancelApplication(int id)
    {
        var result = await applicationService.CancelApplicationAsync(
            id, User.GetId(), User.FindFirstValue("FullName"));

        return result.IsSuccess ? NoContent() : result.ToProblem();
    }

    [HttpPost("{id:int}/rating")]
    [Authorize(Roles = Roles.Charity)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Charity)]
    public async Task<IActionResult> RateVolunteer(int id, [FromBody] RateVolunteerRequest request)
    {
        var result = await applicationService.RateVolunteerAsync(id, request);

        return result.IsSuccess ? NoContent() : result.ToProblem();
    }
}
