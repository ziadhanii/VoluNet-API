using API.DTOs.Charity;
using API.DTOs.Reward;
using API.DTOs.Volunteer;
using API.Helpers.PictureResolver;
using Core.DTOs;

namespace API.Helpers.Mapping;

public static class MappingConfig
{
    public static void Configure(TypeAdapterConfig config, IConfiguration configuration)
    {
        config.NewConfig<CreateOpportunityDto, Opportunity>()
            .Map(d => d.CreatedAt, _ => DateTime.UtcNow)
            .Ignore(d => d.PictureUrl!)
            .Ignore(d => d.CharityId)
            .Ignore(d => d.Charity);

        config.NewConfig<UpdateOpportunityDto, Opportunity>()
            .IgnoreNullValues(true)
            .Ignore(d => d.PictureUrl!);

        config.NewConfig<Opportunity, OpportunityToReturnDto>()
            .Map(d => d.CharityName, s => s.Charity.FullName)
            .Map(d => d.PictureUrl, s => PictureUrlHelper.Resolve(configuration, s.PictureUrl))
            .Map(d => d.VolunteerCount, s => s.ApprovedVolunteerCount);

        config.NewConfig<Charity, CharityProfileToReturnDto>()
            .Map(d => d.PictureUrl, s => PictureUrlHelper.Resolve(configuration, s.PictureUrl));

        config.NewConfig<Volunteer, VolunteerProfileToReturnDto>()
            .Map(d => d.PictureUrl, s => PictureUrlHelper.Resolve(configuration, s.PictureUrl));

        config.NewConfig<UpdateVolunteerProfile, Volunteer>()
            .IgnoreNullValues(true)
            .Ignore(d => d.PictureUrl!);

        config.NewConfig<UpdateCharityProfile, Charity>()
            .IgnoreNullValues(true)
            .Ignore(d => d.PictureUrl!);

        config.NewConfig<VolunteerInOpportunity, OpportunityApplicationDto>()
            .Map(d => d.OpportunityTitle, s => s.Opportunity.Title)
            .Map(d => d.PictureUrl, s => PictureUrlHelper.Resolve(configuration, s.Opportunity.PictureUrl))
            .Map(d => d.Status, s => s.Status.ToString())
            .Map(d => d.Rating, s => s.Rating);

        config.NewConfig<VolunteerInOpportunity, VolunteerOpportunityToReturnDto>()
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

        config.NewConfig<Charity, CharityDto>()
            .Map(d => d.Id, s => s.Id)
            .Map(d => d.FullName, s => s.FullName)
            .Map(d => d.Description, s => s.Description)
            .Map(d => d.PictureUrl, s => PictureUrlHelper.Resolve(configuration, s.PictureUrl));

        config.NewConfig<DailyTask, DailyTaskToReturnDto>()
            .Map(d => d.PictureUrl, s => PictureUrlHelper.Resolve(configuration, s.PictureUrl))
            .Ignore(d => d.IsCompletedByCurrentUser);

        config.NewConfig<CreateDailyTaskDto, DailyTask>()
            .Ignore(d => d.PictureUrl!);

        config.NewConfig<UpdateDailyTaskDto, DailyTask>()
            .IgnoreNullValues(true)
            .Ignore(d => d.PictureUrl!);

        config.NewConfig<Volunteer, VolunteerHoursDto>()
            .Map(d => d.PictureUrl, s => PictureUrlHelper.Resolve(configuration, s.PictureUrl))
            .Map(d => d.Hours, s => s.TotalVolunteerHours);

        config.NewConfig<Reward, RewardDto>()
            .Map(d => d.ImageUrl, s => PictureUrlHelper.Resolve(configuration, s.PictureUrl));

        config.NewConfig<CreateRewardDto, Reward>()
            .Map(d => d.CreatedAt, _ => DateTime.UtcNow)
            .Ignore(d => d.VolunteerRewards);

        config.NewConfig<UpdateRewardDto, Reward>()
            .Ignore(d => d.CreatedAt)
            .Ignore(d => d.VolunteerRewards);

        config.NewConfig<VolunteerReward, VolunteerRewardDto>()
            .Map(d => d.RewardName, s => s.Reward.Name)
            .Map(d => d.Description, s => s.Reward.Description)
            .Map(d => d.PictureUrl, s => PictureUrlHelper.Resolve(configuration, s.Reward.PictureUrl));

        config.NewConfig<Volunteer, VolunteerResponse>()
            .Map(d => d.PictureUrl, s => PictureUrlHelper.Resolve(configuration, s.PictureUrl))
            .Map(d => d.VolunteerHours, s => s.TotalVolunteerHours);
    }
}
