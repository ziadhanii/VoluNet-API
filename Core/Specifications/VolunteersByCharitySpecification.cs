using Core.Entities;

namespace Core.Specifications;

public class VolunteersByCharitySpecification : BaseSpecifications<VolunteerInCharity>
{
    public VolunteersByCharitySpecification(string charityId)
        : base(vc => vc.CharityId == charityId)
    {
    }
}
