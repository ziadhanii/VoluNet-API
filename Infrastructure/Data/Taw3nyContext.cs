
using Core.Entities.Auth;

using Core.Entities.Auth;
namespace Infrastructure.Data;

public class Taw3nyContext : IdentityDbContext<AppUser>
{
    public DbSet<Volunteer> Volunteers { get; set; }
    public DbSet<Charity> Charities { get; set; }
    public DbSet<VolunteerInCharity> VolunteerInCharities { get; set; }
    public DbSet<Opportunity> Opportunities { get; set; }
    public DbSet<VolunteerInOpportunity> VolunteersInOpportunities { get; set; }
    public DbSet<Notification> Notifications { get; set; }
    public DbSet<DailyTask> DailyTasks { get; set; }
    public DbSet<VolunteerDailyTask> VolunteerDailyTasks { get; set; }
    public DbSet<Attendance> Attendances { get; set; }
    public DbSet<Reward> Rewards { get; set; }
    public DbSet<VolunteerReward> VolunteerRewards { get; set; }
    public DbSet<AuditEntry> AuditEntries { get; set; }
    public DbSet<AttendanceProof> AttendanceProofs { get; set; }
    public DbSet<HoursCertificate> HoursCertificates { get; set; }
    public DbSet<OpportunityReport> OpportunityReports { get; set; }
    public DbSet<SavedOpportunity> SavedOpportunities { get; set; }
    public DbSet<NotificationPreference> NotificationPreferences { get; set; }

    public Taw3nyContext(DbContextOptions<Taw3nyContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        
        
        builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        ApplySoftDeleteQueryFilters(builder);
    }

    
    
    
    
    
    
    private static void ApplySoftDeleteQueryFilters(ModelBuilder builder)
    {
        foreach (var entityType in builder.Model.GetEntityTypes())
        {
            if (entityType.BaseType == null && typeof(ISoftDeletable).IsAssignableFrom(entityType.ClrType))
            {
                var parameter = Expression.Parameter(entityType.ClrType, "e");
                var property = Expression.Property(parameter, nameof(ISoftDeletable.IsDeleted));
                var filter = Expression.Lambda(Expression.Equal(property, Expression.Constant(false)), parameter);
                builder.Entity(entityType.ClrType).HasQueryFilter(filter);
            }
        }
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        ApplySoftDelete();
        return base.SaveChangesAsync(cancellationToken);
    }

    public override int SaveChanges()
    {
        ApplySoftDelete();
        return base.SaveChanges();
    }

    private void ApplySoftDelete()
    {
        foreach (var entry in ChangeTracker.Entries<ISoftDeletable>())
        {
            if (entry.State == EntityState.Deleted)
            {
                entry.State = EntityState.Modified;
                entry.Entity.IsDeleted = true;
                entry.Entity.DeletedAt = DateTime.UtcNow;
            }
        }
    }
}