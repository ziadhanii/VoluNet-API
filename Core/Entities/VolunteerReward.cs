namespace Core.Entities;

public class VolunteerReward : BaseEntity
{
    public DateTime EarnedAt { get; set; } = DateTime.UtcNow;
    public bool IsRedeemed { get; set; }
    public DateTime? RedeemedAt { get; set; } = DateTime.UtcNow;

    public string PictureUrl => Reward.PictureUrl;

    public string VolunteerId { get; set; }
    public Volunteer Volunteer { get; set; }

    public int RewardId { get; set; }
    public Reward Reward { get; set; }
}