namespace API.Contracts.Forms;

public class CreateRewardForm
{
    public string Name { get; set; }
    public string Description { get; set; }
    public int PointsRequired { get; set; }
    public IFormFile? RewardImage { get; set; }

    public CreateRewardRequest ToRequest() => new()
    {
        Name = Name,
        Description = Description,
        PointsRequired = PointsRequired,
        RewardImage = RewardImage.ToImageUpload(),
    };
}
