namespace Core.Events;

public sealed record CharityVerificationDecidedEvent(string CharityId, bool Approved, string? Reason) : IDomainEvent;
