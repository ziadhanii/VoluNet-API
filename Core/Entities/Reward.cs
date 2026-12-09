namespace Core.Entities;

public class Reward : BaseEntity
{
    public string Name { get; set; }
    public string Description { get; set; }
    public int PointsRequired { get; set; }
    public string PictureUrl { get; set; }
    public DateTime CreatedAt { get; set; }
    public ICollection<VolunteerReward> VolunteerRewards { get; set; }
}