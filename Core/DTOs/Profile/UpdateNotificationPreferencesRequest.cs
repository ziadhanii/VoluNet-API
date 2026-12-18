namespace Core.DTOs.Profile;

public class UpdateNotificationPreferencesRequest
{
    public required List<NotificationPreferenceDto> Preferences { get; set; }
}
