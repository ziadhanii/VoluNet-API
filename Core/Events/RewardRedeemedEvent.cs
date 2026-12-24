namespace Core.Events;

public sealed record RewardRedeemedEvent(string VolunteerId, string? VolunteerName, string RewardName, int PointsRequired) : IDomainEvent;
