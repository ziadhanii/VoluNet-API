namespace Core.Events;

public sealed record ApplicationCancelledEvent(string CharityId, string? CharityName, string VolunteerId, string? VolunteerName, string OpportunityTitle) : IDomainEvent;
