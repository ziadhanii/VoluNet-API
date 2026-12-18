namespace Infrastructure.Specifications;

public class CharityForAdminSpecification : BaseSpecifications<Charity>
{
    public CharityForAdminSpecification(string charityId)
        : base(c => c.Id == charityId)
    {
        Includes.Add(c => c.User);
        Includes.Add(c => c.VolunteerOpportunities);
        Includes.Add(c => c.VolunteerCharities);
        IgnoreQueryFilters = true;
    }
}
