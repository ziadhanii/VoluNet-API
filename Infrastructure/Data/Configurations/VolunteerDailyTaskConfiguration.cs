using Core.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using Core.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace Infrastructure.Data.Configurations;

public class VolunteerDailyTaskConfiguration : IEntityTypeConfiguration<VolunteerDailyTask>
{
    public void Configure(EntityTypeBuilder<VolunteerDailyTask> builder)
    {
        builder.HasKey(vdt => vdt.Id);

        
        builder.HasOne(vdt => vdt.Volunteer)
            .WithMany(v => v.VolunteerDailyTasks)
            .HasForeignKey(vdt => vdt.VolunteerId)
            .OnDelete(DeleteBehavior.Restrict);

        
        builder.HasOne(vdt => vdt.DailyTask)
            .WithMany(dt => dt.VolunteerDailyTasks)
            .HasForeignKey(vdt => vdt.DailyTaskId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}