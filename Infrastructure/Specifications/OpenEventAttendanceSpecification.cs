namespace Infrastructure.Specifications;

public class OpenEventAttendanceSpecification : BaseSpecifications<Attendance>
{
    public OpenEventAttendanceSpecification(int opportunityId, string volunteerId)
        : base(attendance => attendance.OpportunityId == opportunityId
                             && attendance.VolunteerId == volunteerId
                             && attendance.CheckOutTime == null)
    {
        Includes.Add(attendance => attendance.Volunteer);
        Includes.Add(attendance => attendance.Charity);
    }
}
