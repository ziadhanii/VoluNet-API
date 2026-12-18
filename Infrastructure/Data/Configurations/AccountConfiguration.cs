
namespace Infrastructure.Data.Configurations;

public class AccountConfiguration : IEntityTypeConfiguration<Account>
{
    public void Configure(EntityTypeBuilder<Account> builder)
    {
        builder.ToTable("Accounts", "security");

        builder.Property(p => p.FullName).IsRequired().HasMaxLength(100);
        builder.Property(p => p.Description).HasMaxLength(500);
        builder.Property(p => p.Address).HasMaxLength(100);
        builder.OwnsMany(a => a.RefreshTokens,refreshTokenBuilder => { refreshTokenBuilder.ToTable("RefreshTokens", "security"); });
        
    }
}