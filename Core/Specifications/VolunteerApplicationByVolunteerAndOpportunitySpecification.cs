namespace Core.Specifications;

/// <summary>
/// One volunteer's application to one opportunity. Used both to refuse a second
/// application and to find the one being cancelled.
/// </summary>
public class VolunteerApplicationByVolunteerAndOpportunitySpecification(string volunteerId, int opportunityId)
    : BaseSpecifications<VolunteerInOpportunity>(a =>
        a.VolunteerId == volunteerId && a.OpportunityId == opportunityId);
