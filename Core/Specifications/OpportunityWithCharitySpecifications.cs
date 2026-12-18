using Core.DTOs.Opportunity;
using System.Linq.Expressions;
using Core.Entities;
using Core.Enums;

namespace Core.Specifications;

public class OpportunityWithCharitySpecifications : BaseSpecifications<Opportunity>
{
    public OpportunityWithCharitySpecifications(OpportunitySpecParams specParams, string? volunteerId = null,
        string? charityId = null, string? charityName = null, bool applyPagination = true)
        : base(BuildCriteria(specParams, volunteerId, charityId, charityName))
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
        string? volunteerId, string? charityId, string? charityName)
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
            && (string.IsNullOrEmpty(charityName) || EF.Functions.Like(p.Charity.User.FullName.ToLower(), "%" + charityName.ToLower() + "%"))
            && (string.IsNullOrEmpty(volunteerId) || p.VolunteerOpportunities.All(vo => vo.VolunteerId != volunteerId))
            && (p.VolunteerOpportunities.Count < p.MaxVolunteers);
    }
    /// <summary>
    /// Applies sorting and pagination to the opportunities based on the specified sorting option and pagination parameters.
    /// If a specific sorting option is provided, the opportunities are sorted accordingly.
    /// If no sorting option is specified, the opportunities are sorted by the creation date in descending order.
    /// Finally, applies pagination to the sorted opportunities based on the provided paging parameters.
    /// </summary>
    /*******  a9448036-a9d5-49ae-a3ef-092fb42cccec  *******/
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