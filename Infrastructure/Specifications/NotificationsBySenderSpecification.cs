namespace Infrastructure.Specifications;

public class NotificationsBySenderSpecification(string senderId)
    : BaseSpecifications<Notification>(notification => notification.SenderId == senderId);
