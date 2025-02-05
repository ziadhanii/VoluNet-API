using Core.Entities;

namespace Core.Specifications;

public class CharitySpecification : BaseSpecifications<Charity>
{
    public CharitySpecification(SpecParams specParams)
    {
        ApplyPagination(specParams.PageSize * (specParams.PageIndex - 1), specParams.PageSize);
    }
}