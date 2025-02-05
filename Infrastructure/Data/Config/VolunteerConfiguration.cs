

namespace Infrastructure.Data.Config;

public class VolunteerConfiguration : IEntityTypeConfiguration<Volunteer>
{
    public void Configure(EntityTypeBuilder<Volunteer> builder)
    {
        builder.ToTable("Volunteers");
        
        builder.HasMany(v => v.volunteerInOpportunity)
            .WithOne(vo => vo.Volunteer)
            .HasForeignKey(vo => vo.VolunteerId)
            .OnDelete(DeleteBehavior.Cascade);

        
        builder.HasMany(v => v.volunteerInCharity)
            .WithOne(vo => vo.Volunteer)
            .HasForeignKey(vo => vo.VolunteerId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}