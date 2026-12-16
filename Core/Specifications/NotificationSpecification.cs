using System.Linq.Expressions;
using Core.Entities;

namespace Core.Specifications;

public class NotificationSpecification : BaseSpecifications<Notification>
{
    public NotificationSpecification(Expression<Func<Notification, bool>> criteria)
        : base(criteria)
    {
        AddOrderByDescending(n => n.CreatedAt);
    }
}
