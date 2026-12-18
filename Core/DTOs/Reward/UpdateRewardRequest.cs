namespace Core.DTOs.Reward;

/// <summary>
/// Data Transfer Object for updating an existing reward
/// </summary>
public record UpdateRewardRequest
{
    [Required] public int Id { get; set; }

    [Required] public required string Name { get; set; }

    [Required] public required string Description { get; set; }

    [Required]
    [Range(1, int.MaxValue, ErrorMessage = "Points required must be greater than zero")]
    public int PointsRequired { get; set; }

    public IFormFile? RewardImage { get; set; }
}