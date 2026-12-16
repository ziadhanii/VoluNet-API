namespace Core.Abstractions.Errors;

public static class VolunteerHoursErrors
{
    public static readonly Error InvalidTopCount = new("VolunteerHours.InvalidTopCount", "Top count must be a positive number.", 400);
    public static readonly Error NotFound = new("VolunteerHours.NotFound", "No top volunteers found.", 404);
    public static readonly Error InvalidUserId = new("VolunteerHours.InvalidUserId", "User ID must be provided.", 400);
}
