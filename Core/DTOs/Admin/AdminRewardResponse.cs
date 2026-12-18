namespace Core.DTOs.Admin;

public record AdminRewardResponse(
    int Id,
    string Name,
    string Description,
    int PointsRequired,
    string? PictureUrl,
    bool IsDeleted,
    int TimesRedeemed);
