using API.Helpers.Cache;
using API.Helpers.Pagination;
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
    /// <param name="specParams">
    /// The filtering and pagination parameters for the request, such as page index, page size, and filters.
    /// </param>
    /// <returns>
    /// A paginated list of volunteer opportunities.
    /// - Returns 200 OK with the list of opportunities if successful.
    /// - Returns 400 Bad Request if the user is not authenticated or the account type is unsupported.
    /// - Returns 404 Not Found if the user does not exist.
    /// </returns>
    /// <remarks>
    /// This endpoint is accessible only to users with the "Volunteer" or "Charity" roles.
    /// </remarks>
    /// <response code="200">Successfully retrieves a paginated list of opportunities.</response>
    /// <response code="400">The user is not authenticated or their account type is unsupported.</response>
    /// <response code="404">The user was not found in the system.</response>
    [HttpGet]
    [Authorize(Roles = $"{Roles.Volunteer},{Roles.Charity}")]
    [ProducesResponseType(typeof(Pagination<OpportunityToReturnDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Pagination<OpportunityToReturnDto>>> GetOpportunities(
        [FromQuery] OpportunitySpecParams specParams)

    {
        var userEmail = User.FindFirstValue("Email");

        if (string.IsNullOrWhiteSpace(userEmail))
            return BadRequest(new ApiResponse(400,
                "We couldn't verify your email. Please make sure you're logged in and try again."));

        var user = await accountManager.FindByEmailAsync(userEmail);

        if (user == null)
            return NotFound(new ApiResponse(404,
                "User not found. Please check your email or sign up for an account."));

        var spec = user switch
        {
            Charity charity => new OpportunityWithCharitySpecifications(specParams, charityId: charity.Id),
            Volunteer volunteer => new OpportunityWithCharitySpecifications(specParams, volunteerId: volunteer.Id),
            _ => null
        };

        if (spec == null)
            return BadRequest(new ApiResponse(400, "Your account type is not supported for this feature."));

        var opportunities = await unitOfWork.Repository<Opportunity>().GetAllWithSpecAsync(spec);
        var count = await unitOfWork.Repository<Opportunity>().GetCountWithSpecAsync(spec);

        if (opportunities == null || !opportunities.Any())

            return Ok(new Pagination<OpportunityToReturnDto>(specParams.PageIndex, specParams.PageSize, 0,
                new List<OpportunityToReturnDto>()));

        var data = mapper.Map<IReadOnlyList<OpportunityToReturnDto>>(opportunities);

        return Ok(new Pagination<OpportunityToReturnDto>(specParams.PageIndex, specParams.PageSize, count, data));
    }

    /// <summary>
    /// Retrieves a complete list of volunteer opportunities based on the user's account type without pagination.
    /// </summary>
    /// <returns>
    /// A complete list of volunteer opportunities.
    /// - Returns 200 OK with the list of opportunities if successful.
    /// - Returns 400 Bad Request if the user is not authenticated or the account type is unsupported.
    /// - Returns 404 Not Found if the user does not exist.
    /// </returns>
    /// <remarks>
    /// This endpoint is accessible only to users with the "Volunteer" or "Charity" roles.
    /// </remarks>
    /// <response code="200">Successfully retrieves a complete list of opportunities.</response>
    /// <response code="400">The user is not authenticated or their account type is unsupported.</response>
    /// <response code="404">The user was not found in the system.</response>
    [HttpGet("all")]
    [Authorize(Roles = $"{Roles.Volunteer},{Roles.Charity}")]
    [ProducesResponseType(typeof(IReadOnlyList<OpportunityToReturnDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<OpportunityToReturnDto>>> GetAllOpportunities()
    {
        var userEmail = User.FindFirstValue("Email");

        if (string.IsNullOrWhiteSpace(userEmail))
            return BadRequest(new ApiResponse(400,
                "We couldn't verify your email. Please make sure you're logged in and try again."));

        var user = await accountManager.FindByEmailAsync(userEmail);

        if (user == null)
            return NotFound(new ApiResponse(404,
                "User not found. Please check your email or sign up for an account."));

        // Create a spec with default parameters that will be ignored for pagination
        var defaultSpecParams = new OpportunitySpecParams { PageIndex = 1, PageSize = int.MaxValue };
        OpportunityWithCharitySpecifications spec;

        if (user is Charity charity)
        {
            spec = new OpportunityWithCharitySpecifications(defaultSpecParams, charityId: charity.Id);
        }
        else if (user is Volunteer volunteer)
        {
            spec = new OpportunityWithCharitySpecifications(defaultSpecParams, volunteerId: volunteer.Id);
        }
        else
        {
            return BadRequest(new ApiResponse(400, "Your account type is not supported for this feature."));
        }

        var opportunities = await unitOfWork.Repository<Opportunity>().GetAllWithSpecAsync(spec);

        if (opportunities == null || !opportunities.Any())
            return Ok(new List<OpportunityToReturnDto>());

        var data = mapper.Map<IReadOnlyList<OpportunityToReturnDto>>(opportunities);

        return Ok(data);
    }

    /// <summary>
    /// Retrieves a specific volunteer opportunity by its ID.
    /// </summary>
    ///
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(OpportunityToReturnDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<OpportunityToReturnDto>> GetOpportunity(int id)
    {
        var spec = new OpportunityWithCharitySpecifications(id);

        var opportunity = await unitOfWork.Repository<Opportunity>().GetEntityByIdWithSpecAsync(spec);

        if (opportunity == null)
            return NotFound(new ApiResponse(404, "Opportunity not found"));

        return Ok(mapper.Map<OpportunityToReturnDto>(opportunity));
    }

    /// <summary>
    /// Retrieves a paginated list of opportunities filtered by charity name.
    /// </summary>
    /// <remarks>
    /// This endpoint allows clients to fetch all opportunities associated with a specific charity by providing the charity's name.
    /// Optionally, clients can specify pagination parameters to control the result set size and page index.
    /// </remarks>
    [Authorize(Roles = Roles.Volunteer)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    [HttpGet("by-charityName")]
    [ProducesResponseType(typeof(Pagination<OpportunityToReturnDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Pagination<OpportunityToReturnDto>>> GetOpportunitiesByCharityName(
        [FromQuery] OpportunitiesByCharityName? charityNameDto,
        [FromQuery] OpportunitySpecParams specParams)
    {
        var volunteerId = User.GetId();

        if (string.IsNullOrEmpty(volunteerId))
            return BadRequest(new ApiResponse(400, "Invalid user token."));


        if (string.IsNullOrWhiteSpace(charityNameDto?.CharityName))
            return BadRequest(new ApiResponse(400, "Charity name is required."));

        var spec = new OpportunityWithCharitySpecifications(specParams, volunteerId: volunteerId,
            charityName: charityNameDto.CharityName);

        var opportunities = await unitOfWork.Repository<Opportunity>().GetAllWithSpecAsync(spec);

        if (!opportunities.Any())
            return NotFound(new ApiResponse(404,
                $"No opportunities found for the charity: {charityNameDto.CharityName}."));
        var count = await unitOfWork.Repository<Opportunity>().GetCountWithSpecAsync(spec);
        var data = mapper.Map<IReadOnlyList<OpportunityToReturnDto>>(opportunities);
        return Ok(new Pagination<OpportunityToReturnDto>(specParams.PageIndex, specParams.PageSize, count, data));
    }

    /// <summary>
    /// Retrieves a paginated list of opportunities for a specific charity. This endpoint allows a volunteer to view opportunities associated with a particular charity, with filtering options provided through query parameters.
    /// </summary>
    /// <param name="charityId">The unique identifier for the charity whose opportunities are being requested.</param>
    /// <param name="specParams">Query parameters used for pagination and filtering of opportunities, such as PageIndex and PageSize.</param>
    /// <returns>
    /// A paginated list of opportunities for the specified charity.
    /// <para>Returns 200 OK with the list of opportunities, or 400 if the request is invalid, or 404 if no opportunities are found for the charity.</para>
    /// </returns>
    /// <response code="200">Returns a paginated list of opportunities.</response>
    /// <response code="400">If the volunteer token is invalid or charityId is missing/invalid.</response>
    /// <response code="404">If no opportunities are found for the specified charity.</response>
    [Authorize(Roles = Roles.Volunteer)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    [HttpGet("{charityId}")]
    [ProducesResponseType(typeof(Pagination<OpportunityToReturnDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Pagination<OpportunityToReturnDto>>> GetOpportunitiesByCharityId(string charityId,
        [FromQuery] OpportunitySpecParams specParams)
    {
        var volunteerId = User.GetId();
        if (string.IsNullOrEmpty(volunteerId))
            return BadRequest(new ApiResponse(400, "Invalid user token."));


        if (string.IsNullOrWhiteSpace(charityId))
            return BadRequest(new ApiResponse(400, "charity Id is required."));

        var spec = new OpportunityWithCharitySpecifications(specParams, volunteerId: volunteerId, charityId: charityId);

        var opportunities = await unitOfWork.Repository<Opportunity>().GetAllWithSpecAsync(spec);

        if (!opportunities.Any())
            return NotFound(new ApiResponse(404,
                $"No opportunities found for the charity: {charityId}."));
        var count = await unitOfWork.Repository<Opportunity>().GetCountWithSpecAsync(spec);
        var data = mapper.Map<IReadOnlyList<OpportunityToReturnDto>>(opportunities);
        return Ok(new Pagination<OpportunityToReturnDto>(specParams.PageIndex, specParams.PageSize, count, data));
    }


    /// <summary>
    /// Retrieves all charity names.
    /// </summary>
    [Authorize(Roles = Roles.Volunteer)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    [HttpGet("charities-names")]
    [ProducesResponseType(typeof(IReadOnlyList<string>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<string>>> GetCharitiesNames()
    {
        var charities = await unitOfWork.Repository<Charity>().GetAllAsync();
        var charityNames = charities.Select(c => c.FullName).Distinct().ToList();
        return Ok(charityNames);
    }


    /// <summary>
    /// Retrieves all available category types.
    /// </summary>
    /// <returns>A list of category types with their names and values.</returns>
    [HttpGet("category")]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Charity)]
    public IActionResult GetCategory()
    {
        var categories = Enum.GetValues(typeof(CategoryTypeEnum))
            .Cast<CategoryTypeEnum>()
            .Select(ct => new { Id = (int)ct, Name = ct.ToString() })
            .ToList();

        if (categories.Count == 0)
            return NotFound(new ApiResponse(404, "No category found"));

        return Ok(categories);
    }


    /// <summary>
    /// Creates a new volunteer opportunity for a charity.
    /// </summary>
    [HttpPost]
    [Authorize(Roles = Roles.Charity)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Charity)]
    [ProducesResponseType(typeof(OpportunityToReturnDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<OpportunityToReturnDto>> CreateOpportunity(
        [FromForm] CreateOpportunityDto createOpportunityDto)
    {
        try
        {
            var userId = User.GetId();
            var charity = await unitOfWork.Repository<Charity>().GetByIdAsync(userId);

            if (charity == null)
                return NotFound(new ApiResponse(404, "Charity not found"));

            if (createOpportunityDto.MaxVolunteers <= 0)
                return BadRequest(new ApiResponse(400, "MaxVolunteers must be greater than zero."));

            if (createOpportunityDto.TotalHours <= 0)
                return BadRequest(new ApiResponse(400, "TotalHours must be greater than zero."));

            var opportunity = mapper.Map<Opportunity>(createOpportunityDto);
            opportunity.CharityId = charity.Id;
            opportunity.Charity = charity;

            if (createOpportunityDto.OpportunityPicture != null)
                opportunity.PictureUrl = await pictureService.SavePicture(createOpportunityDto.OpportunityPicture);

            await unitOfWork.Repository<Opportunity>().AddAsync(opportunity);
            await unitOfWork.CompleteAsync();

            return CreatedAtAction(nameof(GetOpportunity), new { id = opportunity.Id },
                mapper.Map<OpportunityToReturnDto>(opportunity));
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ApiResponse(500, $"Error saving the opportunity: {ex.Message}"));
        }
    }

    /// <summary>
    /// Updates an existing volunteer opportunity.
    /// </summary>
    /// <summary>
    /// Updates an existing volunteer opportunity.
    /// </summary>
    [HttpPut("{id:int}")]
    [Authorize(Roles = Roles.Charity)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Charity)]
    [ProducesResponseType(typeof(OpportunityToReturnDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<OpportunityToReturnDto>> UpdateOpportunity(int id,
        [FromForm] UpdateOpportunityDto updateOpportunityDto)
    {
        try
        {
            var opportunity = await unitOfWork.Repository<Opportunity>().GetByIdAsync(id);
            if (opportunity == null)
                return NotFound(new ApiResponse(404, "Opportunity not found"));

            var userId = User.GetId();
            var charity = await unitOfWork.Repository<Charity>().GetByIdAsync(userId);

            if (charity == null)
                return NotFound(new ApiResponse(404, "Charity not found"));

            if (opportunity.CharityId != userId)
                return Unauthorized(new ApiResponse(401, "You are not authorized to update this opportunity"));

            if (updateOpportunityDto.MaxVolunteers <= 0)
                return BadRequest(new ApiResponse(400, "MaxVolunteers must be greater than zero."));

            if (updateOpportunityDto.TotalHours <= 0)
                return BadRequest(new ApiResponse(400, "TotalHours must be greater than zero."));

            mapper.Map(updateOpportunityDto, opportunity);

            if (updateOpportunityDto.OpportunityPicture != null)
                opportunity.PictureUrl =
                    await pictureService.UpdatePictureAsync(updateOpportunityDto.OpportunityPicture,
                        opportunity.PictureUrl);


            opportunity.CharityId = charity.Id;
            opportunity.Charity = charity;

            unitOfWork.Repository<Opportunity>().Update(opportunity);
            await unitOfWork.CompleteAsync();

            return Ok(mapper.Map<OpportunityToReturnDto>(opportunity));
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ApiResponse(500, $"Error updating the opportunity: {ex.Message}"));
        }
    }

    /// <summary>
    /// Deletes an existing volunteer opportunity.
    /// </summary>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roles.Charity)]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Charity)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult> DeleteOpportunity(int id)
    {
        try
        {
            var opportunity = await unitOfWork.Repository<Opportunity>().GetByIdAsync(id);
            if (opportunity == null)
                return NotFound(new ApiResponse(404, "Opportunity not found"));

            var userId = User.GetId();
            if (opportunity.CharityId != userId)
                return Unauthorized(new ApiResponse(401, "You are not authorized to delete this opportunity"));

            if (!string.IsNullOrEmpty(opportunity.PictureUrl))
            {
                var isDeleted = await pictureService.DeletePictureAsync(opportunity.PictureUrl);
                if (!isDeleted)
                {
                    return StatusCode(500, new ApiResponse(500, "Failed to delete the associated picture"));
                }
            }

            unitOfWork.Repository<Opportunity>().Delete(opportunity);
            await unitOfWork.CompleteAsync();
            return NoContent();
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ApiResponse(500, $"Error deleting the opportunity: {ex.Message}"));
        }
    }
}