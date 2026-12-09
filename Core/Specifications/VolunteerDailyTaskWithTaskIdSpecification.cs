using Core.Entities;
using System.Linq.Expressions;

namespace Core.Specifications;

/// <summary>
/// Specification for retrieving VolunteerDailyTask entities by daily task ID
/// </summary>
public class VolunteerDailyTaskWithTaskIdSpecification : BaseSpecifications<VolunteerDailyTask>
{
    /// <summary>
    /// Creates a specification for retrieving volunteer daily tasks for a specific task ID
    /// </summary>
    /// <param name="taskId">The ID of the daily task</param>
    public VolunteerDailyTaskWithTaskIdSpecification(int taskId)
        : base(vdt => vdt.DailyTaskId == taskId)
    {
        Includes.Add(vdt => vdt.Volunteer);
    }
}