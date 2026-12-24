namespace Infrastructure.Specifications;

public class VolunteerInOpportunityByCharitySpecification(string volunteerId, string charityId)
    : BaseSpecifications<VolunteerInOpportunity>(application =>
        application.VolunteerId == volunteerId && application.Opportunity.CharityId == charityId);
