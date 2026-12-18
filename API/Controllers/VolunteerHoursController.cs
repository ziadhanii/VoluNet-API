using API.Abstractions;
using Core.DTOs.Volunteer;

namespace API.Controllers;

/// <summary>
/// Manages volunteer hours and retrieves information about top volunteers and specific volunteer data.
/// </summary>
[ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
public class VolunteerHoursController(IVolunteerHoursService volunteerHoursService)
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
        var result = await volunteerHoursService.GetHonorBoardAsync(topCount);

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    /// <summary>
    /// Retrieves the volunteer hours for a specific user by their ID.
    /// </summary>
    /// <param name="userId">The ID of the volunteer.</param>
    /// <returns>Details of the specified volunteer's hours.</returns>
    [HttpGet("{userId}")]
    public async Task<IActionResult> GetVolunteerHoursByUserId(string userId)
    {
        var result = await volunteerHoursService.GetVolunteerHoursByUserIdAsync(userId);

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    /// <summary>
    /// Retrieves the authenticated volunteer's own hours.
    /// </summary>
    /// <returns>Details of the authenticated volunteer's hours.</returns>
    [HttpGet("my-hours")]
    [Authorize(Roles = Roles.Volunteer)]
    public async Task<IActionResult> GetMyVolunteerHours()
    {
        var result = await volunteerHoursService.GetMyVolunteerHoursAsync(User.GetId());

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }
}
