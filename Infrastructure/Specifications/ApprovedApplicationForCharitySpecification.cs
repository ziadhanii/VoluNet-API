namespace Infrastructure.Specifications;

public class ApprovedApplicationForCharitySpecification(string volunteerId, string charityId)
    : BaseSpecifications<VolunteerInOpportunity>(vo =>
        vo.VolunteerId == volunteerId &&
        vo.Opportunity.CharityId == charityId &&
        vo.Status == VolunteerOpportunityStatus.Approved);
