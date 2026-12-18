using Core.Common;
using Core.DTOs.Profile;
using Core.Errors;
using Core.Interfaces;
using MapsterMapper;
using Microsoft.AspNetCore.Identity;

namespace Infrastructure.Services;

public class ProfileService(
    IAuthService authService,
    UserManager<AppUser> accountManager,
    Taw3nyContext dbContext,
    IUnitOfWork unitOfWork,
    IImageService imageService,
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

        var roles = await accountManager.GetRolesAsync(user);

        if (roles.Contains(Roles.Charity))
        {
            var charity = await dbContext.Charities.FirstOrDefaultAsync(c => c.Id == user.Id);
            if (charity == null)
                return Result.Failure<object>(ProfileErrors.UnrecognizedUserType);

            return Result.Success<object>(mapper.Map<CharityProfileResponse>(charity));
        }

        if (roles.Contains(Roles.Volunteer))
        {
            var volunteer = await dbContext.Volunteers.FirstOrDefaultAsync(v => v.Id == user.Id);
            if (volunteer == null)
                return Result.Failure<object>(ProfileErrors.UnrecognizedUserType);

            return Result.Success<object>(mapper.Map<VolunteerProfileResponse>(volunteer));
        }

        return Result.Failure<object>(ProfileErrors.UnrecognizedUserType);
    }

    public async Task<Result<VolunteerProfileResponse>> UpdateVolunteerProfileAsync(
        UpdateVolunteerProfileRequest request, string? email)
    {
        if (string.IsNullOrEmpty(email))
            return Result.Failure<VolunteerProfileResponse>(AuthErrors.Unauthorized);

        var user = await accountManager.FindByEmailAsync(email);
        if (user == null)
            return Result.Failure<VolunteerProfileResponse>(VolunteerErrors.NotFound);

        var volunteer = await dbContext.Volunteers.FirstOrDefaultAsync(v => v.Id == user.Id);
        if (volunteer == null)
            return Result.Failure<VolunteerProfileResponse>(VolunteerErrors.NotFound);

        mapper.Map(request, volunteer);
        mapper.Map(request, user);

        if (request.PictureImage != null)
        {
            var saved = await imageService.SaveAsync(request.PictureImage.ToImageUpload());
            if (saved.IsFailure)
                return Result.Failure<VolunteerProfileResponse>(saved.Error);

            user.PictureUrl = saved.Value;
        }

        await unitOfWork.CompleteAsync();

        return Result.Success(mapper.Map<VolunteerProfileResponse>(volunteer));
    }

    public async Task<Result<CharityProfileResponse>> UpdateCharityProfileAsync(
        UpdateCharityProfileRequest request, string? email)
    {
        if (string.IsNullOrEmpty(email))
            return Result.Failure<CharityProfileResponse>(AuthErrors.Unauthorized);

        var user = await accountManager.FindByEmailAsync(email);
        if (user == null)
            return Result.Failure<CharityProfileResponse>(CharityErrors.NotFound);

        var charity = await dbContext.Charities.FirstOrDefaultAsync(c => c.Id == user.Id);
        if (charity == null)
            return Result.Failure<CharityProfileResponse>(CharityErrors.NotFound);

        mapper.Map(request, charity);
        mapper.Map(request, user);

        if (request.PictureImage != null)
        {
            var saved = await imageService.SaveAsync(request.PictureImage.ToImageUpload());
            if (saved.IsFailure)
                return Result.Failure<CharityProfileResponse>(saved.Error);

            user.PictureUrl = saved.Value;
        }

        await unitOfWork.CompleteAsync();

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
            var saved = await imageService.SaveAsync(request.Picture.ToImageUpload());
            if (saved.IsFailure)
                return Result.Failure(saved.Error);

            var picturePath = saved.Value;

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
