namespace API.Helpers.PictureResolver;

public class
    PictureUrlResolverForOpportunityApplication : PictureUrlResolverBase<VolunteerInOpportunity,
    OpportunityApplicationDto>
{
    public PictureUrlResolverForOpportunityApplication(IConfiguration configuration) : base(configuration)
    {
    }

    protected override string GetPictureUrlFromSource(VolunteerInOpportunity source)
    {
        return source.Opportunity?.PictureUrl;
    }
}