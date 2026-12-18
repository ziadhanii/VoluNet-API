namespace Infrastructure.Data.Configurations;

public class OpportunityReportConfiguration : IEntityTypeConfiguration<OpportunityReport>
{
    public void Configure(EntityTypeBuilder<OpportunityReport> builder)
    {
        builder.ToTable("OpportunityReports");

        builder.HasKey(r => r.Id);
        builder.Property(r => r.Reason).HasMaxLength(200).IsRequired();
        builder.Property(r => r.Details).HasMaxLength(2000);

        builder.HasIndex(r => new { r.VolunteerId, r.OpportunityId }).IsUnique();

        builder.HasOne(r => r.Opportunity)
            .WithMany()
            .HasForeignKey(r => r.OpportunityId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(r => r.Volunteer)
            .WithMany()
            .HasForeignKey(r => r.VolunteerId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
