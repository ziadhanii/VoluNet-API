namespace Core.Events;

public sealed record VolunteerJoinedCharityEvent(string CharityId, string CharityName, string? VolunteerId, string? VolunteerName) : IDomainEvent;
