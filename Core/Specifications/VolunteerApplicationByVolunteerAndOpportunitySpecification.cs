namespace Core.Specifications;

public class VolunteerApplicationByVolunteerAndOpportunitySpecification(string volunteerId, int opportunityId)
    : BaseSpecifications<VolunteerInOpportunity>(a =>
        a.VolunteerId == volunteerId && a.OpportunityId == opportunityId);
