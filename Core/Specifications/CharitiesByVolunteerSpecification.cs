using Core.Entities;

namespace Core.Specifications;

public class CharitiesByVolunteerSpecification : BaseSpecifications<Charity>
{
    public CharitiesByVolunteerSpecification(string volunteerId)
        : base(c => c.VolunteerCharities.Any(v => v.VolunteerId == volunteerId))
    {
        Includes.Add(c => c.VolunteerCharities);
    }
}