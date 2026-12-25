namespace Core.Entities;

public class VolunteerReward : BaseEntity
{
    private VolunteerReward()
    {
    }

    public DateTime EarnedAt { get; private set; }

    public bool IsRedeemed { get; private set; }

    public DateTime? RedeemedAt { get; private set; }

    public string? PictureUrl => Reward.PictureUrl;

    public string VolunteerId { get; private set; } = string.Empty;

    public Volunteer Volunteer { get; private set; } = null!;

    public int RewardId { get; private set; }

    public Reward Reward { get; private set; } = null!;

    public static VolunteerReward Earn(Volunteer volunteer, Reward reward, DateTime earnedAt)
        => new()
        {
            VolunteerId = volunteer.Id,
            Volunteer = volunteer,
            Reward = reward,
            EarnedAt = earnedAt
        };

    public static VolunteerReward Redeem(Volunteer volunteer, Reward reward, DateTime now)
        => new()
        {
            VolunteerId = volunteer.Id,
            Volunteer = volunteer,
            Reward = reward,
            EarnedAt = now,
            IsRedeemed = true,
            RedeemedAt = now
        };
}
