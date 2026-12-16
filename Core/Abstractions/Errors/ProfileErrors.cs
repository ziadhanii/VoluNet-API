namespace Core.Abstractions.Errors;

public static class ProfileErrors
{
    public static readonly Error UnrecognizedUserType = new("Profile.UnrecognizedUserType", "User is not of a recognized type.", 400);
    public static readonly Error UpdateFailed = new("Profile.UpdateFailed", "An error occurred while updating the profile.", 400);
    public static readonly Error DeleteFailed = new("Profile.DeleteFailed", "An error occurred while deleting the account.", 400);
}
