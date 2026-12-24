namespace Core.Events;

public sealed record VolunteerLeftCharityEvent(string CharityId, string CharityName, string? VolunteerId) : IDomainEvent;
