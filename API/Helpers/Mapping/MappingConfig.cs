using Core.DTOs.Charity;
using Core.DTOs.Reward;
using Core.DTOs.Volunteer;
using API.Helpers.PictureResolver;
using Core.DTOs.Attendance;

namespace API.Helpers.Mapping;

public static class MappingConfig
{
    public static void Configure(TypeAdapterConfig config, IConfiguration configuration)
    {
        config.NewConfig<CreateOpportunityRequest, Opportunity>()
            .Map(d => d.CreatedAt, _ => DateTime.UtcNow)
            .Ignore(d => d.PictureUrl!)
            .Ignore(d => d.CharityId)
            .Ignore(d => d.Charity);

        config.NewConfig<UpdateOpportunityRequest, Opportunity>()
            .IgnoreNullValues(true)
            .Ignore(d => d.PictureUrl!);

        config.NewConfig<Opportunity, OpportunityResponse>()
            .Map(d => d.CharityName, s => s.Charity.FullName)
            .Map(d => d.PictureUrl, s => PictureUrlHelper.Resolve(configuration, s.PictureUrl))
            .Map(d => d.VolunteerCount, s => s.ApprovedVolunteerCount);

        config.NewConfig<Charity, CharityProfileResponse>()
            .Map(d => d.PictureUrl, s => PictureUrlHelper.Resolve(configuration, s.PictureUrl));

        config.NewConfig<Volunteer, VolunteerProfileResponse>()
            .Map(d => d.PictureUrl, s => PictureUrlHelper.Resolve(configuration, s.PictureUrl));

        config.NewConfig<UpdateVolunteerProfileRequest, Volunteer>()
            .IgnoreNullValues(true)
            .Ignore(d => d.PictureUrl!);

        config.NewConfig<UpdateCharityProfileRequest, Charity>()
            .IgnoreNullValues(true)
            .Ignore(d => d.PictureUrl!);

        config.NewConfig<VolunteerInOpportunity, OpportunityApplicationResponse>()
            .Map(d => d.OpportunityTitle, s => s.Opportunity.Title)
            .Map(d => d.PictureUrl, s => PictureUrlHelper.Resolve(configuration, s.Opportunity.PictureUrl))
            .Map(d => d.Status, s => s.Status.ToString())
            .Map(d => d.Rating, s => s.Rating);

        config.NewConfig<VolunteerInOpportunity, VolunteerOpportunityResponse>()
            .Map(d => d.Status, s => s.Status.ToString())
            .Map(d => d.OpportunityName, s => s.Opportunity.Title)
            .Map(d => d.ApplicationDate, s => s.ApplicationDate)
            .Map(d => d.VolunteerName, s => s.Volunteer.FullName)
            .Map(d => d.TotalVolunteerCount, s => s.Opportunity.TotalVolunteerCount)
            .Map(d => d.ApprovedVolunteerCount, s => s.Opportunity.ApprovedVolunteerCount)
            .Map(d => d.VolunteerEmail, s => s.Volunteer.Email)
            .Map(d => d.VolunteerPhone, s => s.Volunteer.PhoneNumber)
            .Map(d => d.VolunteerId, s => s.VolunteerId)
            .Map(d => d.PictureUrl, s => PictureUrlHelper.Resolve(configuration, s.Opportunity.PictureUrl))
            .Map(d => d.VolunteerPictureUrl, s => PictureUrlHelper.Resolve(configuration, s.Volunteer.PictureUrl))
            .Map(d => d.RejectionReason, s => s.Status == VolunteerOpportunityStatus.Rejected ? s.RejectionReason : "لا يوجد")
            .Map(d => d.Rating, s => s.Rating);

        config.NewConfig<Charity, CharityResponse>()
            .Map(d => d.Id, s => s.Id)
            .Map(d => d.FullName, s => s.FullName)
            .Map(d => d.Description, s => s.Description)
            .Map(d => d.PictureUrl, s => PictureUrlHelper.Resolve(configuration, s.PictureUrl));

        config.NewConfig<DailyTask, DailyTaskResponse>()
            .Map(d => d.PictureUrl, s => PictureUrlHelper.Resolve(configuration, s.PictureUrl))
            .Ignore(d => d.IsCompletedByCurrentUser);

        config.NewConfig<CreateDailyTaskRequest, DailyTask>()
            .Ignore(d => d.PictureUrl!);

        config.NewConfig<UpdateDailyTaskRequest, DailyTask>()
            .IgnoreNullValues(true)
            .Ignore(d => d.PictureUrl!);

        config.NewConfig<Volunteer, VolunteerHoursResponse>()
            .Map(d => d.PictureUrl, s => PictureUrlHelper.Resolve(configuration, s.PictureUrl))
            .Map(d => d.Hours, s => s.TotalVolunteerHours);

        config.NewConfig<Reward, RewardResponse>()
            .Map(d => d.ImageUrl, s => PictureUrlHelper.Resolve(configuration, s.PictureUrl));

        config.NewConfig<CreateRewardRequest, Reward>()
            .Map(d => d.CreatedAt, _ => DateTime.UtcNow)
            .Ignore(d => d.VolunteerRewards);

        config.NewConfig<UpdateRewardRequest, Reward>()
            .Ignore(d => d.CreatedAt)
            .Ignore(d => d.VolunteerRewards);

        config.NewConfig<VolunteerReward, VolunteerRewardResponse>()
            .Map(d => d.RewardName, s => s.Reward.Name)
            .Map(d => d.Description, s => s.Reward.Description)
            .Map(d => d.PictureUrl, s => PictureUrlHelper.Resolve(configuration, s.Reward.PictureUrl));

        config.NewConfig<Volunteer, VolunteerResponse>()
            .Map(d => d.PictureUrl, s => PictureUrlHelper.Resolve(configuration, s.PictureUrl))
            .Map(d => d.VolunteerHours, s => s.TotalVolunteerHours);
    }
}
