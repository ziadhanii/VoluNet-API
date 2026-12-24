namespace Core.Interfaces;

public interface INotificationChannelSelector
{
    Result<INotificationChannel> Resolve(NotifyType type);
}
