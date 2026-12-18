namespace Infrastructure.Data.Configurations;

public class AttendanceProofConfiguration : IEntityTypeConfiguration<AttendanceProof>
{
    public void Configure(EntityTypeBuilder<AttendanceProof> builder)
    {
        builder.ToTable("AttendanceProofs");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.ImageUrl).IsRequired().HasMaxLength(500);

        builder.HasOne(p => p.Attendance)
            .WithMany(a => a.Proofs)
            .HasForeignKey(p => p.AttendanceId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(p => p.AttendanceId);
    }
}
