using Core.Errors;

namespace Core.Entities;

public class Attendance : BaseEntity
{
    private Attendance()
    {
    }

    public DateTime CheckInTime { get; private set; }

    public DateTime? CheckOutTime { get; private set; }

    public string VolunteerId { get; private set; } = string.Empty;

    public string CharityId { get; private set; } = string.Empty;

    public string? Notes { get; private set; }

    public int? OpportunityId { get; private set; }

    public Opportunity? Opportunity { get; private set; }

    public AttendanceVerificationStatus VerificationStatus { get; private set; } = AttendanceVerificationStatus.Pending;

    public decimal? ConfirmedHours { get; private set; }

    public DateTime? ConfirmedAt { get; private set; }

    public string? RejectionReason { get; private set; }

    public List<AttendanceProof> Proofs { get; private set; } = [];

    public Volunteer Volunteer { get; private set; } = null!;

    public Charity Charity { get; private set; } = null!;

    public static Attendance CheckIn(string volunteerId, string charityId, string? notes, Volunteer volunteer,
        Charity charity, DateTime now)
    {
        var attendance = new Attendance
        {
            VolunteerId = volunteerId,
            CharityId = charityId,
            CheckInTime = now,
            Notes = notes,
            Volunteer = volunteer,
            Charity = charity
        };

        attendance.Raise(new AttendanceCheckedInEvent(charityId, volunteerId, volunteer.User?.FullName));

        return attendance;
    }

    public static Attendance Scan(int opportunityId, string volunteerId, string charityId, string? notes, DateTime now)
        => new()
        {
            VolunteerId = volunteerId,
            CharityId = charityId,
            OpportunityId = opportunityId,
            CheckInTime = now,
            Notes = notes,
            VerificationStatus = AttendanceVerificationStatus.Pending
        };

    public static Attendance Seed(string volunteerId, string charityId, int? opportunityId, DateTime checkInTime,
        DateTime? checkOutTime, AttendanceVerificationStatus status, decimal? confirmedHours, DateTime? confirmedAt)
        => new()
        {
            VolunteerId = volunteerId,
            CharityId = charityId,
            OpportunityId = opportunityId,
            CheckInTime = checkInTime,
            CheckOutTime = checkOutTime,
            VerificationStatus = status,
            ConfirmedHours = confirmedHours,
            ConfirmedAt = confirmedAt
        };

    public Result CheckOut(DateTime now, string? notes)
    {
        if (CheckInTime > now)
            return Result.Failure(AttendanceErrors.InvalidCheckInTime);

        CheckOutTime = now;
        Notes = notes;

        return Result.Success();
    }

    public void CheckOutFromScan(DateTime now, string? notes)
    {
        CheckOutTime = now;

        if (!string.IsNullOrWhiteSpace(notes))
            Notes = notes;
    }

    public void Confirm(decimal creditedHours, DateTime now)
    {
        VerificationStatus = AttendanceVerificationStatus.Confirmed;
        ConfirmedHours = creditedHours;
        ConfirmedAt = now;
        RejectionReason = null;
    }

    public void Reject(string reason, DateTime now)
    {
        VerificationStatus = AttendanceVerificationStatus.Rejected;
        RejectionReason = reason;
        ConfirmedAt = now;
        ConfirmedHours = null;
    }

    public void AddProof(AttendanceProof proof) => Proofs.Add(proof);
}
