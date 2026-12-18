namespace Infrastructure.Specifications;

public class VolunteerDailyTaskByVolunteerAndTaskSpecification(string volunteerId, int dailyTaskId)
    : BaseSpecifications<VolunteerDailyTask>(vdt =>
        vdt.VolunteerId == volunteerId && vdt.DailyTaskId == dailyTaskId);
