namespace Core.Contracts.Requests.Profile;

public class UpdateNotificationPreferencesRequest
{
    public required List<NotificationPreferenceResponse> Preferences { get; set; }
}
