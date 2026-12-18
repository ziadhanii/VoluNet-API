namespace Infrastructure.Specifications;

public class NotificationPreferenceSpecification(string userId, NotificationCategory category)
    : BaseSpecifications<NotificationPreference>(p => p.UserId == userId && p.Category == category);
