using API.Middleware;
using Core.Entities;
using Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace API;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ??
                               throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
        builder.Services.AddDbContext<VoluNetContext>(options =>
            options.UseSqlServer(connectionString));
        builder.Services.AddDatabaseDeveloperPageExceptionFilter();

        builder.Services.AddDefaultIdentity<Account>()
            .AddEntityFrameworkStores<VoluNetContext>().AddDefaultTokenProviders();

        builder.Services.AddIdentityCore<Volunteer>().AddEntityFrameworkStores<VoluNetContext>();
        builder.Services.AddIdentityCore<Charity>().AddEntityFrameworkStores<VoluNetContext>();

        builder.Services.AddControllers();
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();
        
        builder.Services.AddCors(options =>
        {
            options.AddPolicy("AllowReactApp", options =>
            {
                options.AllowAnyHeader()
                    .AllowAnyMethod()
                    .WithOrigins(builder.Configuration["Cors:AllowReactApp"].Split(","));
            });
        });

        var app = builder.Build();
        using var scope = app.Services.CreateScope();

        var services = scope.ServiceProvider;
        var dbContext = services.GetRequiredService<VoluNetContext>();
        var loggerFactory = services.GetRequiredService<ILoggerFactory>();

        try
        {
            await dbContext.Database.MigrateAsync();
        }
        catch (Exception e)
        {
            var logger = loggerFactory.CreateLogger<Program>();
            logger.LogError(e, "An error occurred while migrating the database.");
            throw;
        }

        app.UseMiddleware<ExceptionMiddleware>();
        app.UseSwagger();
        app.UseSwaggerUI();
        app.UseStatusCodePagesWithReExecute("/errors/{0}");
        app.UseHttpsRedirection();
        app.UseStaticFiles();
        app.UseCors("AllowReactApp");
        app.MapControllers();
        app.UseAuthentication();
        app.UseAuthorization();
        app.Run();
    }
}