namespace Core.Contracts.Requests.Volunteer;

public record SendNotificationRequest(
    string VolunteerId,
    NotifyType Type,
    string Title,
    string Message);
