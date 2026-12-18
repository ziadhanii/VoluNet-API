namespace Infrastructure.Data.Configurations;

public class DailyTaskConfiguration : IEntityTypeConfiguration<DailyTask>
{
    public void Configure(EntityTypeBuilder<DailyTask> builder)
    {
        builder.ToTable("DailyTask");
        
    }
}