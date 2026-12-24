namespace Infrastructure.Handlers;

public class OpportunitySuspendedEventHandler(INotificationDispatcher notificationDispatcher)
    : IDomainEventHandler<OpportunitySuspendedEvent>
{
    public async Task HandleAsync(OpportunitySuspendedEvent domainEvent, CancellationToken cancellationToken = default)
        => await notificationDispatcher.DispatchAsync(new NotificationEvent(
            domainEvent.CharityId,
            "إيقاف فرصة",
            $"تم إيقاف الفرصة: {domainEvent.OpportunityTitle}. السبب: {domainEvent.Reason}"), cancellationToken);
}
