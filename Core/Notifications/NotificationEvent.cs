namespace Core.Notifications;

/// <summary>
/// Something worth telling someone about. A caller states the event and the
/// wording; who the sender and receiver are, what their names are and where their
/// picture lives is filled in once, by the dispatcher, instead of by every service
/// that happens to raise a notification.
/// </summary>
public sealed record NotificationEvent(
    string ReceiverId,
    string Title,
    string Message,
    string? SenderId = null,
    string? ReceiverName = null,
    string? SenderName = null,
    string? SenderPictureUrl = null);
