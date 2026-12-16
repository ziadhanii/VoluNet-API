
using System.Linq.Expressions;
using Core.Entities.Auth;

namespace Infrastructure.Data;

public class Taw3nyContext : IdentityDbContext<IdentityUser>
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

    public Taw3nyContext(DbContextOptions<Taw3nyContext> options)
        : base(options)
    {
    }


    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        base.OnModelCreating(builder);
        builder.Entity<IdentityUser>().ToTable("Users", "security");
        builder.Entity<IdentityRole>().ToTable("Roles", "security");
        builder.Entity<IdentityUserRole<string>>().ToTable("UserRoles", "security");
        builder.Entity<IdentityUserClaim<string>>().ToTable("UserClaims", "security");
        builder.Entity<IdentityUserLogin<string>>().ToTable("UserLogins", "security");
        builder.Entity<IdentityRoleClaim<string>>().ToTable("RoleClaims", "security");
        builder.Entity<IdentityUserToken<string>>().ToTable("UserTokens", "security");

        
        
        // Configure many-to-many relationship between Volunteer and DailyTask
        builder.Entity<VolunteerDailyTask>()
            .HasOne(vdt => vdt.Volunteer)
            .WithMany(v => v.VolunteerDailyTasks)
            .HasForeignKey(vdt => vdt.VolunteerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<VolunteerDailyTask>()
            .HasOne(vdt => vdt.DailyTask)
            .WithMany(dt => dt.VolunteerDailyTasks)
            .HasForeignKey(vdt => vdt.DailyTaskId)
            .OnDelete(DeleteBehavior.Cascade);

        // Global query filter for Soft Delete on all root ISoftDeletable entities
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