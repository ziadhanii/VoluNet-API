namespace Infrastructure.Handlers;

public class ApplicationCancelledEventHandler(INotificationDispatcher notificationDispatcher)
    : IDomainEventHandler<ApplicationCancelledEvent>
{
    public async Task HandleAsync(ApplicationCancelledEvent domainEvent, CancellationToken cancellationToken = default)
        => await notificationDispatcher.DispatchAsync(new[]
        {
            new NotificationEvent(domainEvent.CharityId, "تقديم تطوع",
                $"قام {domainEvent.VolunteerName} بإلغاء تقديمه لفرصة: {domainEvent.OpportunityTitle}.",
                SenderId: domainEvent.VolunteerId, ReceiverName: domainEvent.CharityName,
                SenderName: domainEvent.VolunteerName) { Category = NotificationCategory.Applications },
            new NotificationEvent(domainEvent.VolunteerId, "تقديم تطوع",
                $"لقد قمت بإلغاء تقديمك لفرصة: '{domainEvent.OpportunityTitle}' . نتمنى لك التوفيق في فرص قادمة.",
                SenderId: domainEvent.CharityId, ReceiverName: domainEvent.VolunteerName,
                SenderName: domainEvent.CharityName) { Category = NotificationCategory.Applications }
        }, cancellationToken);
}
