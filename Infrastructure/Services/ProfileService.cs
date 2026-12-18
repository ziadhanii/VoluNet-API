using Core.Common;
using Core.DTOs.Profile;
using Core.Errors;
using Core.Interfaces;
using MapsterMapper;
using Microsoft.AspNetCore.Identity;

namespace Infrastructure.Services;

public class ProfileService(
    IAuthService authService,
    UserManager<Volunteer> volunteerManager,
    UserManager<Charity> charityManager,
    UserManager<Account> accountManager,
    IPictureService pictureService,
    IMapper mapper)
    : IProfileService
{
    public async Task<Result<object>> GetProfileAsync(string? email)
    {
        if (string.IsNullOrEmpty(email))
            return Result.Failure<object>(AuthErrors.Unauthorized);

        var user = await accountManager.FindByEmailAsync(email);
        if (user == null)
            return Result.Failure<object>(AuthErrors.UserNotFound);

        return user switch
        {
            Charity charity => Result.Success<object>(mapper.Map<CharityProfileResponse>(charity)),
            Volunteer volunteer => Result.Success<object>(mapper.Map<VolunteerProfileResponse>(volunteer)),
            _ => Result.Failure<object>(ProfileErrors.UnrecognizedUserType)
        };
    }

    public async Task<Result<VolunteerProfileResponse>> UpdateVolunteerProfileAsync(
        UpdateVolunteerProfileRequest request, string? email)
    {
        if (string.IsNullOrEmpty(email))
            return Result.Failure<VolunteerProfileResponse>(AuthErrors.Unauthorized);

        var volunteer = await volunteerManager.FindByEmailAsync(email);
        if (volunteer == null)
            return Result.Failure<VolunteerProfileResponse>(VolunteerErrors.NotFound);

        mapper.Map(request, volunteer);

        if (request.PictureImage != null)
        {
            var pictureName = await pictureService.SavePicture(request.PictureImage);
            volunteer.PictureUrl = pictureName;
        }

        var result = await volunteerManager.UpdateAsync(volunteer);
        if (!result.Succeeded)
            return Result.Failure<VolunteerProfileResponse>(ProfileErrors.UpdateFailed);

        return Result.Success(mapper.Map<VolunteerProfileResponse>(volunteer));
    }

    public async Task<Result<CharityProfileResponse>> UpdateCharityProfileAsync(
        UpdateCharityProfileRequest request, string? email)
    {
        if (string.IsNullOrEmpty(email))
            return Result.Failure<CharityProfileResponse>(AuthErrors.Unauthorized);

        var charity = await charityManager.FindByEmailAsync(email);
        if (charity == null)
            return Result.Failure<CharityProfileResponse>(CharityErrors.NotFound);

        mapper.Map(request, charity);

        if (request.PictureImage != null)
        {
            var picturePath = await pictureService.SavePicture(request.PictureImage);
            charity.PictureUrl = picturePath;
        }

        var result = await charityManager.UpdateAsync(charity);
        if (!result.Succeeded)
            return Result.Failure<CharityProfileResponse>(ProfileErrors.UpdateFailed);

        return Result.Success(mapper.Map<CharityProfileResponse>(charity));
    }

    public async Task<Result> UpdateProfilePictureAsync(UpdateProfilePictureRequest request, string? email)
    {
        if (string.IsNullOrEmpty(email))
            return Result.Failure(AuthErrors.Unauthorized);

        var user = await accountManager.FindByEmailAsync(email);
        if (user == null)
            return Result.Failure(AuthErrors.UserNotFound);

        var isUpdated = false;
        if (request.Picture != null)
        {
            var picturePath = await pictureService.SavePicture(request.Picture);

            if (user.PictureUrl != picturePath)
            {
                user.PictureUrl = picturePath;
                isUpdated = true;
            }
        }

        if (!isUpdated)
            return Result.Success();

        var updateResult = await accountManager.UpdateAsync(user);
        return updateResult.Succeeded ? Result.Success() : Result.Failure(ProfileErrors.UpdateFailed);
    }

    public async Task<Result> DeleteProfileAsync(string? email)
    {
        if (string.IsNullOrEmpty(email))
            return Result.Failure(AuthErrors.Unauthorized);

        var deleted = await authService.DeleteAccount(email);
        return deleted ? Result.Success() : Result.Failure(ProfileErrors.DeleteFailed);
    }
}
