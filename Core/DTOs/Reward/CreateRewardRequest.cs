namespace Core.DTOs.Reward;

/// <summary>
/// Data Transfer Object for creating a new reward
/// </summary>
public record CreateRewardRequest
{
    public required string Name { get; set; }

    public required string Description { get; set; }

    public int PointsRequired { get; set; }

    public IFormFile? RewardImage { get; set; }
}
