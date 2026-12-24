
namespace Infrastructure.Specifications;

public class VolunteerOpportunitySpecification : BaseSpecifications<VolunteerInOpportunity>
{    public VolunteerOpportunitySpecification(PagedRequest? specificationParams = null, string? volunteerId = null,
        string? charityId = null, int? opportunityId = null, VolunteerOpportunityStatus? status = null,
        bool? isApprovedOrRejected = null)
        : base(v =>
            (string.IsNullOrEmpty(volunteerId) || v.VolunteerId == volunteerId) &&
            (string.IsNullOrEmpty(charityId) || v.Opportunity.CharityId == charityId) &&
            (!opportunityId.HasValue || v.OpportunityId == opportunityId) &&
            (!status.HasValue || v.Status == status)
            && (!isApprovedOrRejected.HasValue || (v.Status == VolunteerOpportunityStatus.Approved ||
                                                   v.Status == VolunteerOpportunityStatus.Rejected)))

    {
        Includes.Add(v => v.Opportunity);
        Includes.Add(vo => vo.Volunteer);
        Includes.Add(v => v.Opportunity.VolunteerOpportunities);
        ApplyPagination((specificationParams?.Page - 1 ?? 0) * (specificationParams?.PageSize ?? 10), specificationParams?.PageSize ?? 10);
    }

    
    public VolunteerOpportunitySpecification(string charityId, VolunteerOpportunityStatus? status = null, 
        bool? isApprovedOrRejected = null, bool withoutPagination = true)
        : base(v =>
            v.Opportunity.CharityId == charityId &&
            (!status.HasValue || v.Status == status) &&
            (!isApprovedOrRejected.HasValue || (v.Status == VolunteerOpportunityStatus.Approved ||
                                               v.Status == VolunteerOpportunityStatus.Rejected)))
    {
        Includes.Add(v => v.Opportunity);
        Includes.Add(vo => vo.Volunteer);
        Includes.Add(v => v.Opportunity.VolunteerOpportunities);
        
    }

    public VolunteerOpportunitySpecification(int id) : base(v => v.Id == id)
    {
        Includes.Add(v => v.Opportunity);
        Includes.Add(vo => vo.Volunteer);
        Includes.Add(v => v.Opportunity.VolunteerOpportunities);
    }
}