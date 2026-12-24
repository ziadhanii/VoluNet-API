namespace Infrastructure.Handlers;

public class AccountReactivatedEventHandler(INotificationDispatcher notificationDispatcher)
    : IDomainEventHandler<AccountReactivatedEvent>
{
    public async Task HandleAsync(AccountReactivatedEvent domainEvent, CancellationToken cancellationToken = default)
        => await notificationDispatcher.DispatchAsync(new NotificationEvent(
            domainEvent.UserId,
            "إعادة تنشيط الحساب",
            "تم إعادة تنشيط حسابك، ويمكنك استخدام المنصة من جديد."), cancellationToken);
}
