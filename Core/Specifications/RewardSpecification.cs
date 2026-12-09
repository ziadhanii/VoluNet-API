using System.Linq.Expressions;
using Core.Entities;

namespace Core.Specifications;

public class RewardSpecification : BaseSpecifications<Reward>
{
    public RewardSpecification(Expression<Func<Reward, bool>> criteria) : base(criteria)
    {
        Includes.Add(r => r.VolunteerRewards);
        AddOrderByDescending(r => r.CreatedAt);
    }

    public RewardSpecification() : base()
    {
        Includes.Add(r => r.VolunteerRewards);
        AddOrderByDescending(r => r.CreatedAt);
    }
}