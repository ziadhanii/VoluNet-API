
namespace Infrastructure.Specifications;

public class CharitySpecification : BaseSpecifications<Charity>
{
    public CharitySpecification(PagedRequest specificationParams)
    {
        ApplyPagination(specificationParams.PageSize * (specificationParams.Page - 1), specificationParams.PageSize);
    }
}