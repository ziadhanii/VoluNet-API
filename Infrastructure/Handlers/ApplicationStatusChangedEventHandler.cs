namespace Infrastructure.Handlers;

public class ApplicationStatusChangedEventHandler(INotificationDispatcher notificationDispatcher)
    : IDomainEventHandler<ApplicationStatusChangedEvent>
{
    public async Task HandleAsync(ApplicationStatusChangedEvent domainEvent, CancellationToken cancellationToken = default)
        => await notificationDispatcher.DispatchAsync(new NotificationEvent(
            domainEvent.VolunteerId,
            domainEvent.NotificationTitle,
            domainEvent.MessagePrefix + domainEvent.OpportunityTitle,
            SenderId: domainEvent.CharityId,
            ReceiverName: domainEvent.VolunteerName,
            SenderName: domainEvent.CharityName) { Category = NotificationCategory.Applications }, cancellationToken);
}
