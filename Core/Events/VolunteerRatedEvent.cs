namespace Core.Events;

public sealed record VolunteerRatedEvent(string VolunteerId, string? VolunteerName, string? CharityId, string? CharityName, string OpportunityTitle) : IDomainEvent;
