namespace Core.Events;

public sealed record VolunteerRegisteredEvent(string UserId, string FullName) : IDomainEvent;
