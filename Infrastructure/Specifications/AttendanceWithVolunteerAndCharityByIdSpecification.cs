namespace Infrastructure.Specifications;

public class AttendanceWithVolunteerAndCharityByIdSpecification : BaseSpecifications<Attendance>
{
    public AttendanceWithVolunteerAndCharityByIdSpecification(int attendanceId)
        : base(attendance => attendance.Id == attendanceId)
    {
        Includes.Add(attendance => attendance.Volunteer);
        Includes.Add(attendance => attendance.Charity);
    }
}
