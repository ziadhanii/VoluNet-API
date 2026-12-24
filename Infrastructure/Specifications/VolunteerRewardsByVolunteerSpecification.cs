namespace Infrastructure.Specifications;

public class VolunteerRewardsByVolunteerSpecification(string volunteerId)
    : BaseSpecifications<VolunteerReward>(volunteerReward => volunteerReward.VolunteerId == volunteerId);
