namespace Core.DTOs.Reward;

/// <summary>
/// Data Transfer Object for updating an existing reward
/// </summary>
public record UpdateRewardRequest
{
    public int Id { get; set; }

    public required string Name { get; set; }

    public required string Description { get; set; }

    public int PointsRequired { get; set; }

    public IFormFile? RewardImage { get; set; }
}
