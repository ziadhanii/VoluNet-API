namespace Infrastructure.Specifications;

public class AttendancesByCharitySpecification(string charityId)
    : BaseSpecifications<Attendance>(attendance => attendance.CharityId == charityId);
