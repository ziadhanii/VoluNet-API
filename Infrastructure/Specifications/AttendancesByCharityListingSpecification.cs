namespace Infrastructure.Specifications;

public class AttendancesByCharityListingSpecification : BaseSpecifications<Attendance>
{
    public AttendancesByCharityListingSpecification(string charityId, DateTime? startDate, DateTime? endDate)
        : base(attendance => attendance.CharityId == charityId
                             && (startDate == null || attendance.CheckInTime >= startDate)
                             && (endDate == null || attendance.CheckInTime <= endDate))
    {
        Includes.Add(attendance => attendance.Volunteer);
        Includes.Add(attendance => attendance.Charity);
        AddOrderByDescending(attendance => attendance.CheckInTime);
    }
}
