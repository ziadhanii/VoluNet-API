namespace Infrastructure.Data.Configurations;

public class HoursCertificateConfiguration : IEntityTypeConfiguration<HoursCertificate>
{
    public void Configure(EntityTypeBuilder<HoursCertificate> builder)
    {
        builder.ToTable("HoursCertificates");

        builder.HasKey(c => c.Id);
        builder.Property(c => c.Code).HasMaxLength(32).IsRequired();
        builder.HasIndex(c => c.Code).IsUnique();

        builder.Property(c => c.VolunteerName).HasMaxLength(200).IsRequired();

        builder.HasOne(c => c.Volunteer)
            .WithMany()
            .HasForeignKey(c => c.VolunteerId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
