namespace Infrastructure.Data.Configurations;

public class VolunteerRewardConfiguration : IEntityTypeConfiguration<VolunteerReward>
{
    public void Configure(EntityTypeBuilder<VolunteerReward> builder)
    {
        builder.ToTable("VolunteerRewards");

        builder.HasOne(vr => vr.Volunteer)
            .WithMany(v => v.VolunteerRewards)
            .HasForeignKey(vr => vr.VolunteerId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(vr => vr.Reward)
            .WithMany(r => r.VolunteerRewards)
            .HasForeignKey(vr => vr.RewardId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
