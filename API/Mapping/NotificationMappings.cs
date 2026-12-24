namespace API.Mapping;

public static class NotificationMappings
{
    public static void Configure(TypeAdapterConfig config)
        => config.NewConfig<Notification, NotificationResponse>();
}
