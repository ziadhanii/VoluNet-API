namespace Infrastructure.Specifications;

public class CharityByIdSpecification(string charityId)
    : BaseSpecifications<Charity>(charity => charity.Id == charityId);
