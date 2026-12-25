namespace Core.Errors;

public static class OpportunityErrors
{
    public static readonly Error NotFound = new("Opportunity.NotFound", "Opportunity not found.", 404);
    public static readonly Error InvalidSort = new("Opportunity.InvalidSort",
        "Sort by startDate, endDate, title, category, location, maxVolunteers or createdAt, optionally followed by :desc.", 400);
    public static readonly Error UnsupportedAccountType = new("Opportunity.UnsupportedAccountType", "Your account type is not supported for this feature.", 400);
    public static readonly Error CharityNameRequired = new("Opportunity.CharityNameRequired", "Charity name is required.", 400);
    public static readonly Error InvalidMaxVolunteers = new("Opportunity.InvalidMaxVolunteers", "MaxVolunteers must be greater than zero.", 400);
    public static readonly Error InvalidTotalHours = new("Opportunity.InvalidTotalHours", "TotalHours must be greater than zero.", 400);
    public static readonly Error TitleRequired = new("Opportunity.TitleRequired", "A title is required.", 400);
    public static readonly Error LocationRequired = new("Opportunity.LocationRequired", "A location is required.", 400);
    public static readonly Error InvalidDateRange = new("Opportunity.InvalidDateRange", "End date cannot be before the start date.", 400);
    public static readonly Error UnauthorizedAction = new("Opportunity.UnauthorizedAction", "You are not authorized to modify this opportunity.", 401);
}
