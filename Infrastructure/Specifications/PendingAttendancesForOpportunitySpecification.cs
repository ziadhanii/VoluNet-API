namespace Infrastructure.Specifications;

public class PendingAttendancesForOpportunitySpecification : BaseSpecifications<Attendance>
{
    public PendingAttendancesForOpportunitySpecification(int opportunityId)
        : base(attendance => attendance.OpportunityId == opportunityId
                             && attendance.VerificationStatus == AttendanceVerificationStatus.Pending)
    {
        Includes.Add(attendance => attendance.Volunteer);
        Includes.Add(attendance => attendance.Charity);
        AddOrderBy(attendance => attendance.CheckInTime);
    }
}
