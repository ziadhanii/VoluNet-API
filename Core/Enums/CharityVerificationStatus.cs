namespace Core.Enums;

/// <summary>
/// Whether a charity has proved it is a real organisation. Only an approved
/// charity may publish opportunities, because volunteers are trusting the name on
/// the event.
/// </summary>
public enum CharityVerificationStatus
{
    Unsubmitted = 0,
    Pending = 1,
    Approved = 2,
    Rejected = 3
}
