namespace API.Helpers.PictureResolver;

public class VolunteerPictureUrlResolver : PictureUrlResolverBase<VolunteerInOpportunity, VolunteerOpportunityToReturnDto>
{
    public VolunteerPictureUrlResolver(IConfiguration configuration) : base(configuration) { }
    protected override string GetPictureUrlFromSource(VolunteerInOpportunity source)
    {
        return source.Volunteer?.PictureUrl ?? string.Empty;
    }
}
