namespace Core.Events;

public interface IHasDomainEvents
{
    DomainEventCollection DomainEvents { get; }
}
