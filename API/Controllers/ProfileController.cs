
namespace API.Controllers;

public class ProfileController(IProfileService profileService) : BaseApiController
{
    
    
    
    [Authorize]
    [HttpGet]
    public async Task<IActionResult> GetProfile()
    {
        var result = await profileService.GetProfileAsync(User.GetEmail());

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    
    
    
    [HttpPut("volunteer")]
    [Authorize]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    public async Task<IActionResult> UpdateVolunteerProfile([FromForm] UpdateVolunteerProfileForm profileInfo)
    {
        var result = await profileService.UpdateVolunteerProfileAsync(profileInfo.ToRequest(), User.GetEmail());

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    
    
    
    [HttpPut("charity")]
    [Authorize]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Charity)]
    public async Task<IActionResult> UpdateCharityProfile([FromForm] UpdateCharityProfileForm profileInfo)
    {
        var result = await profileService.UpdateCharityProfileAsync(profileInfo.ToRequest(), User.GetEmail());

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    
    
    
    [HttpPut("picture")]
    [Authorize]
    public async Task<IActionResult> UpdateProfilePicture([FromForm] UpdateProfilePictureForm profilePicture)
    {
        var result = await profileService.UpdateProfilePictureAsync(profilePicture.ToRequest(), User.GetEmail());

        return result.IsSuccess ? NoContent() : result.ToProblem();
    }

    
    
    
    [HttpDelete]
    [Authorize]
    public async Task<IActionResult> DeleteProfile()
    {
        var result = await profileService.DeleteProfileAsync(User.GetEmail());

        return result.IsSuccess ? NoContent() : result.ToProblem();
    }

    [Authorize]
    [HttpPut("email")]
    public async Task<IActionResult> ChangeEmail(ChangeEmailRequest request)
    {
        var result = await profileService.ChangeEmailAsync(request, User.GetEmail());

        return result.IsSuccess ? NoContent() : result.ToProblem();
    }

    [Authorize]
    [HttpGet("notification-preferences")]
    public async Task<IActionResult> GetNotificationPreferences()
    {
        var result = await profileService.GetNotificationPreferencesAsync(User.GetId());

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    [Authorize]
    [HttpPut("notification-preferences")]
    public async Task<IActionResult> UpdateNotificationPreferences(UpdateNotificationPreferencesRequest request)
    {
        var result = await profileService.UpdateNotificationPreferencesAsync(request, User.GetId());

        return result.IsSuccess ? NoContent() : result.ToProblem();
    }
}
