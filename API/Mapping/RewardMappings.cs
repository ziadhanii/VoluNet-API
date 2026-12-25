namespace API.Mapping;

public static class RewardMappings
{
    public static void Configure(TypeAdapterConfig config)
    {
        config.NewConfig<Reward, RewardResponse>()
            .Map(destination => destination.ImageUrl, source => source.PictureUrl);

        config.NewConfig<VolunteerReward, VolunteerRewardResponse>()
            .Map(destination => destination.RewardName, source => source.Reward.Name)
            .Map(destination => destination.Description, source => source.Reward.Description)
            .Map(destination => destination.PictureUrl, source => source.Reward.PictureUrl);
    }
}
