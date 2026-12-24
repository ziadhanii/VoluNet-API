namespace API.Mapping;

public static class AuthMappings
{
    public static void Configure(TypeAdapterConfig config)
    {
        config.NewConfig<RegisterVolunteerRequest, AppUser>()
            .Map(destination => destination.FullName, source => source.DisplayName)
            .Map(destination => destination.UserName, source => source.Email.Split('@')[0]);

        config.NewConfig<RegisterCharityRequest, AppUser>()
            .Map(destination => destination.FullName, source => source.CharityName)
            .Map(destination => destination.UserName, source => source.Email.Split('@')[0]);
    }
}
