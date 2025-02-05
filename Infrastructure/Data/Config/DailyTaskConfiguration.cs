namespace Infrastructure.Data.Config;

public class DailyTaskConfiguration : IEntityTypeConfiguration<DailyTask>
{
    public void Configure(EntityTypeBuilder<DailyTask> builder)
    {
        builder.ToTable("DailyTask");
        
        builder.HasOne(d => d.Volunteer)
            .WithMany(v => v.DailyTasks)
            .HasForeignKey(d => d.VolunteerId)
            .OnDelete(DeleteBehavior.SetNull); 
    }
}