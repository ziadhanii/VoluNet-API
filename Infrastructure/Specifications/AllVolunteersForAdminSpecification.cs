namespace Infrastructure.Specifications;

public class AllVolunteersForAdminSpecification : BaseSpecifications<Volunteer>
{
    public AllVolunteersForAdminSpecification() : base(v => true)
    {
        Includes.Add(v => v.User);
        Includes.Add(v => v.VolunteerInOpportunities);
        IgnoreQueryFilters = true;
    }
}
