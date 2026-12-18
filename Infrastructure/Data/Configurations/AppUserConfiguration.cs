namespace Infrastructure.Data.Configurations;

public class AppUserConfiguration : IEntityTypeConfiguration<AppUser>
{
    public void Configure(EntityTypeBuilder<AppUser> builder)
    {
        builder.ToTable("Users", "security");

        builder.Property(p => p.UserName).HasMaxLength(50).IsRequired();
        builder.Property(p => p.NormalizedUserName).HasMaxLength(50);
        builder.Property(p => p.Email).HasMaxLength(100).IsRequired();
        builder.Property(p => p.NormalizedEmail).HasMaxLength(100);

        builder.Property(p => p.FullName).IsRequired().HasMaxLength(100);
        builder.Property(p => p.Description).HasMaxLength(500);
        builder.Property(p => p.Address).HasMaxLength(100);

        builder.OwnsMany(a => a.RefreshTokens, refreshTokenBuilder =>
        {
            refreshTokenBuilder.ToTable("RefreshTokens", "security");
        });
    }
}
