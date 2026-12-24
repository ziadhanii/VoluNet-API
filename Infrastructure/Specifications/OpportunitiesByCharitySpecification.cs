namespace Infrastructure.Specifications;

public class OpportunitiesByCharitySpecification(string charityId)
    : BaseSpecifications<Opportunity>(opportunity => opportunity.CharityId == charityId);
