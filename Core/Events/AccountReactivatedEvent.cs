namespace Core.Events;

public sealed record AccountReactivatedEvent(string UserId) : IDomainEvent;
