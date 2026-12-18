namespace Infrastructure.Data.Configurations;

public class NotificationConfiguration : IEntityTypeConfiguration<Notification>
{
    public void Configure(EntityTypeBuilder<Notification> builder)
    {
        builder.ToTable("Notifications");

        builder.HasIndex(n => new { n.ReceiverId, n.IsRead });

        builder.Property(n => n.Message).IsRequired();
        builder.Property(n => n.SenderName).HasMaxLength(100);
        builder.Property(n => n.ReceiverName).HasMaxLength(100);
        builder.Property(n => n.Title).HasMaxLength(200);
        builder.Property(n => n.SenderPictureUrl).HasMaxLength(200);

        builder.HasIndex(n => n.ReceiverId);
    }
}
