namespace Core.DTOs.Volunteer;

public record SendNotificationRequest(
    string VolunteerId,
    NotifyType Type,
    string Title,
    string Message);
