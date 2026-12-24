namespace Infrastructure.Specifications;

public class TopVolunteersForCharityQuerySpecification(string charityId, DateTime from)
    : BaseQuerySpecification<Attendance, TopVolunteerResponse>
{
    public override Func<IQueryable<Attendance>, IQueryable<TopVolunteerResponse>> Query =>
        query => query
            .Where(attendance => attendance.CharityId == charityId
                                 && attendance.CheckInTime >= from
                                 && attendance.VerificationStatus == AttendanceVerificationStatus.Confirmed)
            .GroupBy(attendance => new { attendance.VolunteerId, attendance.Volunteer.User.FullName })
            .Select(group => new TopVolunteerResponse(group.Key.VolunteerId, group.Key.FullName,
                group.Sum(attendance => attendance.ConfirmedHours ?? 0), group.Count()))
            .OrderByDescending(volunteer => volunteer.Hours)
            .Take(5);
}
