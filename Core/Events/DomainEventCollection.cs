namespace Core.Events;

public sealed class DomainEventCollection
{
    private readonly List<IDomainEvent> _domainEvents = [];

    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents;

    public void Add(IDomainEvent domainEvent) => _domainEvents.Add(domainEvent);

    public void Clear() => _domainEvents.Clear();
}
