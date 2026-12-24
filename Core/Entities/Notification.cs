namespace Core.Entities;

public class Notification : BaseEntity
{
    private Notification()
    {
    }

    public string? SenderId { get; private set; } = string.Empty;

    public string? SenderName { get; private set; } = string.Empty;

    public string? SenderPictureUrl { get; private set; } = string.Empty;

    public string? ReceiverId { get; private set; } = string.Empty;

    public string? ReceiverName { get; private set; } = string.Empty;

    public string? Title { get; private set; } = string.Empty;

    public string Message { get; private set; } = string.Empty;

    public bool IsRead { get; private set; }

    public NotificationCategory Category { get; private set; } = NotificationCategory.General;

    public static Notification Create(string receiverId, string? receiverName, string? senderId, string? senderName,
        string? senderPictureUrl, string? title, string message, NotificationCategory category, DateTime now)
        => new()
        {
            ReceiverId = receiverId,
            ReceiverName = receiverName,
            SenderId = senderId,
            SenderName = senderName,
            SenderPictureUrl = senderPictureUrl,
            Title = title,
            Message = message,
            Category = category,
            IsRead = false,
            CreatedAt = now
        };

    public static Notification Seed(string receiverId, string? receiverName, string? senderId, string? senderName,
        string? title, string message, NotificationCategory category, DateTime createdAt)
        => new()
        {
            ReceiverId = receiverId,
            ReceiverName = receiverName,
            SenderId = senderId,
            SenderName = senderName,
            Title = title,
            Message = message,
            Category = category,
            CreatedAt = createdAt
        };

    public void Enrich(string? senderName, string? senderPictureUrl, string? receiverName)
    {
        SenderName = senderName ?? SenderName;
        SenderPictureUrl = senderPictureUrl ?? SenderPictureUrl;
        ReceiverName = receiverName ?? ReceiverName;
    }

    public void MarkAsRead() => IsRead = true;
}
