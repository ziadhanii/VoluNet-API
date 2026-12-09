
namespace Infrastructure.Data;

public class VoluNetContext : IdentityDbContext<IdentityUser>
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

    public VoluNetContext(DbContextOptions<VoluNetContext> options)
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
    }
}