namespace Infrastructure.Handlers;

public class ApplicationSubmittedEventHandler(INotificationDispatcher notificationDispatcher)
    : IDomainEventHandler<ApplicationSubmittedEvent>
{
    public async Task HandleAsync(ApplicationSubmittedEvent domainEvent, CancellationToken cancellationToken = default)
        => await notificationDispatcher.DispatchAsync(new[]
        {
            new NotificationEvent(domainEvent.CharityId, "طلب تطوع جديد",
                $"قام {domainEvent.VolunteerName} بالتقديم لفرصتك: {domainEvent.OpportunityTitle}.",
                SenderId: domainEvent.VolunteerId, ReceiverName: domainEvent.CharityName,
                SenderName: domainEvent.VolunteerName) { Category = NotificationCategory.Applications },
            new NotificationEvent(domainEvent.VolunteerId, "تقديم طلب تطوع",
                $"لقد قدمت طلبك لفرصة: '{domainEvent.OpportunityTitle}' . نأمل أن يتم النظر في طلبك والموافقة عليه قريبًا. شكرًا لاهتمامك ومشاركتك.",
                SenderId: domainEvent.CharityId, ReceiverName: domainEvent.VolunteerName,
                SenderName: domainEvent.CharityName,
                SenderPictureUrl: domainEvent.CharityPictureUrl) { Category = NotificationCategory.Applications }
        }, cancellationToken);
}
