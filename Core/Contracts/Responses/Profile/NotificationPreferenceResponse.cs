namespace Core.Contracts.Responses.Profile;

public record NotificationPreferenceResponse(NotificationCategory Category, bool InApp, bool Email);
