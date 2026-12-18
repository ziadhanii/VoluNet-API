namespace Core.Notifications;

public sealed record NotificationEvent(
    string ReceiverId,
    string Title,
    string Message,
    string? SenderId = null,
    string? ReceiverName = null,
    string? SenderName = null,
    string? SenderPictureUrl = null);
