namespace Infrastructure.Specifications;

public class VolunteerApplicationByIdSpecification : BaseSpecifications<VolunteerInOpportunity>
{
    public VolunteerApplicationByIdSpecification(int applicationId, string volunteerId)
        : base(a => a.Id == applicationId && a.VolunteerId == volunteerId)
    {
        Includes.Add(a => a.Opportunity);
        Includes.Add(a => a.Volunteer);
    }
}
