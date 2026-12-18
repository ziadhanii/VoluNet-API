namespace Core.Errors;

public static class VolunteerApplicationErrors
{
    public static readonly Error NotFound = new("VolunteerApplication.NotFound", "Volunteer application not found.", 404);
    public static readonly Error NotYourApplication = new("VolunteerApplication.NotYourApplication", "This application is for another charity's opportunity.", 403);
    public static readonly Error NoneFound = new("VolunteerApplication.NoneFound", "No applications found for the volunteer.", 404);
    public static readonly Error InvalidOpportunityId = new("VolunteerApplication.InvalidOpportunityId", "Invalid Opportunity ID.", 400);
    public static readonly Error OpportunityUnavailable = new("VolunteerApplication.OpportunityUnavailable", "This opportunity is no longer available for applications.", 400);
    public static readonly Error AlreadyApplied = new("VolunteerApplication.AlreadyApplied", "You have already applied for this opportunity.", 400);
    public static readonly Error OpportunityFull = new("VolunteerApplication.OpportunityFull", "The opportunity is full. No more volunteers can be added.", 400);
    public static readonly Error AlreadyApproved = new("VolunteerApplication.AlreadyApproved", "This application is already approved.", 400);
    public static readonly Error AlreadyRejected = new("VolunteerApplication.AlreadyRejected", "This application has already been rejected.", 400);
    public static readonly Error EmptyRejectionReason = new("VolunteerApplication.EmptyRejectionReason", "Rejection reason cannot be empty.", 400);
    public static readonly Error OnlyRejectedCanUpdateReason = new("VolunteerApplication.OnlyRejectedCanUpdateReason", "You can only update rejection reason for rejected opportunities.", 400);
    public static readonly Error CannotCancelNonPending = new("VolunteerApplication.CannotCancelNonPending", "You cannot cancel this application as it is not in a pending state.", 400);
    public static readonly Error OnlyApprovedCanBeRated = new("VolunteerApplication.OnlyApprovedCanBeRated", "Only approved applications can be rated.", 400);
    public static readonly Error MissingRelatedData = new("VolunteerApplication.MissingRelatedData", "Volunteer or Opportunity data could not be retrieved.", 400);
}
