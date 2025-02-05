namespace API.Controllers;

[ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
/// <summary>
/// Manages volunteer hours and retrieves information about top volunteers and specific volunteer data.
/// </summary>
public class VolunteerHoursController(IUnitOfWork unitOfWork, IMapper mapper)
    : BaseApiController
{
    /// <summary>
    /// Retrieves the honor board of top volunteers ranked by their volunteer hours.
    /// </summary>
    /// <param name="topCount">The number of top volunteers to retrieve (default is 10).</param>
    /// <returns>A list of top volunteers with their details.</returns>
    [HttpGet("honor-board")]
    public async Task<IActionResult> GetHonorBoard(int topCount = 10)
    {
        if (topCount <= 0)
            return BadRequest(new ApiResponse(400, "Top count must be a positive number."));

        var spec = new TopVolunteersSpecification(topCount);
        var topVolunteers = await unitOfWork.Repository<Volunteer>().GetAllWithSpecAsync(spec);

        if (topVolunteers == null || topVolunteers.Count == 0)
            return NotFound(new ApiResponse(404, "No top volunteers found."));

        var topVolunteersDto = mapper.Map<List<VolunteerHoursDto>>(topVolunteers);
        return Ok(topVolunteersDto);
    }

    /// <summary>
    /// Retrieves the volunteer hours for a specific user by their ID.
    /// </summary>
    /// <param name="userId">The ID of the volunteer.</param>
    /// <returns>Details of the specified volunteer's hours.</returns>
    [HttpGet("{userId}")]
    public async Task<IActionResult> GetVolunteerHoursByUserId(string userId)
    {
        if (string.IsNullOrEmpty(userId))
            return BadRequest(new ApiResponse(400, "User ID must be provided."));

        var volunteer = await unitOfWork.Repository<Volunteer>().GetByIdAsync(userId);
        if (volunteer == null)
            return NotFound(new ApiResponse(404, $"Volunteer with ID {userId} not found."));

        var volunteerDto = mapper.Map<VolunteerHoursDto>(volunteer);
        return Ok(volunteerDto);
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
            return Unauthorized(new ApiResponse(401, "User not authorized."));

        var volunteer = await unitOfWork.Repository<Volunteer>().GetByIdAsync(userId);
        if (volunteer == null)
            return NotFound(new ApiResponse(404, "Volunteer not found."));

        var volunteerDto = mapper.Map<VolunteerHoursDto>(volunteer);
        return Ok(volunteerDto);
    }



}