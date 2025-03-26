using Core.Entities.Auth;

namespace API.Controllers;

public class ProfileController(
    IAuthService authService,
    UserManager<Volunteer> volunteerManager,
    UserManager<Charity> charityManager,
    UserManager<Account> accountManager,
    IPictureService pictureService,
    IMapper mapper)
    : BaseApiController
{
    /// <summary>
    /// Retrieves the current user's profile.
    /// </summary>
    [Authorize]
    [HttpGet]
    public async Task<IActionResult> GetProfile()
    {
        var userEmail = User.GetEmail();

        if (string.IsNullOrEmpty(userEmail))
            return Unauthorized(new ApiResponse(401, "You need to log in to access this information."));

        var user = await accountManager.FindByEmailAsync(userEmail);

        if (user == null)
            return NotFound(new ApiResponse(404, "User not found"));

        switch (user)
        {
            case Charity charity:
            {
                var userInfo = mapper.Map<CharityProfileToReturnDto>(charity);
                return Ok(userInfo);
            }
            case Volunteer volunteer:
            {
                var userInfo = mapper.Map<VolunteerProfileToReturnDto>(volunteer);
                return Ok(userInfo);
            }
            default:
                return BadRequest(new ApiResponse(400, "User is not of a recognized type."));
        }
    }

    /// <summary>
    /// Updates the volunteer's profile.
    /// </summary>
    [HttpPut("volunteer")]
    [Authorize]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]

    public async Task<IActionResult> UpdateVolunteerProfile([FromForm] UpdateVolunteerProfile profileInfo)
    {
        var volunteerEmail = User.GetEmail();

        if (string.IsNullOrEmpty(volunteerEmail))
            return Unauthorized(new ApiResponse(401, "You need to log in to access this information."));

        var volunteer = await volunteerManager.FindByEmailAsync(volunteerEmail);

        if (volunteer == null)
            return NotFound(new ApiResponse(404, "User not found."));

        mapper.Map(profileInfo, volunteer);

        if (profileInfo.PictureImage != null)
        {
            var pictureName = await pictureService.SavePicture(profileInfo.PictureImage);
            volunteer.PictureUrl = pictureName;
        }

        var result = await volunteerManager.UpdateAsync(volunteer);
        if (!result.Succeeded)
            return BadRequest(new ApiResponse(400, "An error occurred while updating the profile."));

        var updatedVolunteerInfo = mapper.Map<VolunteerProfileToReturnDto>(volunteer);
        return Ok(updatedVolunteerInfo);
    }

    /// <summary>
    /// Updates the charity's profile.
    /// </summary>
    [HttpPut("charity")]
    [Authorize]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Charity)]

    public async Task<IActionResult> UpdateCharityProfile([FromForm] UpdateCharityProfile profileInfo)
    {
        var charityEmail = User.GetEmail();

        if (string.IsNullOrEmpty(charityEmail))
            return Unauthorized(new ApiResponse(401, "You need to log in to access this information."));

        var charity = await charityManager.FindByEmailAsync(charityEmail);

        if (charity == null)
            return NotFound(new ApiResponse(404, "User not found."));

        mapper.Map(profileInfo, charity);

        if (profileInfo.PictureImage != null)
        {
            var picturePath = await pictureService.SavePicture(profileInfo.PictureImage);
            charity.PictureUrl = picturePath;
        }

        var result = await charityManager.UpdateAsync(charity);
        if (!result.Succeeded)
            return BadRequest(new ApiResponse(400, "An error occurred while updating the profile."));

        var updatedCharityInfo = mapper.Map<CharityProfileToReturnDto>(charity);
        return Ok(updatedCharityInfo);
    }

    /// <summary>
    /// Updates the user's profile picture.
    /// </summary>
    /// <param name="profilePicture">An object containing the new profile picture file.</param>
    /// <returns>
    /// Returns a success response if the profile picture is updated, 
    /// a message if no changes were made, or an error response in case of failure.
    /// </returns>
    [HttpPut("picture")]
    [Authorize]
    public async Task<IActionResult> UpdateProfilePicture([FromForm] UpdateProfilePictureDto profilePicture)
    {
        var userEmail = User.GetEmail();

        if (string.IsNullOrEmpty(userEmail))
            return Unauthorized(new ApiResponse(401, "You need to log in to access this information."));

        var user = await accountManager.FindByEmailAsync(userEmail);
        if (user == null)
            return NotFound(new ApiResponse(404, "User not found."));

        try
        {
            var isUpdated = false;
            if (profilePicture?.Picture != null)
            {
                var picturePath = await pictureService.SavePicture(profilePicture.Picture);

                if (user.PictureUrl != picturePath)
                {
                    user.PictureUrl = picturePath;
                    isUpdated = true;
                }
            }

            if (!isUpdated)
                return Ok(new ApiResponse(200, "No changes were made to your profile"));

            var updateResult = await accountManager.UpdateAsync(user);
            if (!updateResult.Succeeded)
                return BadRequest(new ApiResponse(400, "An error occurred while updating the profile."));

            return Ok(new ApiResponse(200, "Profile updated successfully"));
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
            return StatusCode(500, new ApiResponse(500, "An unexpected error occurred. Please try again later."));
        }
    }

    /// <summary>
    /// Deletes the authenticated user's profile.
    /// </summary>
    [HttpDelete]
    [Authorize]
    public async Task<IActionResult> DeleteProfile()
    {
        var accountEmail = User.GetEmail();
        if (string.IsNullOrEmpty(accountEmail))
            return Unauthorized(new ApiResponse(401, "You need to log in to access this information"));

        var result = await authService.DeleteAccount(accountEmail);
        if (!result)
            return BadRequest(new ApiResponse(400, "An error occurred while deleting the account"));

        return Ok(new ApiResponse(200, "Account deleted successfully"));
    }
}