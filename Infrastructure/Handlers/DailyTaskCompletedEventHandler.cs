namespace Infrastructure.Handlers;

public class DailyTaskCompletedEventHandler(INotificationDispatcher notificationDispatcher)
    : IDomainEventHandler<DailyTaskCompletedEvent>
{
    public async Task HandleAsync(DailyTaskCompletedEvent domainEvent, CancellationToken cancellationToken = default)
        => await notificationDispatcher.DispatchAsync(new NotificationEvent(
            domainEvent.VolunteerId,
            "إتمام مهمة",
            $"تم تسجيل إتمام المهمة: {domainEvent.TaskTitle}. أضيفت {domainEvent.Hours} ساعة إلى رصيدك.",
            ReceiverName: domainEvent.VolunteerName), cancellationToken);
}
