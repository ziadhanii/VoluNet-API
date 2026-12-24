namespace API.Mapping;

public static class DailyTaskMappings
{
    public static void Configure(TypeAdapterConfig config)
    {
        config.NewConfig<DailyTask, DailyTaskResponse>()
            .Ignore(destination => destination.IsCompletedByCurrentUser);

        config.NewConfig<CreateDailyTaskRequest, DailyTask>()
            .Ignore(destination => destination.PictureUrl!);

        config.NewConfig<UpdateDailyTaskRequest, DailyTask>()
            .IgnoreNullValues(true)
            .Ignore(destination => destination.PictureUrl!);
    }
}
