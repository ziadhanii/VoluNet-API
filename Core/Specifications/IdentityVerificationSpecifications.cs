using Core.Entities;

namespace Core.Specifications;

public class IdentityVerificationSpecifications : BaseSpecifications<IdentityVerification>
{
    public IdentityVerificationSpecifications(string volunteerId) : base(v => v.VolunteerId == volunteerId)
    {
        Includes.Add(v => v.Volunteer);
    }

    public IdentityVerificationSpecifications(int id) : base(v => v.Id == id)
    {
        Includes.Add(v => v.Volunteer);
    }
    
    public IdentityVerificationSpecifications() : base(null)
    {
        Includes.Add(v => v.Volunteer);
    }
    
}