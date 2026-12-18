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
    public async Task<ActionResult<object>> GetProfile()
        => HandleResult(await profileService.GetProfileAsync(User.GetEmail()));

    /// <summary>
    /// Updates the volunteer's profile.
    /// </summary>
    [HttpPut("volunteer")]
    [Authorize]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    public async Task<ActionResult<VolunteerProfileResponse>> UpdateVolunteerProfileRequest([FromForm] UpdateVolunteerProfileRequest profileInfo)
        => HandleResult(await profileService.UpdateVolunteerProfileAsync(profileInfo, User.GetEmail()));

    /// <summary>
    /// Updates the charity's profile.
    /// </summary>
    [HttpPut("charity")]
    [Authorize]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Charity)]
    public async Task<ActionResult<CharityProfileResponse>> UpdateCharityProfileRequest([FromForm] UpdateCharityProfileRequest profileInfo)
        => HandleResult(await profileService.UpdateCharityProfileAsync(profileInfo, User.GetEmail()));

    /// <summary>
    /// Updates the user's profile picture.
    /// </summary>
    [HttpPut("picture")]
    [Authorize]
    public async Task<IActionResult> UpdateProfilePicture([FromForm] UpdateProfilePictureRequest profilePicture)
        => HandleResult(await profileService.UpdateProfilePictureAsync(profilePicture, User.GetEmail()));

    /// <summary>
    /// Deletes the authenticated user's profile.
    /// </summary>
    [HttpDelete]
    [Authorize]
    public async Task<IActionResult> DeleteProfile()
        => HandleResult(await profileService.DeleteProfileAsync(User.GetEmail()));
}
