namespace Infrastructure.Services;

public class NotificationChannelSelector(IEnumerable<INotificationChannel> channels) : INotificationChannelSelector
{
    public Result<INotificationChannel> Resolve(NotifyType type)
    {
        var channel = channels.FirstOrDefault(candidate => candidate.Type == type);

        return channel is null
            ? Result.Failure<INotificationChannel>(NotificationErrors.InvalidType)
            : Result.Success(channel);
    }
}
