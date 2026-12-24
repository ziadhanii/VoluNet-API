namespace Infrastructure.Specifications;

public class VolunteersWithUserSpecification : BaseSpecifications<Volunteer>
{
    public VolunteersWithUserSpecification() => Includes.Add(volunteer => volunteer.User);
}
