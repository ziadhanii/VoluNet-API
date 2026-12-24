namespace Infrastructure.Specifications;

public class VolunteerInCharityByCharitySpecification(string charityId)
    : BaseSpecifications<VolunteerInCharity>(membership => membership.CharityId == charityId);
