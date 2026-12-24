namespace Infrastructure.Specifications;

public class VolunteerAttendancesForRecordSpecification(string volunteerId)
    : BaseSpecifications<Attendance>(attendance =>
        attendance.VolunteerId == volunteerId && attendance.OpportunityId != null);
