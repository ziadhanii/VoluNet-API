using Core.Errors;

namespace Core.Entities;

public class Reward : BaseEntity
{
    private Reward()
    {
    }

    public string Name { get; private set; } = string.Empty;

    public string Description { get; private set; } = string.Empty;

    public int PointsRequired { get; private set; }

    public string? PictureUrl { get; private set; }

    public ICollection<VolunteerReward> VolunteerRewards { get; private set; } = new List<VolunteerReward>();

    public static Result<Reward> Create(RewardDetails details)
    {
        if (string.IsNullOrWhiteSpace(details.Name))
            return Result.Failure<Reward>(RewardErrors.NameRequired);

        if (string.IsNullOrWhiteSpace(details.Description))
            return Result.Failure<Reward>(RewardErrors.DescriptionRequired);

        if (details.PointsRequired <= 0)
            return Result.Failure<Reward>(RewardErrors.InvalidPointsRequired);

        return Result.Success(new Reward
        {
            Name = details.Name,
            Description = details.Description,
            PointsRequired = details.PointsRequired
        });
    }

    public static Reward Seed(RewardDetails details, string? pictureUrl)
        => new()
        {
            Name = details.Name,
            Description = details.Description,
            PointsRequired = details.PointsRequired,
            PictureUrl = pictureUrl
        };

    public Result Update(RewardChanges changes)
    {
        if (changes.PointsRequired is <= 0)
            return Result.Failure(RewardErrors.InvalidPointsRequired);

        Name = changes.Name ?? Name;
        Description = changes.Description ?? Description;
        PointsRequired = changes.PointsRequired ?? PointsRequired;

        return Result.Success();
    }

    public void ChangePicture(string? pictureUrl) => PictureUrl = pictureUrl;
}
