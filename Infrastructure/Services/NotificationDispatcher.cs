
namespace Infrastructure.Services;

public class NotificationDispatcher(
    INotificationService notificationService,
    UserManager<AppUser> userManager,
    IUnitOfWork unitOfWork,
    IEmailService emailService,
    ILogger<NotificationDispatcher> logger) : INotificationDispatcher
{
    public async Task<Result> DispatchAsync(NotificationEvent notificationEvent,
        CancellationToken cancellationToken = default)
        => await DispatchAsync(new[] { notificationEvent }, cancellationToken);

    public async Task<Result> DispatchAsync(IReadOnlyCollection<NotificationEvent> notificationEvents,
        CancellationToken cancellationToken = default)
    {
        foreach (var notificationEvent in notificationEvents)
        {
            if (string.IsNullOrWhiteSpace(notificationEvent.ReceiverId))
                return Result.Failure(NotificationErrors.MissingReceiver);

            var preference = await PreferenceAsync(notificationEvent.ReceiverId, notificationEvent.Category);

            if (preference?.InApp != false)
            {
                var notification = await BuildAsync(notificationEvent, cancellationToken);
                await notificationService.AddNotificationAsync(notification);
            }

            if (preference?.Email == true)
                await EmailAsync(notificationEvent);
        }

        return Result.Success();
    }

    private async Task<Notification> BuildAsync(NotificationEvent notificationEvent,
        CancellationToken cancellationToken)
    {
        var receiverName = notificationEvent.ReceiverName ?? await DisplayNameAsync(notificationEvent.ReceiverId);

        var senderName = notificationEvent.SenderName;
        var senderPictureUrl = notificationEvent.SenderPictureUrl;

        if (notificationEvent.SenderId is not null && (senderName is null || senderPictureUrl is null))
        {
            var sender = await userManager.FindByIdAsync(notificationEvent.SenderId);
            senderName ??= sender?.FullName;
            senderPictureUrl ??= sender?.PictureUrl;
        }

        return new Notification
        {
            ReceiverId = notificationEvent.ReceiverId,
            ReceiverName = receiverName ?? string.Empty,
            SenderId = notificationEvent.SenderId ?? string.Empty,
            SenderName = senderName ?? string.Empty,
            SenderPictureUrl = senderPictureUrl ?? string.Empty,
            Title = notificationEvent.Title,
            Message = notificationEvent.Message,
            IsRead = false,
            Category = notificationEvent.Category,
            CreatedAt = DateTime.UtcNow
        };
    }

    private async Task<NotificationPreference?> PreferenceAsync(string userId, NotificationCategory category)
        => await unitOfWork.Repository<NotificationPreference>()
            .GetEntityByIdWithSpecAsync(new NotificationPreferenceSpecification(userId, category));

    private async Task EmailAsync(NotificationEvent notificationEvent)
    {
        try
        {
            var receiver = await userManager.FindByIdAsync(notificationEvent.ReceiverId);
            if (receiver?.Email is null)
                return;

            var email = await emailService.SendEmailAsync(receiver.Email, notificationEvent.Title,
                notificationEvent.Message);

            if (email.IsFailure)
                logger.LogWarning("The notification email to {ReceiverId} was not sent: {Code} {Description}",
                    notificationEvent.ReceiverId, email.Error.Code, email.Error.Description);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "The notification email to {ReceiverId} could not be sent.",
                notificationEvent.ReceiverId);
        }
    }

    private async Task<string?> DisplayNameAsync(string userId)
    {
        var user = await userManager.FindByIdAsync(userId);
        return user?.FullName;
    }
}
