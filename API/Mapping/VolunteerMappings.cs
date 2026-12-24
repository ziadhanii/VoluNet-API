namespace API.Mapping;

public static class VolunteerMappings
{
    public static void Configure(TypeAdapterConfig config)
    {
        config.NewConfig<Volunteer, VolunteerProfileResponse>()
            .Map(destination => destination.FullName, source => source.User.FullName)
            .Map(destination => destination.UserName, source => source.User.UserName)
            .Map(destination => destination.Email, source => source.User.Email)
            .Map(destination => destination.PhoneNumber, source => source.User.PhoneNumber)
            .Map(destination => destination.Address, source => source.User.Address)
            .Map(destination => destination.Description, source => source.User.Description);

        config.NewConfig<UpdateVolunteerProfileRequest, Volunteer>()
            .IgnoreNullValues(true);

        config.NewConfig<UpdateVolunteerProfileRequest, AppUser>()
            .IgnoreNullValues(true)
            .Ignore(destination => destination.PictureUrl!);

        config.NewConfig<Volunteer, VolunteerHoursResponse>()
            .Map(destination => destination.FullName, source => source.User.FullName)
            .Map(destination => destination.Hours, source => source.TotalVolunteerHours);

        config.NewConfig<Volunteer, VolunteerResponse>()
            .Map(destination => destination.FullName, source => source.User.FullName)
            .Map(destination => destination.Email, source => source.User.Email)
            .Map(destination => destination.PhoneNumber, source => source.User.PhoneNumber)
            .Map(destination => destination.VolunteerHours, source => source.TotalVolunteerHours);
    }
}
