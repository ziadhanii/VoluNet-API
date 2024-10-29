using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Config;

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