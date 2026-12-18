namespace Core.Errors;

public static class OpportunityReportErrors
{
    public static readonly Error EmptyReason = new("OpportunityReport.EmptyReason",
        "Say why you are reporting this opportunity.", 400);
    public static readonly Error AlreadyReported = new("OpportunityReport.AlreadyReported",
        "You have already reported this opportunity.", 400);
    public static readonly Error NotFound = new("OpportunityReport.NotFound",
        "We couldn't find that report.", 404);
    public static readonly Error NotYourOpportunity = new("OpportunityReport.NotYourOpportunity",
        "This report is for another charity's opportunity.", 403);
}
