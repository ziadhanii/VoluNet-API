using Core.Contracts.Requests.Profile;

using Core.Contracts.Requests.Profile;
namespace Core.Interfaces;

public interface IProfileService
{
    Task<Result<object>> GetProfileAsync(string? email);
    Task<Result<VolunteerProfileResponse>> UpdateVolunteerProfileAsync(UpdateVolunteerProfileRequest request,
        string? email);
    Task<Result<CharityProfileResponse>> UpdateCharityProfileAsync(UpdateCharityProfileRequest request,
        string? email);
    Task<Result> UpdateProfilePictureAsync(UpdateProfilePictureRequest request, string? email);
    Task<Result> DeleteProfileAsync(string? email);

    Task<Result> ChangeEmailAsync(ChangeEmailRequest request, string? currentEmail);

    Task<Result<List<NotificationPreferenceResponse>>> GetNotificationPreferencesAsync(string? userId);

    Task<Result> UpdateNotificationPreferencesAsync(UpdateNotificationPreferencesRequest request, string? userId);
}
