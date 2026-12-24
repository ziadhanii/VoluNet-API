namespace API.Contracts.Forms;

public class UpdateRewardForm
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public int PointsRequired { get; set; }
    public IFormFile? RewardImage { get; set; }

    public UpdateRewardRequest ToRequest() => new()
    {
        Id = Id,
        Name = Name,
        Description = Description,
        PointsRequired = PointsRequired,
        RewardImage = RewardImage.ToImageUpload(),
    };
}
