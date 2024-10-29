using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Config;

public class VolunteerInCharityConfiguration : IEntityTypeConfiguration<VolunteerInCharity>
{
    public void Configure(EntityTypeBuilder<VolunteerInCharity> builder)
    {
        builder.HasKey(vc => new { vc.VolunteerId, vc.CharityId });

        builder.HasOne(vc => vc.Volunteer)
            .WithMany(v => v.VolunteerCharities)
            .HasForeignKey(vc => vc.VolunteerId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(vc => vc.Charity)
            .WithMany(c => c.VolunteerCharities)
            .HasForeignKey(vc => vc.CharityId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}