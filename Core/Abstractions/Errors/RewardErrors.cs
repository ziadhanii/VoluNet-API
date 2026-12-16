namespace Core.Abstractions.Errors;

public static class RewardErrors
{
    public static readonly Error NotFound = new("Reward.NotFound", "Reward not found.", 404);
    public static readonly Error RedeemFailed = new("Reward.RedeemFailed", "Unable to redeem reward. Please check your points balance.", 400);
    public static readonly Error AlreadyRedeemed = new("Reward.AlreadyRedeemed", "You have already redeemed this reward.", 400);
    public static readonly Error InsufficientPoints = new("Reward.InsufficientPoints", "Insufficient points to redeem this reward.", 400);
    public static readonly Error IdMismatch = new("Reward.IdMismatch", "Reward ID mismatch.", 400);
}
