namespace Infrastructure.Specifications;

public class AttendancesForOpportunitySpecification : BaseSpecifications<Attendance>
{
    public AttendancesForOpportunitySpecification(int opportunityId)
        : base(attendance => attendance.OpportunityId == opportunityId)
    {
        Includes.Add(attendance => attendance.Volunteer);
        AddOrderBy(attendance => attendance.CheckInTime);
    }
}
