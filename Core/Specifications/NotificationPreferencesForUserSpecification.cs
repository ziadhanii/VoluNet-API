namespace Core.Specifications;

public class NotificationPreferencesForUserSpecification(string userId)
    : BaseSpecifications<NotificationPreference>(p => p.UserId == userId);
