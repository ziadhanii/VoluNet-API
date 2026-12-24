namespace Infrastructure.Specifications;

public class VolunteerInCharityByVolunteerSpecification(string volunteerId)
    : BaseSpecifications<VolunteerInCharity>(membership => membership.VolunteerId == volunteerId);
