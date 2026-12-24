namespace Infrastructure.Handlers;

public class VolunteerRegisteredEventHandler(INotificationDispatcher notificationDispatcher)
    : IDomainEventHandler<VolunteerRegisteredEvent>
{
    public async Task HandleAsync(VolunteerRegisteredEvent domainEvent, CancellationToken cancellationToken = default)
        => await notificationDispatcher.DispatchAsync(new NotificationEvent(
            domainEvent.UserId,
            "أهلاً بك في تطوعي",
            $"أهلاً {domainEvent.FullName}، تم إنشاء حسابك بنجاح. ابدأ بالتقديم على الفرص القريبة منك.",
            ReceiverName: domainEvent.FullName) { Category = NotificationCategory.Account }, cancellationToken);
}
