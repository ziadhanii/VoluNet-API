namespace Core.Specifications;

/// <summary>
/// A volunteer's permanent membership of one charity.
/// </summary>
public class MembershipByVolunteerAndCharitySpecification(string volunteerId, string charityId)
    : BaseSpecifications<VolunteerInCharity>(vc =>
        vc.VolunteerId == volunteerId && vc.CharityId == charityId);
