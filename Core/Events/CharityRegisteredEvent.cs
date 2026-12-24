namespace Core.Events;

public sealed record CharityRegisteredEvent(string UserId, string FullName) : IDomainEvent;
