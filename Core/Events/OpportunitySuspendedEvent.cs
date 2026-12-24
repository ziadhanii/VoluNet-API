namespace Core.Events;

public sealed record OpportunitySuspendedEvent(string CharityId, string OpportunityTitle, string Reason) : IDomainEvent;
