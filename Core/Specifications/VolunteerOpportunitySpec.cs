using Core.Constants;
using Core.Entities;

namespace Core.Specifications;

public class VolunteerOpportunitySpec : BaseSpecifications<VolunteerInOpportunity>
{    public VolunteerOpportunitySpec(SpecParams? specParams = null, string? volunteerId = null,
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
        ApplyPagination((specParams?.PageIndex - 1 ?? 0) * (specParams?.PageSize ?? 10), specParams?.PageSize ?? 10);
    }

    // Constructor جديد بدون pagination للـ Charity
    public VolunteerOpportunitySpec(string charityId, VolunteerOpportunityStatus? status = null, 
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
        // لا نطبق pagination هنا
    }

    public VolunteerOpportunitySpec(int id) : base(v => v.Id == id)
    {
        Includes.Add(v => v.Opportunity);
        Includes.Add(vo => vo.Volunteer);
        Includes.Add(v => v.Opportunity.VolunteerOpportunities);
    }
}