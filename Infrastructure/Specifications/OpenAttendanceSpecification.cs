namespace Infrastructure.Specifications;

public class OpenAttendanceSpecification : BaseSpecifications<Attendance>
{
    public OpenAttendanceSpecification(string volunteerId, string charityId)
        : base(attendance => attendance.VolunteerId == volunteerId
                             && attendance.CharityId == charityId
                             && attendance.CheckOutTime == null)
    {
        Includes.Add(attendance => attendance.Volunteer);
        Includes.Add(attendance => attendance.Charity);
    }
}
