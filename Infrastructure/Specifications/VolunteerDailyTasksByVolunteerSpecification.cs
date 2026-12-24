namespace Infrastructure.Specifications;

public class VolunteerDailyTasksByVolunteerSpecification(string volunteerId)
    : BaseSpecifications<VolunteerDailyTask>(volunteerDailyTask => volunteerDailyTask.VolunteerId == volunteerId);
