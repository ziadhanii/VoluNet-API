namespace Infrastructure.Specifications;

public class AttendanceWithProofsByIdSpecification : BaseSpecifications<Attendance>
{
    public AttendanceWithProofsByIdSpecification(int attendanceId)
        : base(attendance => attendance.Id == attendanceId)
    {
        Includes.Add(attendance => attendance.Proofs);
        Includes.Add(attendance => attendance.Volunteer);
        Includes.Add(attendance => attendance.Charity);
    }
}
