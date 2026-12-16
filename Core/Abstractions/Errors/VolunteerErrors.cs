namespace Core.Abstractions.Errors;

public static class VolunteerErrors
{
    public static readonly Error NotFound = new("Volunteer.NotFound", "Volunteer not found.", 404);
    public static readonly Error NoneFound = new("Volunteer.NoneFound", "No volunteers found.", 404);
    public static readonly Error NotAssociatedWithCharity = new("Volunteer.NotAssociatedWithCharity", "Volunteer is not associated with the charity.", 400);
    public static readonly Error InvalidNotificationType = new("Volunteer.InvalidNotificationType", "Invalid notification type.", 400);
}
