
namespace API.Controllers;

[ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
public class CharitiesController(ICharityService charityService) : BaseApiController
{
    
    
    
    
    [HttpPost("verification")]
    [Authorize(Roles = Roles.Charity)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Charity)]
    public async Task<IActionResult> SubmitVerification(
        [FromForm] SubmitCharityVerificationRequest request)
    {
        var result = await charityService.SubmitVerificationAsync(
            new ImageUpload(request.Document.OpenReadStream(), request.Document.FileName,
                request.Document.ContentType, request.Document.Length),
            User.GetId());

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    
    
    
    [HttpGet("verification")]
    [Authorize(Roles = Roles.Charity)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Charity)]
    public async Task<IActionResult> GetVerification()
    {
        var result = await charityService.GetVerificationAsync(User.GetId());

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    
    
    
    
    
    
    
    [HttpGet]
    public async Task<ActionResult<PaginatedList<CharityResponse>>> GetCharities([FromQuery] PagedRequest specParams)
        => Ok(await charityService.GetCharitiesAsync(specParams));

    
    
    
    
    
    
    
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(CharityResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetCharity(string id)
    {
        var result = await charityService.GetCharityAsync(id);

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    
    
    
    [HttpPost("join/{id}")]
    [Authorize(Roles = Roles.Volunteer)]
    public async Task<IActionResult> JoinAsPermanentMember(string id)
    {
        var result = await charityService.JoinAsPermanentMemberAsync(
            id, User.GetId(), User.FindFirstValue("FullName"));

        return result.IsSuccess ? NoContent() : result.ToProblem();
    }

    
    
    
    [HttpDelete("leave/{id}")]
    [Authorize(Roles = Roles.Volunteer)]
    public async Task<IActionResult> LeaveCharity(string id)
    {
        var result = await charityService.LeaveCharityAsync(id, User.GetId());

        return result.IsSuccess ? NoContent() : result.ToProblem();
    }

    
    
    
    
    
    
    [HttpGet("my-charities")]
    [Authorize(Roles = Roles.Volunteer)]
    public async Task<ActionResult<List<CharityResponse>>> GetMyPermanentCharities()
    {
        var result = await charityService.GetMyPermanentCharitiesAsync(User.GetId());

        if (result.IsFailure)
            return result.ToProblem();

        return result.Value!.Any() ? Ok(result.Value) : NoContent();
    }

    
    
    
    
    
    [HttpGet("statistics")]
    [ProducesResponseType(typeof(SystemStatisticsResponse), StatusCodes.Status200OK)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    public async Task<ActionResult<SystemStatisticsResponse>> GetStatistics()
        => Ok(await charityService.GetStatisticsAsync());

    
    
    
    
    
    
    [HttpGet("volunteer-counts")]
    [ProducesResponseType(typeof(List<CharityVolunteerCountResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    public async Task<ActionResult<List<CharityVolunteerCountResponse>>> GetCharitiesWithVolunteerCount()
    {
        var charities = await charityService.GetCharitiesWithVolunteerCountAsync();

        return charities.Any() ? Ok(charities) : NoContent();
    }

    [HttpPost("volunteers/{volunteerId}/identity-verification")]
    [Authorize(Roles = Roles.Charity)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Charity)]
    [ProducesResponseType(typeof(VolunteerIdentityResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> VerifyVolunteerIdentity(string volunteerId,
        VerifyVolunteerIdentityRequest request)
    {
        var result = await charityService.VerifyVolunteerIdentityAsync(volunteerId, User.GetId(), request.NationalId);

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
}
