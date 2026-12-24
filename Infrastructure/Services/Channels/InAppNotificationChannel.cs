namespace Infrastructure.Services.Channels;

public class InAppNotificationChannel(INotificationDispatcher notificationDispatcher) : INotificationChannel
{
    public NotifyType Type => NotifyType.Notification;

    public Task<Result> DeliverAsync(NotificationMessage message, CancellationToken cancellationToken = default)
        => notificationDispatcher.DispatchAsync(new NotificationEvent(
            message.ReceiverId,
            message.Title,
            message.Message,
            SenderId: message.SenderId,
            ReceiverName: message.ReceiverName), cancellationToken);
}
