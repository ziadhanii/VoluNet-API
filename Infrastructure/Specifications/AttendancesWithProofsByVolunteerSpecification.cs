namespace Infrastructure.Specifications;

public class AttendancesWithProofsByVolunteerSpecification : BaseSpecifications<Attendance>
{
    public AttendancesWithProofsByVolunteerSpecification(string volunteerId)
        : base(attendance => attendance.VolunteerId == volunteerId)
        => Includes.Add(attendance => attendance.Proofs);
}
