namespace Infrastructure.Specifications;

public class VolunteerWithUserByIdSpecification : BaseSpecifications<Volunteer>
{
    public VolunteerWithUserByIdSpecification(string volunteerId)
        : base(volunteer => volunteer.Id == volunteerId)
        => Includes.Add(volunteer => volunteer.User);
}
