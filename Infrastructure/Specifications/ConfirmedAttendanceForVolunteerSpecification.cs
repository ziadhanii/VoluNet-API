using Core.Enums;

namespace Infrastructure.Specifications;

public class ConfirmedAttendanceForVolunteerSpecification : BaseSpecifications<Attendance>
{
    public ConfirmedAttendanceForVolunteerSpecification(string volunteerId)
        : base(a => a.VolunteerId == volunteerId
                    && a.VerificationStatus == AttendanceVerificationStatus.Confirmed)
    {
    }
}
