namespace Infrastructure.Handlers;

public class CharityRegisteredEventHandler(INotificationDispatcher notificationDispatcher)
    : IDomainEventHandler<CharityRegisteredEvent>
{
    public async Task HandleAsync(CharityRegisteredEvent domainEvent, CancellationToken cancellationToken = default)
        => await notificationDispatcher.DispatchAsync(new NotificationEvent(
            domainEvent.UserId,
            "أهلاً بك في تطوعي",
            $"أهلاً {domainEvent.FullName}، تم إنشاء حساب الجمعية. انشر أول فرصة تطوع لتبدأ.",
            ReceiverName: domainEvent.FullName) { Category = NotificationCategory.Account }, cancellationToken);
}
