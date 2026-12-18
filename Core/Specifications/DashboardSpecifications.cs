using Core.Entities;
using Core.Enums;

namespace Core.Specifications;

public class CharityDashboardSpecification : BaseSpecifications<VolunteerInOpportunity>
{
    public CharityDashboardSpecification(string charityId)
        : base(a => a.Opportunity.CharityId == charityId)
    {
        Includes.Add(a => a.Opportunity);
        Includes.Add(a => a.Volunteer);
    }
}

public class MonthlyActivitiesSpecification : BaseSpecifications<VolunteerInOpportunity>
{
    public MonthlyActivitiesSpecification(string charityId, int year)
        : base(a => a.Opportunity.CharityId == charityId && a.ApplicationDate.Year == year)
    {
        Includes.Add(a => a.Opportunity);
    }
}

public class OpportunityStatusSpecification : BaseSpecifications<Opportunity>
{
    public OpportunityStatusSpecification(string charityId)
        : base(o => o.CharityId == charityId)
    {
    }
}

public class TopCharitiesSpecification : BaseSpecifications<VolunteerInOpportunity>
{
    public TopCharitiesSpecification()
    {
        Includes.Add(a => a.Opportunity);
        Includes.Add(a => a.Volunteer);
        Includes.Add(a => a.Opportunity.Charity);
    }
}

public class MonthlyStatsSpecification : BaseSpecifications<VolunteerInOpportunity>
{
    public MonthlyStatsSpecification(int year)
        : base(a => a.ApplicationDate.Year == year)
    {
        Includes.Add(a => a.Opportunity);
        Includes.Add(a => a.Volunteer);
        Includes.Add(a => a.Opportunity.Charity);
    }
}

public class CategoryDistributionSpecification : BaseSpecifications<Opportunity>
{
    public CategoryDistributionSpecification()
    {
    }
}

public class ActiveCharitiesSpecification : BaseSpecifications<Charity>
{
    public ActiveCharitiesSpecification()
        : base(c => c.User.EmailConfirmed)
    {
    }
}

public class ActiveVolunteersSpecification : BaseSpecifications<Volunteer>
{
    public ActiveVolunteersSpecification()
        : base(v => v.User.EmailConfirmed)
    {
    }
}

public class ActiveOpportunitiesSpecification : BaseSpecifications<Opportunity>
{
    public ActiveOpportunitiesSpecification()
        : base(o => o.EndDate >= DateOnly.FromDateTime(DateTime.Now))
    {
    }
}

public class ApprovedApplicationsSpecification : BaseSpecifications<VolunteerInOpportunity>
{
    public ApprovedApplicationsSpecification()
        : base(a => a.Status == VolunteerOpportunityStatus.Approved)
    {
        Includes.Add(a => a.Opportunity);
    }
}

public class CharityOpportunitiesSpecification : BaseSpecifications<Opportunity>
{
    public CharityOpportunitiesSpecification(string charityId)
        : base(o => o.CharityId == charityId)
    {
    }
}

public class CharityActiveOpportunitiesSpecification : BaseSpecifications<Opportunity>
{
    public CharityActiveOpportunitiesSpecification(string charityId)
        : base(o => o.CharityId == charityId && o.EndDate >= DateOnly.FromDateTime(DateTime.Now))
    {
    }
}