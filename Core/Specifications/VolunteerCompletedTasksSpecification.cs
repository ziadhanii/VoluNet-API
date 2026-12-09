using System.Linq.Expressions;
using Core.Entities;

namespace Core.Specifications;

public class VolunteerCompletedTasksSpecification : BaseSpecifications<VolunteerDailyTask>
{
    public VolunteerCompletedTasksSpecification(string volunteerId, bool isCompleted = true) 
        : base(vdt => vdt.VolunteerId == volunteerId && vdt.IsCompleted == isCompleted)
    {
    }
}
