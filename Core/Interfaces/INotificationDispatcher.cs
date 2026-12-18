using Core.Notifications;

using Core.Notifications;
namespace Core.Interfaces;

public interface INotificationDispatcher
{
    Task<Result> DispatchAsync(NotificationEvent notificationEvent, CancellationToken cancellationToken = default);

    Task<Result> DispatchAsync(IReadOnlyCollection<NotificationEvent> notificationEvents,
        CancellationToken cancellationToken = default);
}
