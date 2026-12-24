namespace Infrastructure.Handlers;

public class ApplicationRejectionReasonSetEventHandler(INotificationDispatcher notificationDispatcher)
    : IDomainEventHandler<ApplicationRejectionReasonSetEvent>
{
    public async Task HandleAsync(ApplicationRejectionReasonSetEvent domainEvent, CancellationToken cancellationToken = default)
        => await notificationDispatcher.DispatchAsync(new NotificationEvent(
            domainEvent.VolunteerId,
            "ايضاح سبب رفض طلب تطوع",
            "تم ايضاح سبب رفض طلبك للتطوع في فرصة: " + domainEvent.OpportunityTitle,
            SenderId: domainEvent.CharityId,
            ReceiverName: domainEvent.VolunteerName,
            SenderName: domainEvent.CharityName) { Category = NotificationCategory.Applications }, cancellationToken);
}
