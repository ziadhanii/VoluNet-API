namespace Infrastructure.Handlers;

public class CharityVerificationDecidedEventHandler(INotificationDispatcher notificationDispatcher)
    : IDomainEventHandler<CharityVerificationDecidedEvent>
{
    public async Task HandleAsync(CharityVerificationDecidedEvent domainEvent, CancellationToken cancellationToken = default)
        => await notificationDispatcher.DispatchAsync(new NotificationEvent(
            domainEvent.CharityId,
            domainEvent.Approved ? "تم توثيق الجمعية" : "رفض توثيق الجمعية",
            domainEvent.Approved
                ? "تم توثيق جمعيتك، ويمكنك الآن نشر الفرص."
                : $"تم رفض طلب التوثيق. السبب: {domainEvent.Reason}"), cancellationToken);
}
