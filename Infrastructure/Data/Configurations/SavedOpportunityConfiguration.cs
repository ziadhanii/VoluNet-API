namespace Infrastructure.Data.Configurations;

public class SavedOpportunityConfiguration : IEntityTypeConfiguration<SavedOpportunity>
{
    public void Configure(EntityTypeBuilder<SavedOpportunity> builder)
    {
        builder.ToTable("SavedOpportunities");

        builder.HasKey(s => s.Id);
        builder.HasIndex(s => new { s.VolunteerId, s.OpportunityId }).IsUnique();

        builder.HasOne(s => s.Opportunity)
            .WithMany(o => o.Saves)
            .HasForeignKey(s => s.OpportunityId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(s => s.Volunteer)
            .WithMany()
            .HasForeignKey(s => s.VolunteerId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
