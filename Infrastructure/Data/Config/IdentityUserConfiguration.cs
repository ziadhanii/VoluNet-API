using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Config;

public class IdentityUserConfiguration : IEntityTypeConfiguration<IdentityUser>
{
    public void Configure(EntityTypeBuilder<IdentityUser> builder)
    {
        builder.ToTable("Users", "security");
        builder.Property(p => p.UserName).HasMaxLength(50).IsRequired();
        builder.Property(p => p.NormalizedUserName).HasMaxLength(50);
        builder.Property(p => p.Email).HasMaxLength(100).IsRequired();
        builder.Property(p => p.NormalizedEmail).HasMaxLength(100);
            
    }
}