namespace Core.Contracts.Responses.Profile;

public record NotificationPreferenceDto(NotificationCategory Category, bool InApp, bool Email);
