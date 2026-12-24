namespace Infrastructure.Handlers;

public class AccountSuspendedEventHandler(INotificationDispatcher notificationDispatcher)
    : IDomainEventHandler<AccountSuspendedEvent>
{
    public async Task HandleAsync(AccountSuspendedEvent domainEvent, CancellationToken cancellationToken = default)
        => await notificationDispatcher.DispatchAsync(new NotificationEvent(
            domainEvent.UserId,
            "إيقاف الحساب",
            $"تم إيقاف حسابك. السبب: {domainEvent.Reason}"), cancellationToken);
}
