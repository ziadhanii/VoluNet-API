
namespace Infrastructure.Specifications;

public class OpportunityWithCharitySpecification : BaseSpecifications<Opportunity>
{
    public OpportunityWithCharitySpecification(OpportunitySpecificationParams specificationParams, string? volunteerId = null,
        string? charityId = null, string? charityName = null, bool applyPagination = true,
        string? savedByVolunteerId = null, Expression<Func<Opportunity, object>>? orderBy = null,
        bool descending = false)
        : base(BuildCriteria(specificationParams, volunteerId, charityId, charityName, savedByVolunteerId))
    {
        Includes.Add(p => p.Charity);
        Includes.Add(p => p.VolunteerOpportunities);

        if (orderBy is not null && descending)
            AddOrderByDescending(orderBy);
        else if (orderBy is not null)
            AddOrderBy(orderBy);
        else
            AddOrderByDescending(p => p.CreatedAt);

        if (applyPagination)
            ApplyPagination((specificationParams.Page - 1) * specificationParams.PageSize, specificationParams.PageSize);
    }

    public OpportunityWithCharitySpecification(int id)
        : base(p => p.Id == id)
    {
        Includes.Add(p => p.Charity);
        Includes.Add(p => p.VolunteerOpportunities);
    }
    public OpportunityWithCharitySpecification()
    {
        Includes.Add(p => p.Charity);
        Includes.Add(p => p.VolunteerOpportunities);
    }
    private static Expression<Func<Opportunity, bool>> BuildCriteria(OpportunitySpecificationParams specificationParams,
        string? volunteerId, string? charityId, string? charityName, string? savedByVolunteerId)
    {
        return p =>
            (string.IsNullOrEmpty(specificationParams.Search) ||
             EF.Functions.Like(p.Title.ToLower(), "%" + specificationParams.Search.ToLower() + "%") ||
             EF.Functions.Like(p.Id.ToString(), "%" + specificationParams.Search + "%") ||
             EF.Functions.Like(p.Charity.User.FullName.ToLower(), "%" + specificationParams.Search.ToLower() + "%"))
            && (specificationParams.Category == null || p.Category == specificationParams.Category)
            && (specificationParams.FromDate == null || p.StartDate >= specificationParams.FromDate)
            && (specificationParams.ToDate == null || p.EndDate <= specificationParams.ToDate)
            && (string.IsNullOrEmpty(specificationParams.Location) ||
                EF.Functions.Like(p.Location.ToLower(), "%" + specificationParams.Location.ToLower() + "%"))
            && (specificationParams.HasSpace == null || !specificationParams.HasSpace.Value ||
                p.VolunteerOpportunities.Count < p.MaxVolunteers)
            && (string.IsNullOrEmpty(charityId) || p.CharityId == charityId)
            && (string.IsNullOrEmpty(specificationParams.CharityId) || p.CharityId == specificationParams.CharityId)
            && (string.IsNullOrEmpty(charityName) || EF.Functions.Like(p.Charity.User.FullName.ToLower(), "%" + charityName.ToLower() + "%"))
            && (string.IsNullOrEmpty(volunteerId) || p.VolunteerOpportunities.All(vo => vo.VolunteerId != volunteerId))
            && (p.VolunteerOpportunities.Count < p.MaxVolunteers)
            && (savedByVolunteerId == null || p.Saves.Any(s => s.VolunteerId == savedByVolunteerId));
    }
}
