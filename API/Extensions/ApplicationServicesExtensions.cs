using Mscc.GenerativeAI;
using Infrastructure.Handlers;
using Infrastructure.Services.Channels;
using StackExchange.Redis;

namespace API.Extensions;

public static class ApplicationServicesExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUser, CurrentUser>();

        services.Configure<EmailSettings>(configuration.GetSection("EmailSettings"));
        services.Configure<OtpSettings>(configuration.GetSection("OTPSettings"));

        services.AddMemoryCache();
        services.AddOtpStore(configuration);

        services.AddSingleton<IOTPService, OtpService>();
        services.AddSingleton<ICacheService, CacheService>();
        services.AddSingleton(_ => new GoogleAI(apiKey: configuration["Chatbot:GeminiApiKey"] ?? string.Empty));

        services.AddScoped<IImageService, ImageService>();
        services.AddScoped<IEmailService, EmailService>();
        services.AddScoped<IEmailTransport, SmtpEmailTransport>();
        services.AddSingleton<IEmailTemplateRenderer, EmailTemplateRenderer>();
        services.AddScoped<INotificationService, NotificationService>();
        services.AddScoped<INotificationDispatcher, NotificationDispatcher>();
        services.AddScoped<INotificationChannel, InAppNotificationChannel>();
        services.AddScoped<INotificationChannel, EmailNotificationChannel>();
        services.AddScoped<INotificationChannelSelector, NotificationChannelSelector>();
        services.AddScoped<IDomainEventDispatcher, DomainEventDispatcher>();
        services.AddScoped<IDomainEventHandler<VolunteerRegisteredEvent>, VolunteerRegisteredEventHandler>();
        services.AddScoped<IDomainEventHandler<CharityRegisteredEvent>, CharityRegisteredEventHandler>();
        services.AddScoped<IDomainEventHandler<OpportunitySuspendedEvent>, OpportunitySuspendedEventHandler>();
        services.AddScoped<IDomainEventHandler<OpportunityRestoredEvent>, OpportunityRestoredEventHandler>();
        services.AddScoped<IDomainEventHandler<AccountSuspendedEvent>, AccountSuspendedEventHandler>();
        services.AddScoped<IDomainEventHandler<AccountReactivatedEvent>, AccountReactivatedEventHandler>();
        services.AddScoped<IDomainEventHandler<CharityVerificationDecidedEvent>, CharityVerificationDecidedEventHandler>();
        services.AddScoped<IDomainEventHandler<ApplicationSubmittedEvent>, ApplicationSubmittedEventHandler>();
        services.AddScoped<IDomainEventHandler<ApplicationCancelledEvent>, ApplicationCancelledEventHandler>();
        services.AddScoped<IDomainEventHandler<ApplicationRejectionReasonSetEvent>, ApplicationRejectionReasonSetEventHandler>();
        services.AddScoped<IDomainEventHandler<VolunteerRatedEvent>, VolunteerRatedEventHandler>();
        services.AddScoped<IDomainEventHandler<ApplicationStatusChangedEvent>, ApplicationStatusChangedEventHandler>();
        services.AddScoped<IDomainEventHandler<DailyTaskCompletedEvent>, DailyTaskCompletedEventHandler>();
        services.AddScoped<IDomainEventHandler<RewardRedeemedEvent>, RewardRedeemedEventHandler>();
        services.AddScoped<IDomainEventHandler<VolunteerJoinedCharityEvent>, VolunteerJoinedCharityEventHandler>();
        services.AddScoped<IDomainEventHandler<VolunteerLeftCharityEvent>, VolunteerLeftCharityEventHandler>();
        services.AddScoped<IDomainEventHandler<AttendanceCheckedInEvent>, AttendanceCheckedInEventHandler>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<IAccountDeletionService, AccountDeletionService>();
        services.AddScoped<IAttendanceCheckInService, AttendanceCheckInService>();
        services.AddScoped<IAttendanceVerificationService, AttendanceVerificationService>();
        services.AddScoped<IAttendanceRecordService, AttendanceRecordService>();
        services.AddScoped<IAttendanceQrService, AttendanceQrService>();
        services.AddScoped<IAdminService, AdminService>();
        services.AddScoped<IDashboardService, DashboardService>();
        services.AddScoped<IVolunteerHoursCalculator, ConfirmedHoursCalculator>();
        services.AddScoped<ICertificateService, CertificateService>();
        services.AddScoped<IQRCodeService, QrCodeService>();
        services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IRewardService, RewardService>();
        services.AddScoped<IStatisticsService, StatisticsService>();
        services.AddScoped<IVolunteerHoursService, VolunteerHoursService>();
        services.AddScoped<IEnumService, EnumService>();
        services.AddScoped<IChatbotService, ChatbotService>();
        services.AddScoped<IDailyTaskService, DailyTaskService>();
        services.AddScoped<ICharityService, CharityService>();
        services.AddScoped<IOpportunityService, OpportunityService>();
        services.AddScoped<IVolunteerService, VolunteerService>();
        services.AddScoped<IProfileService, ProfileService>();
        services.AddScoped<IVolunteerApplicationService, VolunteerApplicationService>();

        services.AddCors(options => options.AddPolicy(CorsPolicies.AllowAll, policy => policy
            .AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader()));

        return services;
    }

    private static IServiceCollection AddOtpStore(this IServiceCollection services, IConfiguration configuration)
    {
        var redisConnection = configuration["RedisSettings:ConnectionString"]
                              ?? configuration["Redis:Configuration"];

        if (string.IsNullOrWhiteSpace(redisConnection))
            return services.AddSingleton<IOtpStore, InMemoryOtpStore>();

        services.AddSingleton<IConnectionMultiplexer>(_ =>
        {
            var options = ConfigurationOptions.Parse(redisConnection);
            options.AbortOnConnectFail = false;

            return ConnectionMultiplexer.Connect(options);
        });

        return services.AddSingleton<IOtpStore, RedisOtpStore>();
    }
}
