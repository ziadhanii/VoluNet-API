namespace Core.Events;

public static class DomainEventExtensions
{
    public static void Raise(this IHasDomainEvents entity, IDomainEvent domainEvent)
        => entity.DomainEvents.Add(domainEvent);
}
