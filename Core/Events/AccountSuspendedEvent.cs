namespace Core.Events;

public sealed record AccountSuspendedEvent(string UserId, string Reason) : IDomainEvent;
