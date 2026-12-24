namespace Infrastructure.Handlers;

public class VolunteerLeftCharityEventHandler(INotificationDispatcher notificationDispatcher)
    : IDomainEventHandler<VolunteerLeftCharityEvent>
{
    public async Task HandleAsync(VolunteerLeftCharityEvent domainEvent, CancellationToken cancellationToken = default)
        => await notificationDispatcher.DispatchAsync(new NotificationEvent(
            domainEvent.CharityId,
            "مغادرة متطوع",
            $"The volunteer {domainEvent.VolunteerId} has left the charity: {domainEvent.CharityName}.",
            SenderId: domainEvent.VolunteerId), cancellationToken);
}
