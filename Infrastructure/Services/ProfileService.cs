using Core.Contracts.Requests.Profile;

namespace Infrastructure.Services;

public class ProfileService(
    IAccountDeletionService accountDeletionService,
    UserManager<AppUser> accountManager,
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
            var charity = await unitOfWork.Repository<Charity>()
                .GetEntityByIdWithSpecAsync(new CharityByIdSpecification(user.Id));
            if (charity == null)
                return Result.Failure<object>(ProfileErrors.UnrecognizedUserType);

            return Result.Success<object>(mapper.Map<CharityProfileResponse>(charity));
        }

        if (roles.Contains(Roles.Volunteer))
        {
            var volunteer = await unitOfWork.Repository<Volunteer>()
                .GetEntityByIdWithSpecAsync(new VolunteerByIdSpecification(user.Id));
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

        var volunteer = await unitOfWork.Repository<Volunteer>()
                .GetEntityByIdWithSpecAsync(new VolunteerByIdSpecification(user.Id));
        if (volunteer == null)
            return Result.Failure<VolunteerProfileResponse>(VolunteerErrors.NotFound);

        volunteer.UpdateProfile(new VolunteerProfileDetails(request.DateOfBirth, request.Gender, request.Governorate,
            request.City, request.Bio, request.FacebookProfile, request.WhatsAppNumber, request.Education,
            request.AvailableVolunteeringHours, request.Interests));

        user.UpdateProfile(new UserProfileDetails(request.FullName, request.UserName, request.Email,
            request.PhoneNumber, request.Address, request.Description));

        if (request.PictureImage != null)
        {
            var saved = await imageService.SaveAsync(request.PictureImage);
            if (saved.IsFailure)
                return Result.Failure<VolunteerProfileResponse>(saved.Error);

            user.ChangePicture(saved.Value);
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

        var charity = await unitOfWork.Repository<Charity>()
                .GetEntityByIdWithSpecAsync(new CharityByIdSpecification(user.Id));
        if (charity == null)
            return Result.Failure<CharityProfileResponse>(CharityErrors.NotFound);

        charity.UpdateProfile(new CharityProfileDetails(request.WebsiteUrl, request.FacebookLink,
            request.InstagramLink, request.RegistrationNumber));

        user.UpdateProfile(new UserProfileDetails(request.FullName, request.UserName, request.Email,
            request.PhoneNumber, request.Address, request.Description));

        if (request.PictureImage != null)
        {
            var saved = await imageService.SaveAsync(request.PictureImage);
            if (saved.IsFailure)
                return Result.Failure<CharityProfileResponse>(saved.Error);

            user.ChangePicture(saved.Value);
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
            var saved = await imageService.SaveAsync(request.Picture);
            if (saved.IsFailure)
                return Result.Failure(saved.Error);

            var picturePath = saved.Value;

            if (user.PictureUrl != picturePath)
            {
                user.ChangePicture(picturePath);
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

        var deletion = await accountDeletionService.DeleteAccountAsync(email);
        return deletion.IsSuccess ? Result.Success() : Result.Failure(ProfileErrors.DeleteFailed);
    }

    public async Task<Result> ChangeEmailAsync(ChangeEmailRequest request, string? currentEmail)
    {
        if (string.IsNullOrEmpty(currentEmail))
            return Result.Failure(AuthErrors.Unauthorized);

        var user = await accountManager.FindByEmailAsync(currentEmail);
        if (user is null)
            return Result.Failure(AuthErrors.UserNotFound);

        var newEmail = request.NewEmail.Trim();

        if (string.Equals(user.Email, newEmail, StringComparison.OrdinalIgnoreCase))
            return Result.Failure(EmailErrors.SameEmail);

        if (!await accountManager.CheckPasswordAsync(user, request.Password))
            return Result.Failure(EmailErrors.WrongPassword);

        var owner = await accountManager.FindByEmailAsync(newEmail);
        if (owner is not null && owner.Id != user.Id)
            return Result.Failure(EmailErrors.EmailTaken);

        var result = await accountManager.SetEmailAsync(user, newEmail);
        if (!result.Succeeded)
            return Result.Failure(new Error("Account.EmailChangeFailed",
                string.Join(", ", result.Errors.Select(e => e.Description)), 400));

        await accountManager.SetUserNameAsync(user, newEmail);

        return Result.Success();
    }

    public async Task<Result<List<NotificationPreferenceResponse>>> GetNotificationPreferencesAsync(string? userId)
    {
        if (string.IsNullOrEmpty(userId))
            return Result.Failure<List<NotificationPreferenceResponse>>(AuthErrors.Unauthorized);

        var stored = await unitOfWork.Repository<NotificationPreference>()
            .GetAllWithSpecAsync(new NotificationPreferencesForUserSpecification(userId));

        var preferences = Enum.GetValues<NotificationCategory>()
            .Select(category =>
            {
                var match = stored.FirstOrDefault(p => p.Category == category);

                return new NotificationPreferenceResponse(category, match?.InApp ?? true, match?.Email ?? false);
            })
            .ToList();

        return Result.Success(preferences);
    }

    public async Task<Result> UpdateNotificationPreferencesAsync(UpdateNotificationPreferencesRequest request,
        string? userId)
    {
        if (string.IsNullOrEmpty(userId))
            return Result.Failure(AuthErrors.Unauthorized);

        var repository = unitOfWork.Repository<NotificationPreference>();
        var stored = await repository.GetAllWithSpecAsync(new NotificationPreferencesForUserSpecification(userId));

        foreach (var preference in request.Preferences)
        {
            var existing = stored.FirstOrDefault(p => p.Category == preference.Category);

            if (existing is null)
            {
                await repository.AddAsync(new NotificationPreference
                {
                    UserId = userId,
                    Category = preference.Category,
                    InApp = preference.InApp,
                    Email = preference.Email
                });

                continue;
            }

            existing.InApp = preference.InApp;
            existing.Email = preference.Email;
            repository.Update(existing);
        }

        await unitOfWork.CompleteAsync();

        return Result.Success();
    }
}
