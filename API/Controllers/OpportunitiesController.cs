using API.Abstractions;
using Core.DTOs.Opportunity;
using Core.Errors;
using Core.DTOs.Opportunity;
using Core.Specifications;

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
    public async Task<IActionResult> GetOpportunities(
        [FromQuery] OpportunitySpecParams specParams)
    {
        var result = await opportunityService.GetOpportunitiesAsync(specParams, User.GetEmail());

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    /// <summary>
    /// Retrieves a complete list of volunteer opportunities based on the user's account type without pagination.
    /// </summary>
    [HttpGet("all")]
    [Authorize(Roles = $"{Roles.Volunteer},{Roles.Charity}")]
    public async Task<IActionResult> GetAllOpportunities()
    {
        var result = await opportunityService.GetAllOpportunitiesAsync(User.GetEmail());

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    /// <summary>
    /// Retrieves a specific volunteer opportunity by its ID.
    /// </summary>
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetOpportunity(int id)
    {
        var result = await opportunityService.GetOpportunityAsync(id);

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    /// <summary>
    /// Retrieves a paginated list of opportunities filtered by charity name.
    /// </summary>
    [Authorize(Roles = Roles.Volunteer)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    [HttpGet("by-charityName")]
    public async Task<IActionResult> GetOpportunitiesByCharityName(
        [FromQuery] OpportunitySpecParams specParams)
    {
        var result = await opportunityService.GetOpportunitiesByCharityNameAsync(specParams, User.GetId());

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    /// <summary>
    /// Retrieves a paginated list of opportunities for a specific charity.
    /// </summary>
    [Authorize(Roles = Roles.Volunteer)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    [HttpGet("{charityId}")]
    public async Task<IActionResult> GetOpportunitiesByCharityId(string charityId,
        [FromQuery] OpportunitySpecParams specParams)
    {
        var result = await opportunityService.GetOpportunitiesByCharityIdAsync(
            charityId, specParams, User.GetId());

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    /// <summary>
    /// Retrieves all charity names.
    /// </summary>
    [Authorize(Roles = Roles.Volunteer)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    [HttpGet("charities-names")]
    public async Task<IActionResult> GetCharitiesNames()
        => Ok(await opportunityService.GetCharityNamesAsync());

    /// <summary>
    /// Retrieves all available category types.
    /// </summary>
    [HttpGet("category")]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Charity)]
    public IActionResult GetCategory() => Ok(enumService.GetCategories());

    /// <summary>
    /// Creates a new volunteer opportunity for a charity.
    /// </summary>
    [HttpPost]
    [Authorize(Roles = Roles.Charity)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Charity)]
    public async Task<IActionResult> CreateOpportunity(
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
    public async Task<IActionResult> UpdateOpportunity(int id,
        [FromForm] UpdateOpportunityRequest updateOpportunityDto)
    {
        var result = await opportunityService.UpdateOpportunityAsync(id, updateOpportunityDto, User.GetId());

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    /// <summary>
    /// Deletes an existing volunteer opportunity.
    /// </summary>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roles.Charity)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Charity)]
    public async Task<IActionResult> DeleteOpportunity(int id)
    {
        var result = await opportunityService.DeleteOpportunityAsync(id, User.GetId());

        return result.IsSuccess ? NoContent() : result.ToProblem();
    }
}
