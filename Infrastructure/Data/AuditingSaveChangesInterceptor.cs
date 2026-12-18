using Microsoft.EntityFrameworkCore.Diagnostics;

using Microsoft.EntityFrameworkCore.Diagnostics;
namespace Infrastructure.Data;

public class AuditingSaveChangesInterceptor(
    ICurrentUser currentUser,
    ILogger<AuditingSaveChangesInterceptor> logger) : SaveChangesInterceptor
{
    public override InterceptionResult<int> SavingChanges(
        DbContextEventData eventData, InterceptionResult<int> result)
    {
        Audit(eventData.Context);
        return base.SavingChanges(eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        Audit(eventData.Context);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private void Audit(DbContext? context)
    {
        if (context is null)
            return;

        var now = DateTime.UtcNow;
        var actor = currentUser.UserId;

        var entries = context.ChangeTracker.Entries<IAuditable>().ToList();

        foreach (var entry in entries)
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.CreatedAt = now;
                    entry.Entity.CreatedBy = actor;
                    break;

                case EntityState.Modified:
                    entry.Entity.UpdatedAt = now;
                    entry.Entity.UpdatedBy = actor;
                    entry.Property(nameof(IAuditable.CreatedAt)).IsModified = false;
                    entry.Property(nameof(IAuditable.CreatedBy)).IsModified = false;
                    break;

                default:
                    continue;
            }

            var entityName = entry.Metadata.ClrType.Name;
            var entityKey = entry.Property("Id").CurrentValue?.ToString() ?? string.Empty;

            logger.LogInformation("Audit {Action} on {Entity}: {Id} by {User}",
                entry.State, entityName, entityKey, actor ?? "anonymous");

            context.Add(new AuditEntry
            {
                EntityName = entityName,
                EntityKey = entityKey,
                Action = entry.State.ToString(),
                UserId = actor,
                Timestamp = now
            });
        }
    }
}
