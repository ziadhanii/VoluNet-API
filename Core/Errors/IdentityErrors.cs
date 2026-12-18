namespace Core.Errors;

public static class IdentityErrors
{
    public static readonly Error InvalidNationalId = new("Identity.InvalidNationalId",
        "That is not a valid Egyptian national ID.", 400);
    public static readonly Error VolunteerNotFound = new("Identity.VolunteerNotFound",
        "We couldn't find that volunteer.", 404);
    public static readonly Error NotYourVolunteer = new("Identity.NotYourVolunteer",
        "That volunteer is not registered with your charity.", 403);
    public static readonly Error AlreadyVerified = new("Identity.AlreadyVerified",
        "This volunteer's identity has already been verified.", 400);
    public static readonly Error NotVerified = new("Identity.NotVerified",
        "Verify the volunteer's national ID before confirming hours.", 400);
}
