namespace Infrastructure.Specifications;

public class SavedOpportunitySpecification(string volunteerId, int opportunityId)
    : BaseSpecifications<SavedOpportunity>(s => s.VolunteerId == volunteerId && s.OpportunityId == opportunityId);
