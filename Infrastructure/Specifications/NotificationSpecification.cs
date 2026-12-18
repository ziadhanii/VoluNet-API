
namespace Infrastructure.Specifications;

public class NotificationSpecification : BaseSpecifications<Notification>
{
    public NotificationSpecification(Expression<Func<Notification, bool>> criteria)
        : base(criteria)
    {
        AddOrderByDescending(n => n.CreatedAt);
    }

    public NotificationSpecification(Expression<Func<Notification, bool>> criteria, int page, int pageSize)
        : base(criteria)
    {
        AddOrderByDescending(n => n.CreatedAt);
        ApplyPagination((page - 1) * pageSize, pageSize);
    }
}
