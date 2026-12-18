
namespace Infrastructure.Data.Configurations;

public class OpportunityConfiguration : IEntityTypeConfiguration<Opportunity>
{
    public void Configure(EntityTypeBuilder<Opportunity> builder)
    {
        builder.ToTable("Opportunities");

        builder.HasIndex(o => o.CharityId);
        builder.HasIndex(o => new { o.Category, o.StartDate });
        builder.HasIndex(o => o.EndDate);

        builder.HasKey(vo => vo.Id);
        builder.Property(vo => vo.Title).IsRequired().HasMaxLength(100);
        builder.Property(vo => vo.Description).IsRequired().HasMaxLength(500);
        builder.Property(vo => vo.Location).IsRequired().HasMaxLength(100);
        builder.Property(vo => vo.StartDate).IsRequired();
        builder.Property(vo => vo.EndDate).IsRequired();
        builder.Property(vo => vo.CharityId).IsRequired();
        builder.Property(vo => vo.Requirements).IsRequired(false).HasMaxLength(500);
        builder.Property(o => o.Category)
            .IsRequired()
            .HasConversion(
                v => v.ToString(),
                v => ConvertToCategoryTypeEnum(v)
            );

        builder.HasOne(vo => vo.Charity)
            .WithMany(c => c.VolunteerOpportunities)
            .HasForeignKey(vo => vo.CharityId)
            .OnDelete(DeleteBehavior.Cascade);
    }

    private CategoryTypeEnum ConvertToCategoryTypeEnum(string value)
    {
        return Enum.TryParse(typeof(CategoryTypeEnum), value, out var result) ? (CategoryTypeEnum)result : default;
    }
}