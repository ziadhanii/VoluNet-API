namespace Core.Events;

public sealed record DailyTaskCompletedEvent(string VolunteerId, string? VolunteerName, string TaskTitle, decimal Hours) : IDomainEvent;
