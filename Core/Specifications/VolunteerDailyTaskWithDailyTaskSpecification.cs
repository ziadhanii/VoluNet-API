using Core.Entities;
using System.Linq.Expressions;

namespace Core.Specifications;

public class VolunteerDailyTaskWithDailyTaskSpecification : BaseSpecifications<VolunteerDailyTask>
{
    
    
    
    
    
    public VolunteerDailyTaskWithDailyTaskSpecification(string volunteerId, bool? isCompleted = null)
        : base(vdt => vdt.VolunteerId == volunteerId && 
                      (!isCompleted.HasValue || vdt.IsCompleted == isCompleted.Value))
    {
        Includes.Add(vdt => vdt.DailyTask);
        AddOrderByDescending(vdt => vdt.CompletedAt);
    }

    
    
    
    
    
    public VolunteerDailyTaskWithDailyTaskSpecification(string volunteerId, int taskId)
        : base(vdt => vdt.VolunteerId == volunteerId && vdt.DailyTaskId == taskId)
    {
        Includes.Add(vdt => vdt.DailyTask);
    }
}