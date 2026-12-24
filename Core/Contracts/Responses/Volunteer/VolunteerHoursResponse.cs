namespace Core.Contracts.Responses.Volunteer;

public class VolunteerHoursResponse
{
    public required string Id { get; init; }
    public required string FullName { get; init; }
    public required string PictureUrl { get; init; }
    public int Hours { get; init; }
}