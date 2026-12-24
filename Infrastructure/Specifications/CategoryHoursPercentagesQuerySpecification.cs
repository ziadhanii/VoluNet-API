namespace Infrastructure.Specifications;

public class CategoryHoursPercentagesQuerySpecification(int totalHours)
    : BaseQuerySpecification<Opportunity, CategoryPercentageResponse>
{
    public override Func<IQueryable<Opportunity>, IQueryable<CategoryPercentageResponse>> Query =>
        query => query
            .GroupBy(opportunity => opportunity.Category)
            .Select(group => new CategoryPercentageResponse
            {
                Category = group.Key.ToString(),
                Percentage = totalHours > 0
                    ? (int)Math.Round((double)group.Sum(opportunity => opportunity.TotalHours) / totalHours * 100)
                    : 0
            });
}
