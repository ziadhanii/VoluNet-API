namespace Core.DTOs.Reward;

/// <summary>
/// Data Transfer Object for VolunteerReward entity
/// </summary>
public class VolunteerRewardResponse
{
    public int Id { get; set; }
    public string RewardName { get; set; }
    public string Description { get; set; }
    public string PictureUrl { get; set; }
    public DateTime EarnedAt { get; set; }
    public bool IsRedeemed { get; set; }
    public DateTime? RedeemedAt { get; set; }
}