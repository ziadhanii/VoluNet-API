using Core.Entities;

namespace Core.Specifications;

public class CharitySpecification : BaseSpecifications<Charity>
{
    public CharitySpecification(PagedRequest specParams)
    {
        ApplyPagination(specParams.PageSize * (specParams.Page - 1), specParams.PageSize);
    }
}