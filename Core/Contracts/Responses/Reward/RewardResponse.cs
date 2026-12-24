namespace Core.Contracts.Responses.Reward;

public class RewardResponse
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public int PointsRequired { get; set; }
    public string ImageUrl { get; set; }
    public DateTime CreatedAt { get; set; }
}