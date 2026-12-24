namespace Core.Events;

public sealed record OpportunityRestoredEvent(string CharityId, string OpportunityTitle) : IDomainEvent;
