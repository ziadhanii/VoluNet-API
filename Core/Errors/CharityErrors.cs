namespace Core.Errors;

public static class CharityErrors
{
    public static readonly Error NotFound = new("Charity.NotFound", "The specified charity could not be found.", 404);
    public static readonly Error AlreadyMember = new("Charity.AlreadyMember", "You are already a member of this charity.", 400);
    public static readonly Error NotVerified = new("Charity.NotVerified",
        "This charity is not verified yet, so it cannot publish opportunities.", 403);
    public static readonly Error VerificationPending = new("Charity.VerificationPending",
        "A verification request is already waiting for a decision.", 400);
    public static readonly Error VerificationDocumentRequired = new("Charity.VerificationDocumentRequired",
        "Attach the document that proves the charity is registered.", 400);
    public static readonly Error NotMember = new("Charity.NotMember", "You are not currently a member of this charity.", 400);
}
