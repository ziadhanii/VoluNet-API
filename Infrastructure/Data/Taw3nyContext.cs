namespace Infrastructure.Data;

public class Taw3nyContext(DbContextOptions<Taw3nyContext> options) : IdentityDbContext<AppUser>(options)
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

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        SoftDeleteQueryFilter.Apply(builder);
    }
}
