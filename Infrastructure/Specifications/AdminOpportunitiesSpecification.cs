using Core.Contracts.Requests.Admin;

namespace Infrastructure.Specifications;

public class AdminOpportunitiesSpecification : BaseSpecifications<Opportunity>
{
    public AdminOpportunitiesSpecification(AdminOpportunityFilterRequest request)
        : base(o => (string.IsNullOrEmpty(request.Search) ||
                     EF.Functions.Like(o.Title.ToLower(), "%" + request.Search.ToLower() + "%"))
                    && (request.TakenDownOnly == null || o.IsDeleted == request.TakenDownOnly.Value))
    {
        Includes.Add(o => o.Charity);
        Includes.Add(o => o.VolunteerOpportunities);
        IgnoreQueryFilters = true;
        AddOrderByDescending(o => o.CreatedAt);
        ApplyPagination((request.Page - 1) * request.PageSize, request.PageSize);
    }
}
