using API.Abstractions;
using Core.DTOs.Charity;
using Core.Abstractions;
using Core.Abstractions.Errors;

namespace API.Controllers;

/// <summary>
/// Controller that manages charity-related operations such as retrieving charity details and managing charity data.
/// </summary>
[ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
public class CharitiesController(IUnitOfWork unitOfWork, IMapper mapper, INotificationService notificationService)
    : BaseApiController
{
    /// <summary>
    /// Retrieves a list of charities with pagination support.
    /// </summary>
    /// <param name="specParams">The parameters for pagination such as page index and page size.</param>
    /// <returns>A <see cref="PaginatedList{CharityResponse}"/> containing the paged list of charities and total count.</returns>
    /// <response code="200">Returns a paged list of charity data.</response>
    /// <response code="204">If no charity data is found.</response>
    [HttpGet]
    public async Task<ActionResult<PaginatedList<CharityResponse>>> GetCharities([FromQuery] SpecParams specParams)
    {
        var spec = new CharitySpecification(specParams);

        var charities = await unitOfWork.Repository<Charity>().GetAllWithSpecAsync(spec);
        var totalCount = await unitOfWork.Repository<Charity>().GetCountWithSpecAsync(spec);

        var data = mapper.Map<List<CharityResponse>>(charities);

        return Ok(new PaginatedList<CharityResponse>(data, specParams.PageIndex, totalCount, specParams.PageSize));
    }

    /// <summary>
    /// Retrieves a specific charity by its ID.
    /// </summary>
    /// <param name="id">The ID of the charity to retrieve.</param>
    /// <returns>A <see cref="CharityResponse"/> representing the charity.</returns>
    /// <response code="200">Returns the charity information.</response>
    /// <response code="404">If the charity with the given ID is not found.</response>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(CharityResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CharityResponse>> GetCharity(string id)
    {
        var charity = await unitOfWork.Repository<Charity>().GetByIdAsync(id);

        if (charity is null)
            return Result.Failure<CharityResponse>(CharityErrors.NotFound).ToProblem();

        var charityDto = mapper.Map<CharityResponse>(charity);

        return HandleResult(Result.Success(charityDto));
    }

    /// <summary>
    /// Allows a volunteer to join a charity as a permanent member.
    /// </summary>
    [HttpPost("join/{id}")]
    [Authorize(Roles = Roles.Volunteer)]
    public async Task<ActionResult> JoinAsPermanentMember(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
            return Result.Failure(CharityErrors.InvalidId).ToProblem();

        var volunteerId = User.GetId();
        if (string.IsNullOrWhiteSpace(volunteerId))
            return Result.Failure(AuthErrors.Unauthorized).ToProblem();

        var charity = await unitOfWork.Repository<Charity>().GetByIdAsync(id);
        if (charity is null)
            return Result.Failure(CharityErrors.NotFound).ToProblem();

        var existingMembership = await unitOfWork.Repository<VolunteerInCharity>()
            .GetFirstOrDefaultAsync(vc => vc.VolunteerId == volunteerId && vc.CharityId == id);

        if (existingMembership != null)
            return Result.Failure(CharityErrors.AlreadyMember).ToProblem();

        var newMembership = new VolunteerInCharity
        {
            VolunteerId = volunteerId,
            CharityId = id,
            JoinedAt = DateTime.UtcNow
        };

        await unitOfWork.Repository<VolunteerInCharity>().AddAsync(newMembership);
        await unitOfWork.CompleteAsync();

        var fullName = User.FindFirstValue("FullName");
        var notification = new Notification
        {
            SenderId = volunteerId,
            ReceiverId = charity.Id,
            Message = $"{fullName} has joined your charity '{charity.FullName}'.",
            IsRead = false,
            CreatedAt = DateTime.UtcNow
        };

        await notificationService.AddNotificationAsync(notification);

        return HandleResult(Result.Success());
    }

    /// <summary>
    /// Allows a volunteer to leave a charity they are currently a member of.
    /// </summary>
    [HttpDelete("leave/{id}")]
    [Authorize(Roles = Roles.Volunteer)]
    public async Task<ActionResult> LeaveCharity(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
            return Result.Failure(CharityErrors.InvalidId).ToProblem();

        var volunteerId = User.GetId();
        if (string.IsNullOrWhiteSpace(volunteerId))
            return Result.Failure(AuthErrors.Unauthorized).ToProblem();

        var charity = await unitOfWork.Repository<Charity>().GetByIdAsync(id);
        if (charity is null)
            return Result.Failure(CharityErrors.NotFound).ToProblem();

        var membership = await unitOfWork.Repository<VolunteerInCharity>()
            .GetFirstOrDefaultAsync(vc => vc.VolunteerId == volunteerId && vc.CharityId == id);

        if (membership is null)
            return Result.Failure(CharityErrors.NotMember).ToProblem();

        unitOfWork.Repository<VolunteerInCharity>().Delete(membership);
        await unitOfWork.CompleteAsync();

        var notification = new Notification
        {
            SenderId = volunteerId,
            ReceiverId = charity.Id,
            Message = $"The volunteer {volunteerId} has left the charity: {charity.FullName}.",
            IsRead = false,
            CreatedAt = DateTime.UtcNow
        };

        await notificationService.AddNotificationAsync(notification);

        return HandleResult(Result.Success());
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
        var volunteerId = User.GetId();
        if (string.IsNullOrWhiteSpace(volunteerId))
            return Result.Failure<List<CharityResponse>>(AuthErrors.Unauthorized).ToProblem();

        var spec = new CharitiesByVolunteerSpecification(volunteerId);
        var charities = await unitOfWork.Repository<Charity>().GetAllWithSpecAsync(spec);

        if (charities == null || !charities.Any())
            return NoContent();

        var data = mapper.Map<List<CharityResponse>>(charities);

        return Ok(data);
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
    {
        var charitiesCount = await unitOfWork.Repository<Charity>().GetCountAsync();
        var volunteersCount = await unitOfWork.Repository<Volunteer>().GetCountAsync();
        var opportunitiesCount = await unitOfWork.Repository<Opportunity>().GetCountAsync();

        return Ok(new SystemStatisticsResponse(charitiesCount, volunteersCount, opportunitiesCount));
    }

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
        var charities = await unitOfWork.Repository<Charity>().GetAllAsync();

        if (charities == null || !charities.Any())
            return NoContent();

        var result = new List<CharityVolunteerCountResponse>();

        foreach (var charity in charities)
        {
            var spec = new VolunteersByCharitySpecification(charity.Id);
            var volunteerCount = await unitOfWork.Repository<VolunteerInCharity>().GetCountWithSpecAsync(spec);

            result.Add(new CharityVolunteerCountResponse(charity.Id, charity.FullName, volunteerCount));
        }

        return Ok(result);
    }
}