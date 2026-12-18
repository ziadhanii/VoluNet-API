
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
    public async Task<IActionResult> UpdateVolunteerProfileRequest([FromForm] UpdateVolunteerProfileRequest profileInfo)
    {
        var result = await profileService.UpdateVolunteerProfileAsync(profileInfo, User.GetEmail());

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    
    
    
    [HttpPut("charity")]
    [Authorize]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Charity)]
    public async Task<IActionResult> UpdateCharityProfileRequest([FromForm] UpdateCharityProfileRequest profileInfo)
    {
        var result = await profileService.UpdateCharityProfileAsync(profileInfo, User.GetEmail());

        return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
    }

    
    
    
    [HttpPut("picture")]
    [Authorize]
    public async Task<IActionResult> UpdateProfilePicture([FromForm] UpdateProfilePictureRequest profilePicture)
    {
        var result = await profileService.UpdateProfilePictureAsync(profilePicture, User.GetEmail());

        return result.IsSuccess ? NoContent() : result.ToProblem();
    }

    
    
    
    [HttpDelete]
    [Authorize]
    public async Task<IActionResult> DeleteProfile()
    {
        var result = await profileService.DeleteProfileAsync(User.GetEmail());

        return result.IsSuccess ? NoContent() : result.ToProblem();
    }

    [HttpPut("email")]
    public async Task<IActionResult> ChangeEmail(ChangeEmailRequest request)
    {
        var result = await profileService.ChangeEmailAsync(request, User.GetEmail());

        return result.IsSuccess ? NoContent() : result.ToProblem();
    }
}
