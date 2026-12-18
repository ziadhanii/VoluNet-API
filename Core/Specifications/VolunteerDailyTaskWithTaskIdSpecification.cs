using Core.Entities;
using System.Linq.Expressions;

namespace Core.Specifications;

public class VolunteerDailyTaskWithTaskIdSpecification : BaseSpecifications<VolunteerDailyTask>
{
    
    
    
    
    public VolunteerDailyTaskWithTaskIdSpecification(int taskId)
        : base(vdt => vdt.DailyTaskId == taskId)
    {
        Includes.Add(vdt => vdt.Volunteer);
    }
}