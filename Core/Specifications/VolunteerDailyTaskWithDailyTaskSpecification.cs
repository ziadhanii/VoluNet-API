using Core.Entities;
using System.Linq.Expressions;

namespace Core.Specifications;

/// <summary>
/// Specification for retrieving VolunteerDailyTask entities with their associated DailyTask entities
/// </summary>
public class VolunteerDailyTaskWithDailyTaskSpecification : BaseSpecifications<VolunteerDailyTask>
{
    /// <summary>
    /// Creates a specification for retrieving volunteer daily tasks with their associated daily tasks
    /// </summary>
    /// <param name="volunteerId">The ID of the volunteer</param>
    /// <param name="isCompleted">Filter by completion status</param>
    public VolunteerDailyTaskWithDailyTaskSpecification(string volunteerId, bool? isCompleted = null)
        : base(vdt => vdt.VolunteerId == volunteerId && 
                      (!isCompleted.HasValue || vdt.IsCompleted == isCompleted.Value))
    {
        Includes.Add(vdt => vdt.DailyTask);
        AddOrderByDescending(vdt => vdt.CompletedAt);
    }

    /// <summary>
    /// Creates a specification for retrieving a specific volunteer-task relationship
    /// </summary>
    /// <param name="volunteerId">The volunteer ID</param>
    /// <param name="taskId">The task ID</param>
    public VolunteerDailyTaskWithDailyTaskSpecification(string volunteerId, int taskId)
        : base(vdt => vdt.VolunteerId == volunteerId && vdt.DailyTaskId == taskId)
    {
        Includes.Add(vdt => vdt.DailyTask);
    }
}