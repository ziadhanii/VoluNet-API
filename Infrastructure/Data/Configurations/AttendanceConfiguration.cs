namespace Infrastructure.Data.Configurations;

public class AttendanceConfiguration : IEntityTypeConfiguration<Attendance>
{
    public void Configure(EntityTypeBuilder<Attendance> builder)
    {
        builder.ToTable("Attendances");

        builder.Property(a => a.ConfirmedHours).HasPrecision(6, 2);

        builder.HasIndex(a => a.VolunteerId);
        builder.HasIndex(a => a.CharityId);
        builder.HasIndex(a => new { a.OpportunityId, a.VerificationStatus });

        builder.HasOne(a => a.Volunteer)
            .WithMany()
            .HasForeignKey(a => a.VolunteerId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(a => a.Charity)
            .WithMany()
            .HasForeignKey(a => a.CharityId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasIndex(a => new { a.VolunteerId, a.CharityId });
    }
}
