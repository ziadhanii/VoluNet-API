namespace Core.Interfaces;

public interface INotificationChannel
{
    NotifyType Type { get; }

    Task<Result> DeliverAsync(NotificationMessage message, CancellationToken cancellationToken = default);
}
