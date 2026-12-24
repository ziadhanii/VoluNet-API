namespace Infrastructure.Specifications;

public class VolunteerInOpportunityByVolunteerSpecification(string volunteerId)
    : BaseSpecifications<VolunteerInOpportunity>(application => application.VolunteerId == volunteerId);
