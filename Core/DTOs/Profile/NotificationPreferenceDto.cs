namespace Core.DTOs.Profile;

public record NotificationPreferenceDto(NotificationCategory Category, bool InApp, bool Email);
