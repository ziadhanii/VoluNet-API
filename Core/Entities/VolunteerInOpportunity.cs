namespace Core.Entities;

public class VolunteerInOpportunity : BaseEntity
{
    private VolunteerInOpportunity()
    {
    }

    public string VolunteerId { get; private set; } = string.Empty;

    public Volunteer Volunteer { get; private set; } = null!;

    public int OpportunityId { get; private set; }

    public Opportunity Opportunity { get; private set; } = null!;

    public DateTime ApplicationDate { get; private set; }

    public VolunteerOpportunityStatus Status { get; private set; }

    public int? Rating { get; private set; }

    public string? RejectionReason { get; private set; } = "لا يوجد";

    public static VolunteerInOpportunity Apply(int opportunityId, string volunteerId, DateTime now)
        => new()
        {
            OpportunityId = opportunityId,
            VolunteerId = volunteerId,
            ApplicationDate = now,
            Status = VolunteerOpportunityStatus.Pending
        };

    public static VolunteerInOpportunity Seed(string volunteerId, int opportunityId, DateTime appliedAt,
        VolunteerOpportunityStatus status, string? rejectionReason = null)
        => new()
        {
            VolunteerId = volunteerId,
            OpportunityId = opportunityId,
            ApplicationDate = appliedAt,
            Status = status,
            RejectionReason = rejectionReason ?? "لا يوجد"
        };

    public void SetRejectionReason(string reason) => RejectionReason = reason;

    public void Rate(int rating) => Rating = rating;

    public void ChangeStatus(VolunteerOpportunityStatus status)
    {
        Status = status;

        if (status == VolunteerOpportunityStatus.Approved)
            RejectionReason = null;
    }
}
