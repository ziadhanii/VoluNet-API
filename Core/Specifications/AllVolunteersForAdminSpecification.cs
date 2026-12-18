namespace Core.Specifications;

/// <summary>
/// Every volunteer, suspended ones included, with its applications counted.
/// </summary>
public class AllVolunteersForAdminSpecification : BaseSpecifications<Volunteer>
{
    public AllVolunteersForAdminSpecification() : base(v => true)
    {
        Includes.Add(v => v.User);
        Includes.Add(v => v.VolunteerInOpportunities);
        IgnoreQueryFilters = true;
    }
}
