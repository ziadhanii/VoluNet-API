namespace API.Mapping;

public static class CharityMappings
{
    public static void Configure(TypeAdapterConfig config)
    {
        config.NewConfig<Charity, CharityProfileResponse>()
            .Map(destination => destination.FullName, source => source.User.FullName)
            .Map(destination => destination.UserName, source => source.User.UserName)
            .Map(destination => destination.Email, source => source.User.Email)
            .Map(destination => destination.PhoneNumber, source => source.User.PhoneNumber)
            .Map(destination => destination.Address, source => source.User.Address)
            .Map(destination => destination.Description, source => source.User.Description);

        config.NewConfig<UpdateCharityProfileRequest, Charity>()
            .IgnoreNullValues(true);

        config.NewConfig<UpdateCharityProfileRequest, AppUser>()
            .IgnoreNullValues(true)
            .Ignore(destination => destination.PictureUrl!);

        config.NewConfig<Charity, CharityResponse>()
            .Map(destination => destination.Id, source => source.Id)
            .Map(destination => destination.FullName, source => source.User.FullName)
            .Map(destination => destination.Description, source => source.User.Description);
    }
}
