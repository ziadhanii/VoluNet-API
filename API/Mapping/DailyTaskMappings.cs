namespace API.Mapping;

public static class DailyTaskMappings
{
    public static void Configure(TypeAdapterConfig config)
    {
        config.NewConfig<DailyTask, DailyTaskResponse>()
            .Ignore(destination => destination.IsCompletedByCurrentUser);
    }
}
