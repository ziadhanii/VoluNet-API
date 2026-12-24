namespace Core.Events;

public sealed record ApplicationStatusChangedEvent(string VolunteerId, string? VolunteerName, string? CharityId, string? CharityName, string OpportunityTitle, string NotificationTitle, string MessagePrefix) : IDomainEvent;
