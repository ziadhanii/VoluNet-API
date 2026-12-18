using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations;

public class VolunteerDailyTaskConfiguration : IEntityTypeConfiguration<VolunteerDailyTask>
{
    public void Configure(EntityTypeBuilder<VolunteerDailyTask> builder)
    {
        builder.HasKey(vdt => vdt.Id);

        // تكوين العلاقة مع المتطوع
        builder.HasOne(vdt => vdt.Volunteer)
            .WithMany(v => v.VolunteerDailyTasks)
            .HasForeignKey(vdt => vdt.VolunteerId)
            .OnDelete(DeleteBehavior.Restrict);

        // تكوين العلاقة مع المهمة اليومية
        builder.HasOne(vdt => vdt.DailyTask)
            .WithMany(dt => dt.VolunteerDailyTasks)
            .HasForeignKey(vdt => vdt.DailyTaskId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}