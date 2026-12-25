namespace Core.Errors;

public static class RewardErrors
{
    public static readonly Error NotFound = new("Reward.NotFound", "Reward not found.", 404);
    public static readonly Error AlreadyRedeemed = new("Reward.AlreadyRedeemed", "You have already redeemed this reward.", 400);
    public static readonly Error InsufficientPoints = new("Reward.InsufficientPoints", "Insufficient points to redeem this reward.", 400);
    public static readonly Error NameRequired = new("Reward.NameRequired", "A reward name is required.", 400);
    public static readonly Error DescriptionRequired = new("Reward.DescriptionRequired", "A reward description is required.", 400);
    public static readonly Error InvalidPointsRequired = new("Reward.InvalidPointsRequired", "Points required must be greater than zero.", 400);
    public static readonly Error IdMismatch = new("Reward.IdMismatch", "Reward ID mismatch.", 400);
}
