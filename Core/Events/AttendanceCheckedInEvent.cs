namespace Core.Events;

public sealed record AttendanceCheckedInEvent(string CharityId, string VolunteerId, string? VolunteerName) : IDomainEvent;
