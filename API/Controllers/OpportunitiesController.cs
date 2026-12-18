using API.Abstractions;
using Core.DTOs.Opportunity;
using Core.Errors;
using Core.Specifications.OpportunitySpecifications;

namespace API.Controllers;

/// <summary>
/// Controller for managing volunteer opportunities.
/// Provides CRUD operations for creating, updating, deleting, and retrieving opportunities.
/// </summary>
public class OpportunitiesController(IOpportunityService opportunityService, IEnumService enumService)
    : BaseApiController
{
    /// <summary>
    /// Retrieves a paginated list of volunteer opportunities based on the user's account type and the provided filter parameters.
    /// </summary>
    [HttpGet]
    [Authorize(Roles = $"{Roles.Volunteer},{Roles.Charity}")]
    public async Task<ActionResult<PaginatedList<OpportunityResponse>>> GetOpportunities(
        [FromQuery] OpportunitySpecParams specParams)
        => HandleResult(await opportunityService.GetOpportunitiesAsync(specParams, User.GetEmail()));

    /// <summary>
    /// Retrieves a complete list of volunteer opportunities based on the user's account type without pagination.
    /// </summary>
    [HttpGet("all")]
    [Authorize(Roles = $"{Roles.Volunteer},{Roles.Charity}")]
    public async Task<ActionResult<IReadOnlyList<OpportunityResponse>>> GetAllOpportunities()
        => HandleResult(await opportunityService.GetAllOpportunitiesAsync(User.GetEmail()));

    /// <summary>
    /// Retrieves a specific volunteer opportunity by its ID.
    /// </summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<OpportunityResponse>> GetOpportunity(int id)
        => HandleResult(await opportunityService.GetOpportunityAsync(id));

    /// <summary>
    /// Retrieves a paginated list of opportunities filtered by charity name.
    /// </summary>
    [Authorize(Roles = Roles.Volunteer)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    [HttpGet("by-charityName")]
    public async Task<ActionResult<PaginatedList<OpportunityResponse>>> GetOpportunitiesByCharityName(
        [FromQuery] OpportunitiesByCharityNameRequest? charityNameDto,
        [FromQuery] OpportunitySpecParams specParams)
        => HandleResult(await opportunityService.GetOpportunitiesByCharityNameAsync(
            charityNameDto, specParams, User.GetId()));

    /// <summary>
    /// Retrieves a paginated list of opportunities for a specific charity.
    /// </summary>
    [Authorize(Roles = Roles.Volunteer)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    [HttpGet("{charityId}")]
    public async Task<ActionResult<PaginatedList<OpportunityResponse>>> GetOpportunitiesByCharityId(string charityId,
        [FromQuery] OpportunitySpecParams specParams)
        => HandleResult(await opportunityService.GetOpportunitiesByCharityIdAsync(
            charityId, specParams, User.GetId()));

    /// <summary>
    /// Retrieves all charity names.
    /// </summary>
    [Authorize(Roles = Roles.Volunteer)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    [HttpGet("charities-names")]
    public async Task<ActionResult<IReadOnlyList<string>>> GetCharitiesNames()
        => Ok(await opportunityService.GetCharityNamesAsync());

    /// <summary>
    /// Retrieves all available category types.
    /// </summary>
    [HttpGet("category")]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Charity)]
    public IActionResult GetCategory()
    {
        var categories = enumService.GetCategories();

        return categories.Count == 0
            ? Result.Failure(OpportunityErrors.NoCategoryFound).ToProblem()
            : Ok(categories);
    }

    /// <summary>
    /// Creates a new volunteer opportunity for a charity.
    /// </summary>
    [HttpPost]
    [Authorize(Roles = Roles.Charity)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Charity)]
    public async Task<ActionResult<OpportunityResponse>> CreateOpportunity(
        [FromForm] CreateOpportunityRequest createOpportunityDto)
    {
        var result = await opportunityService.CreateOpportunityAsync(createOpportunityDto, User.GetId());

        if (result.IsFailure)
            return result.ToProblem();

        return CreatedAtAction(nameof(GetOpportunity), new { id = result.Value!.Id }, result.Value);
    }

    /// <summary>
    /// Updates an existing volunteer opportunity.
    /// </summary>
    [HttpPut("{id:int}")]
    [Authorize(Roles = Roles.Charity)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Charity)]
    public async Task<ActionResult<OpportunityResponse>> UpdateOpportunity(int id,
        [FromForm] UpdateOpportunityRequest updateOpportunityDto)
        => HandleResult(await opportunityService.UpdateOpportunityAsync(id, updateOpportunityDto, User.GetId()));

    /// <summary>
    /// Deletes an existing volunteer opportunity.
    /// </summary>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roles.Charity)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Charity)]
    public async Task<ActionResult> DeleteOpportunity(int id)
    {
        var result = await opportunityService.DeleteOpportunityAsync(id, User.GetId());

        return result.IsSuccess ? NoContent() : result.ToProblem();
    }
}
