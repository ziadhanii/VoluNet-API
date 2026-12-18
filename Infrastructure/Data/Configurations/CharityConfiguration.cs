namespace Infrastructure.Data.Configurations;

public class CharityConfiguration : IEntityTypeConfiguration<Charity>
{
    public void Configure(EntityTypeBuilder<Charity> builder)
    {
        builder.ToTable("Charities");

        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).ValueGeneratedNever();

        builder.Property(p => p.WebsiteUrl).HasMaxLength(100);
        builder.Property(p => p.FacebookLink).HasMaxLength(100);
        builder.Property(p => p.InstagramLink).HasMaxLength(100);
        builder.Property(p => p.RegistrationNumber).HasMaxLength(100);

        builder.HasOne(c => c.User)
            .WithOne(u => u.Charity)
            .HasForeignKey<Charity>(c => c.Id)
            .OnDelete(DeleteBehavior.Cascade);

        // A volunteer or charity is read together with its user row almost every
        // time, because the name, picture and contact details live there.
        builder.Navigation(c => c.User).AutoInclude();
    }
}
