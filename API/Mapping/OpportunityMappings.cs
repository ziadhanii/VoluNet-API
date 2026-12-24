namespace API.Mapping;

public static class OpportunityMappings
{
    public static void Configure(TypeAdapterConfig config)
    {
        config.NewConfig<CreateOpportunityRequest, Opportunity>()
            .Map(destination => destination.CreatedAt, _ => DateTime.UtcNow)
            .Ignore(destination => destination.PictureUrl!)
            .Ignore(destination => destination.CharityId)
            .Ignore(destination => destination.Charity);

        config.NewConfig<UpdateOpportunityRequest, Opportunity>()
            .IgnoreNullValues(true)
            .Ignore(destination => destination.PictureUrl!);

        config.NewConfig<Opportunity, OpportunityResponse>()
            .Map(destination => destination.CharityName, source => source.Charity.User.FullName)
            .Map(destination => destination.VolunteerCount, source => source.ApprovedVolunteerCount);
    }
}
