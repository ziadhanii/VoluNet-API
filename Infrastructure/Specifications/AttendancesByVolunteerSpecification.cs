namespace Infrastructure.Specifications;

public class AttendancesByVolunteerSpecification : BaseSpecifications<Attendance>
{
    public AttendancesByVolunteerSpecification(string volunteerId, DateTime? startDate, DateTime? endDate)
        : base(attendance => attendance.VolunteerId == volunteerId
                             && (startDate == null || attendance.CheckInTime >= startDate)
                             && (endDate == null || attendance.CheckInTime <= endDate))
    {
        Includes.Add(attendance => attendance.Charity);
        Includes.Add(attendance => attendance.Volunteer);
        AddOrderByDescending(attendance => attendance.CheckInTime);
    }
}
