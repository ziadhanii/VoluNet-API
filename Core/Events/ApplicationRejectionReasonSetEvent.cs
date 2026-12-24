namespace Core.Events;

public sealed record ApplicationRejectionReasonSetEvent(string VolunteerId, string? VolunteerName, string? CharityId, string? CharityName, string OpportunityTitle) : IDomainEvent;
