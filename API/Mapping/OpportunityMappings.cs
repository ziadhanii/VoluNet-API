namespace API.Mapping;

public static class OpportunityMappings
{
    public static void Configure(TypeAdapterConfig config)
    {
        config.NewConfig<Opportunity, OpportunityResponse>()
            .Map(destination => destination.CharityName, source => source.Charity.User.FullName)
            .Map(destination => destination.VolunteerCount, source => source.ApprovedVolunteerCount);
    }
}
