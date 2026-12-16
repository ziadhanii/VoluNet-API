using API.Abstractions;
using Core.Abstractions;
using Core.Abstractions.Errors;

namespace API.Controllers;

/// <summary>
/// Manages volunteer hours and retrieves information about top volunteers and specific volunteer data.
/// </summary>
[ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
public class VolunteerHoursController(IUnitOfWork unitOfWork, IMapper mapper)
    : BaseApiController
{
    /// <summary>
    /// Retrieves the honor board of top volunteers ranked by their volunteer hours.
    /// </summary>
    /// <param name="topCount">The number of top volunteers to retrieve (default is 10).</param>
    /// <returns>A list of top volunteers with their details.</returns>
    [HttpGet("honor-board")]
    public async Task<ActionResult<List<VolunteerHoursResponse>>> GetHonorBoard(int topCount = 10)
    {
        if (topCount <= 0)
            return Result.Failure(VolunteerHoursErrors.InvalidTopCount).ToProblem();

        var spec = new TopVolunteersSpecification(topCount);
        var topVolunteers = await unitOfWork.Repository<Volunteer>().GetAllWithSpecAsync(spec);

        if (topVolunteers == null || topVolunteers.Count == 0)
            return Result.Failure(VolunteerHoursErrors.NotFound).ToProblem();

        var topVolunteersDto = mapper.Map<List<VolunteerHoursResponse>>(topVolunteers);
        return HandleResult(Result.Success(topVolunteersDto));
    }

    /// <summary>
    /// Retrieves the volunteer hours for a specific user by their ID.
    /// </summary>
    /// <param name="userId">The ID of the volunteer.</param>
    /// <returns>Details of the specified volunteer's hours.</returns>
    [HttpGet("{userId}")]
    public async Task<ActionResult<VolunteerHoursResponse>> GetVolunteerHoursByUserId(string userId)
    {
        if (string.IsNullOrEmpty(userId))
            return Result.Failure(VolunteerHoursErrors.InvalidUserId).ToProblem();

        var volunteer = await unitOfWork.Repository<Volunteer>().GetByIdAsync(userId);
        if (volunteer == null)
            return Result.Failure(VolunteerErrors.NotFound).ToProblem();

        var volunteerDto = mapper.Map<VolunteerHoursResponse>(volunteer);
        return HandleResult(Result.Success(volunteerDto));
    }

    /// <summary>
    /// Retrieves the authenticated volunteer's own hours.
    /// </summary>
    /// <returns>Details of the authenticated volunteer's hours.</returns>
    [HttpGet("my-hours")]
    [Authorize(Roles = Roles.Volunteer)]
    public async Task<IActionResult> GetMyVolunteerHours()
    {
        var userId = User.GetId();
        if (string.IsNullOrEmpty(userId))
            return Result.Failure(AuthErrors.Unauthorized).ToProblem();

        var volunteer = await unitOfWork.Repository<Volunteer>().GetByIdAsync(userId);
        if (volunteer == null)
            return Result.Failure(VolunteerErrors.NotFound).ToProblem();

        var volunteerDto = mapper.Map<VolunteerHoursResponse>(volunteer);
        return Ok(volunteerDto);
    }



}