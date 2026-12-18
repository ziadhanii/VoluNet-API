namespace Core.Caching;

/// <summary>
/// The things that are cached, named once. A cache key is derived from one of
/// these and an invalidation clears everything under it, so the key and the
/// revocation can never drift apart.
/// </summary>
public enum CacheResource
{
    Opportunities,
    DailyTasks,
    Rewards,
    Charities,
    Statistics,
    Notifications,
    AttendanceQrCode
}
