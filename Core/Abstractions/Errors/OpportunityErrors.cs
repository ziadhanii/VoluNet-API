namespace Core.Abstractions.Errors;

public static class OpportunityErrors
{
    public static readonly Error NotFound = new("Opportunity.NotFound", "Opportunity not found.", 404);
    public static readonly Error UnsupportedAccountType = new("Opportunity.UnsupportedAccountType", "Your account type is not supported for this feature.", 400);
    public static readonly Error CharityNameRequired = new("Opportunity.CharityNameRequired", "Charity name is required.", 400);
    public static readonly Error InvalidMaxVolunteers = new("Opportunity.InvalidMaxVolunteers", "MaxVolunteers must be greater than zero.", 400);
    public static readonly Error InvalidTotalHours = new("Opportunity.InvalidTotalHours", "TotalHours must be greater than zero.", 400);
    public static readonly Error UnauthorizedAction = new("Opportunity.UnauthorizedAction", "You are not authorized to modify this opportunity.", 401);
    public static readonly Error NoCategoryFound = new("Opportunity.NoCategoryFound", "No category found.", 404);
    public static readonly Error DeletePictureFailed = new("Opportunity.DeletePictureFailed", "Failed to delete the associated picture.", 500);
}
