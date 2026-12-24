namespace Core.Contracts.Requests.Profile;

public class UpdateNotificationPreferencesRequest
{
    public required List<NotificationPreferenceDto> Preferences { get; set; }
}
