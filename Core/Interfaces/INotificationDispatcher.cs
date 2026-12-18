using Core.Notifications;

namespace Core.Interfaces;

/// <summary>
/// The single entry point for raising a notification. It records the
/// notification, pushes it to the receiver in real time and sends the email, so no
/// service has to know that any of those three things exist.
/// </summary>
public interface INotificationDispatcher
{
    Task<Result> DispatchAsync(NotificationEvent notificationEvent, CancellationToken cancellationToken = default);

    Task<Result> DispatchAsync(IReadOnlyCollection<NotificationEvent> notificationEvents,
        CancellationToken cancellationToken = default);
}
