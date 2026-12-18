namespace Infrastructure.Specifications;

public class AllRewardsForAdminSpecification : BaseSpecifications<Reward>
{
    public AllRewardsForAdminSpecification() : base(r => true)
    {
        Includes.Add(r => r.VolunteerRewards);
        IgnoreQueryFilters = true;
        AddOrderByDescending(r => r.CreatedAt);
    }
}
