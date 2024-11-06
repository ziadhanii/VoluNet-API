using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Config;

public class VolunteerOpportunityConfiguration : IEntityTypeConfiguration<VolunteerOpportunity>
{
    public void Configure(EntityTypeBuilder<VolunteerOpportunity> builder)
    {
        builder.ToTable("VolunteerOpportunities");

        builder.HasKey(vo => vo.Id);
        builder.Property(vo => vo.Title).IsRequired().HasMaxLength(100);
        builder.Property(vo => vo.Description).IsRequired().HasMaxLength(500);
        builder.Property(vo => vo.Location).IsRequired().HasMaxLength(100);
        builder.Property(vo => vo.StartDate).IsRequired();
        builder.Property(vo => vo.EndDate).IsRequired();
        builder.Property(vo => vo.CharityId).IsRequired();

        builder.HasOne(vo => vo.Charity)
            .WithMany(c => c.VolunteerOpportunities)
            .HasForeignKey(vo => vo.CharityId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}