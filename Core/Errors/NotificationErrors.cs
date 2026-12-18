namespace Core.Errors;

public static class NotificationErrors
{
    public static readonly Error NotFound = new("Notification.NotFound", "Notification not found.", 404);
    public static readonly Error NoneReadFound = new("Notification.NoneReadFound", "No read notifications found for the user.", 404);
    public static readonly Error InvalidType = new("Notification.InvalidType", "Invalid notification type.", 400);
    public static readonly Error NoneFound = new("Notification.NoneFound", "No notifications found for the user.", 404);
    public static readonly Error MissingReceiver = new("Notification.MissingReceiver", "A notification needs someone to receive it.", 500);
}
