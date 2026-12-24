namespace Core.Notifications;

public sealed record NotificationMessage(
    string ReceiverId,
    string? ReceiverEmail,
    string? ReceiverName,
    string Title,
    string Message,
    string? SenderId = null);
