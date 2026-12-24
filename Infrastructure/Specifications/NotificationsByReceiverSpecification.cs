namespace Infrastructure.Specifications;

public class NotificationsByReceiverSpecification(string receiverId)
    : BaseSpecifications<Notification>(notification => notification.ReceiverId == receiverId);
