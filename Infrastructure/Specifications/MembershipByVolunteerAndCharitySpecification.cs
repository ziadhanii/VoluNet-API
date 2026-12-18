namespace Infrastructure.Specifications;

public class MembershipByVolunteerAndCharitySpecification(string volunteerId, string charityId)
    : BaseSpecifications<VolunteerInCharity>(vc =>
        vc.VolunteerId == volunteerId && vc.CharityId == charityId);
