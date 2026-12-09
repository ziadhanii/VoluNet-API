using Core.Entities;
namespace Core.Specifications;

public class TopVolunteersSpecification : BaseSpecifications<Volunteer>
{
    public TopVolunteersSpecification(int topCount)
    {
        AddOrderByDescending(v => v.TotalVolunteerHours); 
        ApplyPagination(0, topCount);
    }
}
