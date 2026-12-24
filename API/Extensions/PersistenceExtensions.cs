using Infrastructure.Data.Seed;
using API.Health;
using Infrastructure.Data.Interceptors;

namespace API.Extensions;

public static class PersistenceExtensions
{
    public static IServiceCollection AddPersistence(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
                               ?? throw new InvalidOperationException(
                                   "Connection string 'DefaultConnection' not found.");

        services.AddScoped<SoftDeleteSaveChangesInterceptor>();
        services.AddScoped<AuditingSaveChangesInterceptor>();

        services.AddDbContext<Taw3nyContext>((serviceProvider, options) => options
            .UseSqlServer(connectionString)
            .AddInterceptors(
                serviceProvider.GetRequiredService<SoftDeleteSaveChangesInterceptor>(),
                serviceProvider.GetRequiredService<AuditingSaveChangesInterceptor>()));

        services.AddHealthChecks().AddCheck<DatabaseHealthCheck>("database");

        return services;
    }

    public static async Task InitializeDatabaseAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var services = scope.ServiceProvider;

        var context = services.GetRequiredService<Taw3nyContext>();
        var loggerFactory = services.GetRequiredService<ILoggerFactory>();

        try
        {
            await context.Database.MigrateAsync();

            if (!app.Configuration.GetValue("SeedData", app.Environment.IsDevelopment()))
                return;

            await DatabaseSeeder.SeedAsync(context,
                services.GetRequiredService<UserManager<AppUser>>(),
                services.GetRequiredService<RoleManager<IdentityRole>>(),
                app.Configuration,
                loggerFactory.CreateLogger(nameof(DatabaseSeeder)));
        }
        catch (Exception exception)
        {
            loggerFactory.CreateLogger(typeof(PersistenceExtensions))
                .LogError(exception, "An error occurred while migrating the database.");

            throw;
        }
    }
}
