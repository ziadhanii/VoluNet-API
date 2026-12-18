
namespace Infrastructure.Specifications;

public class VolunteersByCharitySpecification : BaseSpecifications<VolunteerInCharity>
{
    public VolunteersByCharitySpecification(string charityId)
        : base(vc => vc.CharityId == charityId)
    {
    }
}
