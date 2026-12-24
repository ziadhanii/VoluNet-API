namespace Infrastructure.Specifications;

public class ConfirmedAttendancesByVolunteerSpecification(string volunteerId)
    : BaseSpecifications<Attendance>(attendance =>
        attendance.VolunteerId == volunteerId
        && attendance.VerificationStatus == AttendanceVerificationStatus.Confirmed);
