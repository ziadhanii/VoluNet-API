namespace API.Mapping;

public static class MappingConfig
{
    public static void Configure(TypeAdapterConfig config)
    {
        AuthMappings.Configure(config);
        OpportunityMappings.Configure(config);
        ApplicationMappings.Configure(config);
        CharityMappings.Configure(config);
        VolunteerMappings.Configure(config);
        DailyTaskMappings.Configure(config);
        RewardMappings.Configure(config);
        AttendanceMappings.Configure(config);
        NotificationMappings.Configure(config);
    }
}
