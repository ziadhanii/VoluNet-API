namespace Infrastructure.Handlers;

public class OpportunityRestoredEventHandler(INotificationDispatcher notificationDispatcher)
    : IDomainEventHandler<OpportunityRestoredEvent>
{
    public async Task HandleAsync(OpportunityRestoredEvent domainEvent, CancellationToken cancellationToken = default)
        => await notificationDispatcher.DispatchAsync(new NotificationEvent(
            domainEvent.CharityId,
            "إعادة فرصة",
            $"تم إعادة الفرصة: {domainEvent.OpportunityTitle}."), cancellationToken);
}
