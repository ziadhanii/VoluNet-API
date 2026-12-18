namespace Infrastructure.Data.Configurations;

public class VolunteerConfiguration : IEntityTypeConfiguration<Volunteer>
{
    public void Configure(EntityTypeBuilder<Volunteer> builder)
    {
        builder.ToTable("Volunteers");

        builder.HasKey(v => v.Id);
        builder.Property(v => v.Id).ValueGeneratedNever();

        builder.HasOne(v => v.User)
            .WithOne(u => u.Volunteer)
            .HasForeignKey<Volunteer>(v => v.Id)
            .OnDelete(DeleteBehavior.Cascade);

        // A volunteer or charity is read together with its user row almost every
        // time, because the name, picture and contact details live there.
        builder.Navigation(v => v.User).AutoInclude();
    }
}
