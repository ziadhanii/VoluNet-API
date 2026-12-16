using API.Abstractions;
using Core.Abstractions;
using Core.Abstractions.Errors;
using Core.Entities.Auth;

namespace API.Controllers;

/// <summary>
/// Controller for managing volunteer opportunities.
/// Provides CRUD operations for creating, updating, deleting, and retrieving opportunities.
/// </summary>
public class OpportunitiesController(
    IMapper mapper,
    IUnitOfWork unitOfWork,
    IPictureService pictureService,
    UserManager<Account> accountManager)
    : BaseApiController
{
    /// <summary>
    /// Retrieves a paginated list of volunteer opportunities based on the user's account type and the provided filter parameters.
    /// </summary>
    [HttpGet]
    [Authorize(Roles = $"{Roles.Volunteer},{Roles.Charity}")]
    public async Task<ActionResult<PaginatedList<OpportunityResponse>>> GetOpportunities(
        [FromQuery] OpportunitySpecParams specParams)
    {
        var specResult = await GetOpportunitySpecForCurrentUserAsync(specParams);
        if (specResult.IsFailure)
            return specResult.ToProblem();

        var spec = specResult.Value!;
        var opportunities = await unitOfWork.Repository<Opportunity>().GetAllWithSpecAsync(spec);
        var count = await unitOfWork.Repository<Opportunity>().GetCountWithSpecAsync(spec);

        var data = mapper.Map<List<OpportunityResponse>>(opportunities);
        return Ok(new PaginatedList<OpportunityResponse>(data, specParams.PageIndex, count, specParams.PageSize));
    }

    /// <summary>
    /// Retrieves a complete list of volunteer opportunities based on the user's account type without pagination.
    /// </summary>
    [HttpGet("all")]
    [Authorize(Roles = $"{Roles.Volunteer},{Roles.Charity}")]
    public async Task<ActionResult<IReadOnlyList<OpportunityResponse>>> GetAllOpportunities()
    {
        var defaultSpecParams = new OpportunitySpecParams { PageIndex = 1, PageSize = int.MaxValue };
        var specResult = await GetOpportunitySpecForCurrentUserAsync(defaultSpecParams);
        if (specResult.IsFailure)
            return specResult.ToProblem();

        var opportunities = await unitOfWork.Repository<Opportunity>().GetAllWithSpecAsync(specResult.Value!);
        if (!opportunities.Any())
            return Ok(new List<OpportunityResponse>());

        var data = mapper.Map<IReadOnlyList<OpportunityResponse>>(opportunities);
        return Ok(data);
    }

    /// <summary>
    /// Retrieves a specific volunteer opportunity by its ID.
    /// </summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<OpportunityResponse>> GetOpportunity(int id)
    {
        var spec = new OpportunityWithCharitySpecifications(id);
        var opportunity = await unitOfWork.Repository<Opportunity>().GetEntityByIdWithSpecAsync(spec);

        if (opportunity == null)
            return Result.Failure<OpportunityResponse>(OpportunityErrors.NotFound).ToProblem();

        return Ok(mapper.Map<OpportunityResponse>(opportunity));
    }

    /// <summary>
    /// Retrieves a paginated list of opportunities filtered by charity name.
    /// </summary>
    [Authorize(Roles = Roles.Volunteer)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    [HttpGet("by-charityName")]
    public async Task<ActionResult<PaginatedList<OpportunityResponse>>> GetOpportunitiesByCharityName(
        [FromQuery] OpportunitiesByCharityNameRequest? charityNameDto,
        [FromQuery] OpportunitySpecParams specParams)
    {
        var volunteerId = User.GetId();
        if (string.IsNullOrEmpty(volunteerId))
            return Result.Failure<PaginatedList<OpportunityResponse>>(AuthErrors.Unauthorized).ToProblem();

        if (string.IsNullOrWhiteSpace(charityNameDto?.CharityName))
            return Result.Failure<PaginatedList<OpportunityResponse>>(OpportunityErrors.CharityNameRequired).ToProblem();

        var spec = new OpportunityWithCharitySpecifications(specParams, volunteerId: volunteerId,
            charityName: charityNameDto.CharityName);

        var opportunities = await unitOfWork.Repository<Opportunity>().GetAllWithSpecAsync(spec);
        if (!opportunities.Any())
            return Result.Failure<PaginatedList<OpportunityResponse>>(OpportunityErrors.NotFound).ToProblem();

        var count = await unitOfWork.Repository<Opportunity>().GetCountWithSpecAsync(spec);
        var data = mapper.Map<List<OpportunityResponse>>(opportunities);
        return Ok(new PaginatedList<OpportunityResponse>(data, specParams.PageIndex, count, specParams.PageSize));
    }

    /// <summary>
    /// Retrieves a paginated list of opportunities for a specific charity.
    /// </summary>
    [Authorize(Roles = Roles.Volunteer)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    [HttpGet("{charityId}")]
    public async Task<ActionResult<PaginatedList<OpportunityResponse>>> GetOpportunitiesByCharityId(string charityId,
        [FromQuery] OpportunitySpecParams specParams)
    {
        var volunteerId = User.GetId();
        if (string.IsNullOrEmpty(volunteerId))
            return Result.Failure<PaginatedList<OpportunityResponse>>(AuthErrors.Unauthorized).ToProblem();

        if (string.IsNullOrWhiteSpace(charityId))
            return Result.Failure<PaginatedList<OpportunityResponse>>(CharityErrors.InvalidId).ToProblem();

        var spec = new OpportunityWithCharitySpecifications(specParams, volunteerId: volunteerId, charityId: charityId);

        var opportunities = await unitOfWork.Repository<Opportunity>().GetAllWithSpecAsync(spec);
        if (!opportunities.Any())
            return Result.Failure<PaginatedList<OpportunityResponse>>(OpportunityErrors.NotFound).ToProblem();

        var count = await unitOfWork.Repository<Opportunity>().GetCountWithSpecAsync(spec);
        var data = mapper.Map<List<OpportunityResponse>>(opportunities);
        return Ok(new PaginatedList<OpportunityResponse>(data, specParams.PageIndex, count, specParams.PageSize));
    }

    /// <summary>
    /// Retrieves all charity names.
    /// </summary>
    [Authorize(Roles = Roles.Volunteer)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    [HttpGet("charities-names")]
    public async Task<ActionResult<IReadOnlyList<string>>> GetCharitiesNames()
    {
        var charities = await unitOfWork.Repository<Charity>().GetAllAsync();
        var charityNames = charities.Select(c => c.FullName).Distinct().ToList();
        return Ok(charityNames);
    }

    /// <summary>
    /// Retrieves all available category types.
    /// </summary>
    [HttpGet("category")]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Charity)]
    public IActionResult GetCategory()
    {
        var categories = Enum.GetValues(typeof(CategoryTypeEnum))
            .Cast<CategoryTypeEnum>()
            .Select(ct => new { Id = (int)ct, Name = ct.ToString() })
            .ToList();

        if (categories.Count == 0)
            return Result.Failure(OpportunityErrors.NoCategoryFound).ToProblem();

        return Ok(categories);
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
        var userId = User.GetId();
        if (string.IsNullOrEmpty(userId))
            return Result.Failure<OpportunityResponse>(AuthErrors.Unauthorized).ToProblem();

        var charity = await unitOfWork.Repository<Charity>().GetByIdAsync(userId);
        if (charity == null)
            return Result.Failure<OpportunityResponse>(CharityErrors.NotFound).ToProblem();

        if (createOpportunityDto.MaxVolunteers <= 0)
            return Result.Failure<OpportunityResponse>(OpportunityErrors.InvalidMaxVolunteers).ToProblem();

        if (createOpportunityDto.TotalHours <= 0)
            return Result.Failure<OpportunityResponse>(OpportunityErrors.InvalidTotalHours).ToProblem();

        var opportunity = mapper.Map<Opportunity>(createOpportunityDto);
        opportunity.CharityId = charity.Id;
        opportunity.Charity = charity;

        if (createOpportunityDto.OpportunityPicture != null)
            opportunity.PictureUrl = await pictureService.SavePicture(createOpportunityDto.OpportunityPicture);

        await unitOfWork.Repository<Opportunity>().AddAsync(opportunity);
        await unitOfWork.CompleteAsync();

        return CreatedAtAction(nameof(GetOpportunity), new { id = opportunity.Id },
            mapper.Map<OpportunityResponse>(opportunity));
    }

    /// <summary>
    /// Updates an existing volunteer opportunity.
    /// </summary>
    [HttpPut("{id:int}")]
    [Authorize(Roles = Roles.Charity)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Charity)]
    public async Task<ActionResult<OpportunityResponse>> UpdateOpportunity(int id,
        [FromForm] UpdateOpportunityRequest updateOpportunityDto)
    {
        var opportunity = await unitOfWork.Repository<Opportunity>().GetByIdAsync(id);
        if (opportunity == null)
            return Result.Failure<OpportunityResponse>(OpportunityErrors.NotFound).ToProblem();

        var userId = User.GetId();
        if (string.IsNullOrEmpty(userId))
            return Result.Failure<OpportunityResponse>(AuthErrors.Unauthorized).ToProblem();

        var charity = await unitOfWork.Repository<Charity>().GetByIdAsync(userId);
        if (charity == null)
            return Result.Failure<OpportunityResponse>(CharityErrors.NotFound).ToProblem();

        if (opportunity.CharityId != userId)
            return Result.Failure<OpportunityResponse>(OpportunityErrors.UnauthorizedAction).ToProblem();

        if (updateOpportunityDto.MaxVolunteers <= 0)
            return Result.Failure<OpportunityResponse>(OpportunityErrors.InvalidMaxVolunteers).ToProblem();

        if (updateOpportunityDto.TotalHours <= 0)
            return Result.Failure<OpportunityResponse>(OpportunityErrors.InvalidTotalHours).ToProblem();

        mapper.Map(updateOpportunityDto, opportunity);

        if (updateOpportunityDto.OpportunityPicture != null)
            opportunity.PictureUrl =
                await pictureService.UpdatePictureAsync(updateOpportunityDto.OpportunityPicture,
                    opportunity.PictureUrl);

        opportunity.CharityId = charity.Id;
        opportunity.Charity = charity;

        unitOfWork.Repository<Opportunity>().Update(opportunity);
        await unitOfWork.CompleteAsync();

        return Ok(mapper.Map<OpportunityResponse>(opportunity));
    }

    /// <summary>
    /// Deletes an existing volunteer opportunity.
    /// </summary>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roles.Charity)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Charity)]
    public async Task<ActionResult> DeleteOpportunity(int id)
    {
        var opportunity = await unitOfWork.Repository<Opportunity>().GetByIdAsync(id);
        if (opportunity == null)
            return Result.Failure(OpportunityErrors.NotFound).ToProblem();

        var userId = User.GetId();
        if (opportunity.CharityId != userId)
            return Result.Failure(OpportunityErrors.UnauthorizedAction).ToProblem();

        if (!string.IsNullOrEmpty(opportunity.PictureUrl))
        {
            var isDeleted = await pictureService.DeletePictureAsync(opportunity.PictureUrl);
            if (!isDeleted)
                return Result.Failure(OpportunityErrors.DeletePictureFailed).ToProblem();
        }

        unitOfWork.Repository<Opportunity>().Delete(opportunity);
        await unitOfWork.CompleteAsync();
        return NoContent();
    }

    private async Task<Result<OpportunityWithCharitySpecifications>> GetOpportunitySpecForCurrentUserAsync(
        OpportunitySpecParams specParams)
    {
        var userEmail = User.GetEmail() ?? User.FindFirstValue("Email");
        if (string.IsNullOrWhiteSpace(userEmail))
            return Result.Failure<OpportunityWithCharitySpecifications>(AuthErrors.Unauthorized);

        var user = await accountManager.FindByEmailAsync(userEmail);
        if (user == null)
            return Result.Failure<OpportunityWithCharitySpecifications>(AuthErrors.UserNotFound);

        return user switch
        {
            Charity charity => Result.Success(new OpportunityWithCharitySpecifications(specParams, charityId: charity.Id)),
            Volunteer volunteer => Result.Success(new OpportunityWithCharitySpecifications(specParams, volunteerId: volunteer.Id)),
            _ => Result.Failure<OpportunityWithCharitySpecifications>(OpportunityErrors.UnsupportedAccountType)
        };
    }
}
