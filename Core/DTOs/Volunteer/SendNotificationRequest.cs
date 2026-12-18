namespace Core.DTOs.Volunteer;

public enum NotifyType
{
    Notification,
    Email
}

public record SendNotificationRequest(
    string VolunteerId,
    NotifyType Type,
    string Title,
    string Message);
