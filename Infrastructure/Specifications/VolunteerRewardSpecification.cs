
namespace Infrastructure.Specifications;

public class VolunteerRewardSpecification : BaseSpecifications<VolunteerReward>
{
    public VolunteerRewardSpecification(Expression<Func<VolunteerReward, bool>> criteria) : base(criteria)
    {
        Includes.Add(r => r.Reward);
        Includes.Add(r => r.Volunteer);
    }

    public VolunteerRewardSpecification() : base()
    {
        Includes.Add(r => r.Reward);
        Includes.Add(r => r.Volunteer);
    }
}