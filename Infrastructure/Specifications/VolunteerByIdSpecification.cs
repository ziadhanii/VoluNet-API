namespace Infrastructure.Specifications;

public class VolunteerByIdSpecification(string volunteerId)
    : BaseSpecifications<Volunteer>(volunteer => volunteer.Id == volunteerId);
