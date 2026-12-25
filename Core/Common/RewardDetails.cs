namespace Core.Common;

public sealed record RewardDetails(
    string Name,
    string Description,
    int PointsRequired);

public sealed record RewardChanges(
    string? Name,
    string? Description,
    int? PointsRequired);
