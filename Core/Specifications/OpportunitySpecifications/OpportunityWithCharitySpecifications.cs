using System.Linq.Expressions;
using Core.Entities;
using Core.Constants;

namespace Core.Specifications.OpportunitySpecifications;

public class OpportunityWithCharitySpecifications : BaseSpecifications<Opportunity>
{
    public OpportunityWithCharitySpecifications(OpportunitySpecParams specParams, string volunteerId = null,
        string charityId = null, string charityName = null)
        : base(BuildCriteria(specParams, volunteerId, charityId, charityName))
    {
        Includes.Add(p => p.Charity);
        Includes.Add(p => p.VolunteerOpportunities);
        ApplySortAndPagination(specParams);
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
        string volunteerId, string charityId, string charityName)
    {
        return p =>
            (string.IsNullOrEmpty(specParams.Search) ||
             EF.Functions.Like(p.Title.ToLower(), "%" + specParams.Search.ToLower() + "%") ||
             EF.Functions.Like(p.Id.ToString(), "%" + specParams.Search + "%") ||
             EF.Functions.Like(p.Charity.FullName.ToLower(), "%" + specParams.Search.ToLower() + "%"))
            && (specParams.Category == null || p.Category == specParams.Category)
            && (string.IsNullOrEmpty(charityId) || p.CharityId == charityId)
            && (string.IsNullOrEmpty(charityName) || EF.Functions.Like(p.Charity.FullName.ToLower(), "%" + charityName.ToLower() + "%"))
            && (string.IsNullOrEmpty(volunteerId) || p.VolunteerOpportunities.All(vo => vo.VolunteerId != volunteerId));
    }

    private void ApplySortAndPagination(OpportunitySpecParams specParams)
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

        ApplyPagination((specParams.PageIndex - 1) * specParams.PageSize, specParams.PageSize);
        
    }
}