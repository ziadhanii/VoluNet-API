using Core.Common;
using API.Abstractions;
using Core.DTOs.Charity;

namespace API.Controllers;

/// <summary>
/// Controller that manages charity-related operations such as retrieving charity details and managing charity data.
/// </summary>
[ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
public class CharitiesController(ICharityService charityService) : BaseApiController
{
    /// <summary>
    /// Submits the document that proves the charity is registered. Until an
    /// administrator approves it, the charity cannot publish opportunities.
    /// </summary>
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

    /// <summary>
    /// Where this charity stands with verification.
    /// </summary>
    [HttpGet("verification")]
    [Authorize(Roles = Roles.Charity)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Charity)]
    public async Task<IActionResult> GetVerification()
    {
        var result = await charityService.GetVerificationAsync(User.GetId());

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    /// <summary>
    /// Retrieves a list of charities with pagination support.
    /// </summary>
    /// <param name="specParams">The parameters for pagination such as page index and page size.</param>
    /// <returns>A <see cref="PaginatedList{CharityResponse}"/> containing the paged list of charities and total count.</returns>
    /// <response code="200">Returns a paged list of charity data.</response>
    /// <response code="204">If no charity data is found.</response>
    [HttpGet]
    public async Task<ActionResult<PaginatedList<CharityResponse>>> GetCharities([FromQuery] PagedRequest specParams)
        => Ok(await charityService.GetCharitiesAsync(specParams));

    /// <summary>
    /// Retrieves a specific charity by its ID.
    /// </summary>
    /// <param name="id">The ID of the charity to retrieve.</param>
    /// <returns>A <see cref="CharityResponse"/> representing the charity.</returns>
    /// <response code="200">Returns the charity information.</response>
    /// <response code="404">If the charity with the given ID is not found.</response>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(CharityResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetCharity(string id)
    {
        var result = await charityService.GetCharityAsync(id);

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    /// <summary>
    /// Allows a volunteer to join a charity as a permanent member.
    /// </summary>
    [HttpPost("join/{id}")]
    [Authorize(Roles = Roles.Volunteer)]
    public async Task<IActionResult> JoinAsPermanentMember(string id)
    {
        var result = await charityService.JoinAsPermanentMemberAsync(
            id, User.GetId(), User.FindFirstValue("FullName"));

        return result.IsSuccess ? NoContent() : result.ToProblem();
    }

    /// <summary>
    /// Allows a volunteer to leave a charity they are currently a member of.
    /// </summary>
    [HttpDelete("leave/{id}")]
    [Authorize(Roles = Roles.Volunteer)]
    public async Task<IActionResult> LeaveCharity(string id)
    {
        var result = await charityService.LeaveCharityAsync(id, User.GetId());

        return result.IsSuccess ? NoContent() : result.ToProblem();
    }

    /// <summary>
    /// Retrieves a list of charities where the authenticated volunteer is a permanent member.
    /// </summary>
    /// <returns>A list of charities the volunteer is a member of.</returns>
    /// <response code="200">Returns a list of charities.</response>
    /// <response code="204">If the volunteer is not a member of any charity.</response>
    [HttpGet("my-charities")]
    [Authorize(Roles = Roles.Volunteer)]
    public async Task<ActionResult<List<CharityResponse>>> GetMyPermanentCharities()
    {
        var result = await charityService.GetMyPermanentCharitiesAsync(User.GetId());

        if (result.IsFailure)
            return result.ToProblem();

        return result.Value!.Any() ? Ok(result.Value) : NoContent();
    }

    /// <summary>
    /// Retrieves statistics about the number of charities, volunteers, and volunteer opportunities in the system.
    /// </summary>
    /// <returns>Statistics about the system.</returns>
    /// <response code="200">Returns statistics data.</response>
    [HttpGet("statistics")]
    [ProducesResponseType(typeof(SystemStatisticsResponse), StatusCodes.Status200OK)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    public async Task<ActionResult<SystemStatisticsResponse>> GetStatistics()
        => Ok(await charityService.GetStatisticsAsync());

    /// <summary>
    /// Retrieves a list of all charities with the count of volunteers for each charity.
    /// </summary>
    /// <returns>A list of charity names with their respective volunteer counts.</returns>
    /// <response code="200">Returns the list of charities with volunteer counts.</response>
    /// <response code="204">If no charities exist in the system.</response>
    [HttpGet("volunteer-counts")]
    [ProducesResponseType(typeof(List<CharityVolunteerCountResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    public async Task<ActionResult<List<CharityVolunteerCountResponse>>> GetCharitiesWithVolunteerCount()
    {
        var charities = await charityService.GetCharitiesWithVolunteerCountAsync();

        return charities.Any() ? Ok(charities) : NoContent();
    }
}
