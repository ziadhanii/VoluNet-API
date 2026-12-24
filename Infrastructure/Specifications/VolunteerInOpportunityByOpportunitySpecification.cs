namespace Infrastructure.Specifications;

public class VolunteerInOpportunityByOpportunitySpecification(int opportunityId)
    : BaseSpecifications<VolunteerInOpportunity>(application => application.OpportunityId == opportunityId);
