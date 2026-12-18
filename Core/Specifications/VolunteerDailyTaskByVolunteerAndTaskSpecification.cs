namespace Core.Specifications;

/// <summary>
/// The record that says whether a volunteer completed one daily task.
/// </summary>
public class VolunteerDailyTaskByVolunteerAndTaskSpecification(string volunteerId, int dailyTaskId)
    : BaseSpecifications<VolunteerDailyTask>(vdt =>
        vdt.VolunteerId == volunteerId && vdt.DailyTaskId == dailyTaskId);
