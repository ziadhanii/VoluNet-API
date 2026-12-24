namespace Infrastructure.Handlers;

public class VolunteerRatedEventHandler(INotificationDispatcher notificationDispatcher)
    : IDomainEventHandler<VolunteerRatedEvent>
{
    public async Task HandleAsync(VolunteerRatedEvent domainEvent, CancellationToken cancellationToken = default)
        => await notificationDispatcher.DispatchAsync(new NotificationEvent(
            domainEvent.VolunteerId,
            "تقييم مشاركة",
            "تم تقييمك مشاركتك في فرصة: " + domainEvent.OpportunityTitle,
            SenderId: domainEvent.CharityId,
            ReceiverName: domainEvent.VolunteerName,
            SenderName: domainEvent.CharityName) { Category = NotificationCategory.Applications }, cancellationToken);
}
