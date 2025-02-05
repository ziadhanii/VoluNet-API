namespace API.Helpers.PictureResolver;


public class PictureUrlResolverForVolunteerOpportunity : PictureUrlResolverBase<VolunteerInOpportunity, VolunteerOpportunityToReturnDto>
{
    public PictureUrlResolverForVolunteerOpportunity(IConfiguration configuration) : base(configuration) { }

    protected override string GetPictureUrlFromSource(VolunteerInOpportunity source)
    {
        return source.Opportunity?.PictureUrl;
    }
}

