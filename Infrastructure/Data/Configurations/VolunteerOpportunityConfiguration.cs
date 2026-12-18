using Core.Enums;

namespace Infrastructure.Data.Configurations;

public class VolunteerOpportunityConfiguration : IEntityTypeConfiguration<VolunteerInOpportunity>
{
    public void Configure(EntityTypeBuilder<VolunteerInOpportunity> builder)
    {
        builder.ToTable("VolunteersInOpportunities");

        builder.HasKey(vo => vo.Id);

        // A volunteer can apply to an opportunity once. The filter leaves deleted
        // applications out of the uniqueness check, so cancelling an application
        // and applying again is possible, and the row is still kept.
        builder.HasIndex(vo => new { vo.VolunteerId, vo.OpportunityId })
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

        builder.HasOne(vo => vo.Volunteer)
            .WithMany(v => v.VolunteerInOpportunities)
            .HasForeignKey(vo => vo.VolunteerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(vo => vo.Opportunity)
            .WithMany(o => o.VolunteerOpportunities)
            .HasForeignKey(vo => vo.OpportunityId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Property(vo => vo.Status)
            .IsRequired()
            .HasMaxLength(50)
            .HasConversion(
                v => v.ToString(), 
                v => (VolunteerOpportunityStatus)Enum.Parse(typeof(VolunteerOpportunityStatus),v)
            );

        builder.Property(vo => vo.ApplicationDate)
            .IsRequired();
    }
}