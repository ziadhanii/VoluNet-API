
namespace Core.Entities;

public class Attendance : BaseEntity
{
    public DateTime CheckInTime { get; set; }

    public DateTime? CheckOutTime { get; set; }

    public string VolunteerId { get; set; } = string.Empty;

    public string CharityId { get; set; } = string.Empty;

    public string? Notes { get; set; }

    
    public int? OpportunityId { get; set; }

    public Opportunity? Opportunity { get; set; }

    public AttendanceVerificationStatus VerificationStatus { get; set; } = AttendanceVerificationStatus.Pending;

    
    public decimal? ConfirmedHours { get; set; }

    public DateTime? ConfirmedAt { get; set; }

    public string? RejectionReason { get; set; }

    public List<AttendanceProof> Proofs { get; set; } = new();

    public Volunteer Volunteer { get; set; } = null!;

    public Charity Charity { get; set; } = null!;
}
