namespace Infrastructure.Handlers;

public class AttendanceCheckedInEventHandler(INotificationDispatcher notificationDispatcher)
    : IDomainEventHandler<AttendanceCheckedInEvent>
{
    public async Task HandleAsync(AttendanceCheckedInEvent domainEvent, CancellationToken cancellationToken = default)
        => await notificationDispatcher.DispatchAsync(new NotificationEvent(
            domainEvent.CharityId,
            "حضور متطوع",
            $"{domainEvent.VolunteerName} سجّل حضوره الآن.",
            SenderId: domainEvent.VolunteerId,
            SenderName: domainEvent.VolunteerName) { Category = NotificationCategory.Attendance }, cancellationToken);
}
