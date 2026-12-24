namespace API.Extensions;

public static class RealTimeExtensions
{
    public static IServiceCollection AddRealTime(this IServiceCollection services)
    {
        services.AddSignalR(options =>
        {
            options.EnableDetailedErrors = true;
            options.KeepAliveInterval = TimeSpan.FromSeconds(15);
            options.ClientTimeoutInterval = TimeSpan.FromSeconds(30);
        });

        services.AddSingleton<IRealTimeNotifier, SignalRRealTimeNotifier>();

        return services;
    }

    public static WebApplication MapRealTime(this WebApplication app)
    {
        app.MapHub<NotificationHub>("/hubs/notification").RequireAuthorization();

        return app;
    }
}
