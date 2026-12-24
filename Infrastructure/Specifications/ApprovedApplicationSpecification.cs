namespace Infrastructure.Specifications;

public class ApprovedApplicationSpecification(string volunteerId, int opportunityId)
    : BaseSpecifications<VolunteerInOpportunity>(application =>
        application.OpportunityId == opportunityId
        && application.VolunteerId == volunteerId
        && application.Status == VolunteerOpportunityStatus.Approved);
