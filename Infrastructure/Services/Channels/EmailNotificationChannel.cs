namespace Infrastructure.Services.Channels;

public class EmailNotificationChannel(IEmailService emailService) : INotificationChannel
{
    public NotifyType Type => NotifyType.Email;

    public Task<Result> DeliverAsync(NotificationMessage message, CancellationToken cancellationToken = default)
        => emailService.SendEmailAsync(message.ReceiverEmail ?? string.Empty, message.Title, message.Message);
}
