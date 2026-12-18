namespace Infrastructure.Specifications;

public class ReportByVolunteerAndOpportunitySpecification(string volunteerId, int opportunityId)
    : BaseSpecifications<OpportunityReport>(r => r.VolunteerId == volunteerId && r.OpportunityId == opportunityId);
