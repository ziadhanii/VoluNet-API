using API.Abstractions;
using Core.DTOs.Profile;

namespace API.Controllers;

public class ProfileController(IProfileService profileService) : BaseApiController
{
    /// <summary>
    /// Retrieves the current user's profile.
    /// </summary>
    [Authorize]
    [HttpGet]
    public async Task<IActionResult> GetProfile()
    {
        var result = await profileService.GetProfileAsync(User.GetEmail());

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    /// <summary>
    /// Updates the volunteer's profile.
    /// </summary>
    [HttpPut("volunteer")]
    [Authorize]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    public async Task<IActionResult> UpdateVolunteerProfileRequest([FromForm] UpdateVolunteerProfileRequest profileInfo)
    {
        var result = await profileService.UpdateVolunteerProfileAsync(profileInfo, User.GetEmail());

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    /// <summary>
    /// Updates the charity's profile.
    /// </summary>
    [HttpPut("charity")]
    [Authorize]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Charity)]
    public async Task<IActionResult> UpdateCharityProfileRequest([FromForm] UpdateCharityProfileRequest profileInfo)
    {
        var result = await profileService.UpdateCharityProfileAsync(profileInfo, User.GetEmail());

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    /// <summary>
    /// Updates the user's profile picture.
    /// </summary>
    [HttpPut("picture")]
    [Authorize]
    public async Task<IActionResult> UpdateProfilePicture([FromForm] UpdateProfilePictureRequest profilePicture)
    {
        var result = await profileService.UpdateProfilePictureAsync(profilePicture, User.GetEmail());

        return result.IsSuccess ? NoContent() : result.ToProblem();
    }

    /// <summary>
    /// Deletes the authenticated user's profile.
    /// </summary>
    [HttpDelete]
    [Authorize]
    public async Task<IActionResult> DeleteProfile()
    {
        var result = await profileService.DeleteProfileAsync(User.GetEmail());

        return result.IsSuccess ? NoContent() : result.ToProblem();
    }
}
