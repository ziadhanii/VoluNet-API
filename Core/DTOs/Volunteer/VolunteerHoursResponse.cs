namespace Core.DTOs.Volunteer;

public class VolunteerHoursResponse
{
    public required string Id { get; init; }
    public required string FullName { get; init; }
    public required string PictureUrl { get; init; }
    public int Hours { get; init; }
}