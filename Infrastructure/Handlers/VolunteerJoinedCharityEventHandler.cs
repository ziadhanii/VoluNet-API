namespace Infrastructure.Handlers;

public class VolunteerJoinedCharityEventHandler(INotificationDispatcher notificationDispatcher)
    : IDomainEventHandler<VolunteerJoinedCharityEvent>
{
    public async Task HandleAsync(VolunteerJoinedCharityEvent domainEvent, CancellationToken cancellationToken = default)
        => await notificationDispatcher.DispatchAsync(new NotificationEvent(
            domainEvent.CharityId,
            "انضمام متطوع",
            $"{domainEvent.VolunteerName} has joined your charity '{domainEvent.CharityName}'.",
            SenderId: domainEvent.VolunteerId), cancellationToken);
}
