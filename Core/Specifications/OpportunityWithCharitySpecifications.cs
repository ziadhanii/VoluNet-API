
namespace Core.Specifications;

public class OpportunityWithCharitySpecifications : BaseSpecifications<Opportunity>
{
    public OpportunityWithCharitySpecifications(OpportunitySpecParams specParams, string? volunteerId = null,
        string? charityId = null, string? charityName = null, bool applyPagination = true,
        string? savedByVolunteerId = null)
        : base(BuildCriteria(specParams, volunteerId, charityId, charityName, savedByVolunteerId))
    {
        Includes.Add(p => p.Charity);
        Includes.Add(p => p.VolunteerOpportunities);
        ApplySortAndPagination(specParams, applyPagination);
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
    
    
    
    
    
    
    
    private void ApplySortAndPagination(OpportunitySpecParams specParams, bool applyPagination)
    {
        if (specParams.Sort.HasValue)
        {
            switch (specParams.Sort)
            {
                case SortOption.StartDate:
                    AddOrderBy(p => p.StartDate);
                    break;

                case SortOption.EndDate:
                    AddOrderBy(p => p.EndDate);
                    break;

                case SortOption.StartDateDesc:
                    AddOrderByDescending(p => p.StartDate);
                    break;

                case SortOption.EndDateDesc:
                    AddOrderByDescending(p => p.EndDate);
                    break;

                case SortOption.Title:
                    AddOrderBy(p => p.Title);
                    break;

                default:
                    AddOrderByDescending(p => p.CreatedAt);
                    break;
            }
        }
        else
        {
            AddOrderByDescending(p => p.CreatedAt);
        }

        if (applyPagination)
            ApplyPagination((specParams.Page - 1) * specParams.PageSize, specParams.PageSize);

    }
}