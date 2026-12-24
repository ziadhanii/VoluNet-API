namespace Infrastructure.Handlers;

public class RewardRedeemedEventHandler(INotificationDispatcher notificationDispatcher)
    : IDomainEventHandler<RewardRedeemedEvent>
{
    public async Task HandleAsync(RewardRedeemedEvent domainEvent, CancellationToken cancellationToken = default)
        => await notificationDispatcher.DispatchAsync(new NotificationEvent(
            domainEvent.VolunteerId,
            "استبدال مكافأة",
            $"تم استبدال المكافأة: {domainEvent.RewardName}. خُصم {domainEvent.PointsRequired} من نقاطك.",
            ReceiverName: domainEvent.VolunteerName) { Category = NotificationCategory.Rewards }, cancellationToken);
}
