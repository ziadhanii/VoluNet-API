namespace Infrastructure.Specifications;

public class VolunteerForAdminSpecification : BaseSpecifications<Volunteer>
{
    public VolunteerForAdminSpecification(string volunteerId)
        : base(v => v.Id == volunteerId)
    {
        Includes.Add(v => v.User);
        Includes.Add(v => v.VolunteerInOpportunities);
        IgnoreQueryFilters = true;
    }
}
