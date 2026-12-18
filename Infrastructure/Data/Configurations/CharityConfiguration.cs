

namespace Infrastructure.Data.Configurations;

public class CharityConfiguration : IEntityTypeConfiguration<Charity>
{
    public void Configure(EntityTypeBuilder<Charity> builder)
    {
        builder.ToTable("Charities");
        builder.Property(p => p.WebsiteUrl).HasMaxLength(100);
        builder.Property(p => p.FacebookLink).HasMaxLength(100);
        builder.Property(p => p.InstagramLink).HasMaxLength(100);
        builder.Property(p => p.RegistrationNumber).HasMaxLength(100);
    }
}