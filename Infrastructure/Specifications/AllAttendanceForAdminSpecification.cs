namespace Infrastructure.Specifications;

public class AllAttendanceForAdminSpecification : BaseSpecifications<Attendance>
{
    public AllAttendanceForAdminSpecification() : base(a => true)
    {
        IgnoreQueryFilters = true;
    }
}
