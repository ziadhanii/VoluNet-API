namespace Core.Abstractions.Errors;

public static class CharityErrors
{
    public static readonly Error NotFound = new("Charity.NotFound", "The specified charity could not be found.", 404);
    public static readonly Error InvalidId = new("Charity.InvalidId", "Charity ID is required. Please provide a valid Charity ID.", 400);
    public static readonly Error AlreadyMember = new("Charity.AlreadyMember", "You are already a member of this charity.", 400);
    public static readonly Error NotMember = new("Charity.NotMember", "You are not currently a member of this charity.", 400);
}
