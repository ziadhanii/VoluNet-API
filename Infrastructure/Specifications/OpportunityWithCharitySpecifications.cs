
namespace Infrastructure.Specifications;

public class OpportunityWithCharitySpecifications : BaseSpecifications<Opportunity>
{
    public OpportunityWithCharitySpecifications(OpportunitySpecParams specParams, string? volunteerId = null,
        string? charityId = null, string? charityName = null, bool applyPagination = true,
        string? savedByVolunteerId = null, Expression<Func<Opportunity, object>>? orderBy = null,
        bool descending = false)
        : base(BuildCriteria(specParams, volunteerId, charityId, charityName, savedByVolunteerId))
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
            ApplyPagination((specParams.Page - 1) * specParams.PageSize, specParams.PageSize);
    }

    public OpportunityWithCharitySpecifications(int id)
        : base(p => p.Id == id)
    {
        Includes.Add(p => p.Charity);
        Includes.Add(p => p.VolunteerOpportunities);
    }
    public OpportunityWithCharitySpecifications()
    {
        Includes.Add(p => p.Charity);
        Includes.Add(p => p.VolunteerOpportunities);
    }
    private static Expression<Func<Opportunity, bool>> BuildCriteria(OpportunitySpecParams specParams,
        string? volunteerId, string? charityId, string? charityName, string? savedByVolunteerId)
    {
        return p =>
            (string.IsNullOrEmpty(specParams.Search) ||
             EF.Functions.Like(p.Title.ToLower(), "%" + specParams.Search.ToLower() + "%") ||
             EF.Functions.Like(p.Id.ToString(), "%" + specParams.Search + "%") ||
             EF.Functions.Like(p.Charity.User.FullName.ToLower(), "%" + specParams.Search.ToLower() + "%"))
            && (specParams.Category == null || p.Category == specParams.Category)
            && (specParams.FromDate == null || p.StartDate >= specParams.FromDate)
            && (specParams.ToDate == null || p.EndDate <= specParams.ToDate)
            && (string.IsNullOrEmpty(specParams.Location) ||
                EF.Functions.Like(p.Location.ToLower(), "%" + specParams.Location.ToLower() + "%"))
            && (specParams.HasSpace == null || !specParams.HasSpace.Value ||
                p.VolunteerOpportunities.Count < p.MaxVolunteers)
            && (string.IsNullOrEmpty(charityId) || p.CharityId == charityId)
            && (string.IsNullOrEmpty(specParams.CharityId) || p.CharityId == specParams.CharityId)
            && (string.IsNullOrEmpty(charityName) || EF.Functions.Like(p.Charity.User.FullName.ToLower(), "%" + charityName.ToLower() + "%"))
            && (string.IsNullOrEmpty(volunteerId) || p.VolunteerOpportunities.All(vo => vo.VolunteerId != volunteerId))
            && (p.VolunteerOpportunities.Count < p.MaxVolunteers)
            && (savedByVolunteerId == null || p.Saves.Any(s => s.VolunteerId == savedByVolunteerId));
    }
}
