namespace Core.Events;

public sealed record ApplicationSubmittedEvent(string CharityId, string? CharityName, string VolunteerId, string? VolunteerName, string OpportunityTitle, string? CharityPictureUrl) : IDomainEvent;
