using API.Abstractions;
using Core.Abstractions;
using Core.Abstractions.Errors;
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
            return Result.Failure(AuthErrors.Unauthorized).ToProblem();

        var user = await accountManager.FindByEmailAsync(userEmail);
        if (user == null)
            return Result.Failure(AuthErrors.UserNotFound).ToProblem();

        return user switch
        {
            Charity charity => Ok(mapper.Map<CharityProfileResponse>(charity)),
            Volunteer volunteer => Ok(mapper.Map<VolunteerProfileResponse>(volunteer)),
            _ => Result.Failure(ProfileErrors.UnrecognizedUserType).ToProblem()
        };
    }

    /// <summary>
    /// Updates the volunteer's profile.
    /// </summary>
    [HttpPut("volunteer")]
    [Authorize]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Volunteer)]
    public async Task<IActionResult> UpdateVolunteerProfileRequest([FromForm] UpdateVolunteerProfileRequest profileInfo)
    {
        var volunteerEmail = User.GetEmail();
        if (string.IsNullOrEmpty(volunteerEmail))
            return Result.Failure(AuthErrors.Unauthorized).ToProblem();

        var volunteer = await volunteerManager.FindByEmailAsync(volunteerEmail);
        if (volunteer == null)
            return Result.Failure(VolunteerErrors.NotFound).ToProblem();

        mapper.Map(profileInfo, volunteer);

        if (profileInfo.PictureImage != null)
        {
            var pictureName = await pictureService.SavePicture(profileInfo.PictureImage);
            volunteer.PictureUrl = pictureName;
        }

        var result = await volunteerManager.UpdateAsync(volunteer);
        if (!result.Succeeded)
            return Result.Failure(ProfileErrors.UpdateFailed).ToProblem();

        var updatedVolunteerInfo = mapper.Map<VolunteerProfileResponse>(volunteer);
        return Ok(updatedVolunteerInfo);
    }

    /// <summary>
    /// Updates the charity's profile.
    /// </summary>
    [HttpPut("charity")]
    [Authorize]
    [ApiExplorerSettings(GroupName = SwaggerDocsConstant.Charity)]
    public async Task<IActionResult> UpdateCharityProfileRequest([FromForm] UpdateCharityProfileRequest profileInfo)
    {
        var charityEmail = User.GetEmail();
        if (string.IsNullOrEmpty(charityEmail))
            return Result.Failure(AuthErrors.Unauthorized).ToProblem();

        var charity = await charityManager.FindByEmailAsync(charityEmail);
        if (charity == null)
            return Result.Failure(CharityErrors.NotFound).ToProblem();

        mapper.Map(profileInfo, charity);

        if (profileInfo.PictureImage != null)
        {
            var picturePath = await pictureService.SavePicture(profileInfo.PictureImage);
            charity.PictureUrl = picturePath;
        }

        var result = await charityManager.UpdateAsync(charity);
        if (!result.Succeeded)
            return Result.Failure(ProfileErrors.UpdateFailed).ToProblem();

        var updatedCharityInfo = mapper.Map<CharityProfileResponse>(charity);
        return Ok(updatedCharityInfo);
    }

    /// <summary>
    /// Updates the user's profile picture.
    /// </summary>
    [HttpPut("picture")]
    [Authorize]
    public async Task<IActionResult> UpdateProfilePicture([FromForm] UpdateProfilePictureRequest profilePicture)
    {
        var userEmail = User.GetEmail();
        if (string.IsNullOrEmpty(userEmail))
            return Result.Failure(AuthErrors.Unauthorized).ToProblem();

        var user = await accountManager.FindByEmailAsync(userEmail);
        if (user == null)
            return Result.Failure(AuthErrors.UserNotFound).ToProblem();

        var isUpdated = false;
        if (profilePicture.Picture != null)
        {
            var picturePath = await pictureService.SavePicture(profilePicture.Picture);

            if (user.PictureUrl != picturePath)
            {
                user.PictureUrl = picturePath;
                isUpdated = true;
            }
        }

        if (!isUpdated)
            return HandleResult(Result.Success());

        var updateResult = await accountManager.UpdateAsync(user);
        return updateResult.Succeeded
            ? HandleResult(Result.Success())
            : Result.Failure(ProfileErrors.UpdateFailed).ToProblem();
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
            return Result.Failure(AuthErrors.Unauthorized).ToProblem();

        var result = await authService.DeleteAccount(accountEmail);
        return result
            ? HandleResult(Result.Success())
            : Result.Failure(ProfileErrors.DeleteFailed).ToProblem();
    }
}
