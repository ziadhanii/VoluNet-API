
namespace API.Controllers;

public class OpportunitiesController(IOpportunityService opportunityService)
    : BaseApiController
{
    
    
    
    [HttpGet]
    [Authorize(Roles = $"{Roles.Volunteer},{Roles.Charity}")]
    public async Task<IActionResult> GetOpportunities(
        [FromQuery] OpportunitySpecificationParams specificationParams)
    {
        var result = await opportunityService.GetOpportunitiesAsync(specificationParams, User.GetEmail());

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    
    
    

    
    
    
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetOpportunity(int id)
    {
        var result = await opportunityService.GetOpportunityAsync(id);

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    
    
    

    
    
    

    
    
    
    [Authorize(Roles = Roles.Volunteer)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    [HttpGet("charity-names")]
    public async Task<IActionResult> GetCharityNames()
    {
        var result = await opportunityService.GetCharityNamesAsync();

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    
    
    

    
    
    
    [HttpPost]
    [Authorize(Roles = Roles.Charity)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Charity)]
    [ProducesResponseType(typeof(OpportunityResponse), StatusCodes.Status201Created)]
    [InvalidateCache(CacheResource.Statistics)]
    public async Task<IActionResult> CreateOpportunity([FromForm] CreateOpportunityForm request)
    {
        var result = await opportunityService.CreateOpportunityAsync(request.ToRequest(), User.GetId());

        return result.IsSuccess ? CreatedAtAction(nameof(GetOpportunity), new { id = result.Value.Id }, result.Value)
            : result.ToProblem();
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = Roles.Charity)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Charity)]
    [InvalidateCache(CacheResource.Statistics)]
    public async Task<IActionResult> UpdateOpportunity(int id,
        [FromForm] UpdateOpportunityForm updateOpportunityForm)
    {
        var result = await opportunityService.UpdateOpportunityAsync(id, updateOpportunityForm.ToRequest(), User.GetId());

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    
    
    
    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roles.Charity)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Charity)]
    [InvalidateCache(CacheResource.Statistics)]
    public async Task<IActionResult> DeleteOpportunity(int id)
    {
        var result = await opportunityService.DeleteOpportunityAsync(id, User.GetId());

        return result.IsSuccess ? NoContent() : result.ToProblem();
    }

    [HttpPost("{id:int}/reports")]
    [Authorize(Roles = Roles.Volunteer)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    public async Task<IActionResult> ReportOpportunity(int id, ReportOpportunityRequest request)
    {
        var result = await opportunityService.ReportAsync(id, User.GetId(), request);

        return result.IsSuccess ? NoContent() : result.ToProblem();
    }

    [HttpPost("{id:int}/saves")]
    [Authorize(Roles = Roles.Volunteer)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    public async Task<IActionResult> SaveOpportunity(int id)
    {
        var result = await opportunityService.SaveAsync(id, User.GetId());

        return result.IsSuccess ? NoContent() : result.ToProblem();
    }

    [HttpDelete("{id:int}/saves")]
    [Authorize(Roles = Roles.Volunteer)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    public async Task<IActionResult> UnsaveOpportunity(int id)
    {
        var result = await opportunityService.UnsaveAsync(id, User.GetId());

        return result.IsSuccess ? NoContent() : result.ToProblem();
    }
}
