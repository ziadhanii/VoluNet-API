using Core.DTOs.Charity;
using Core.DTOs.Reward;
using Core.DTOs.Volunteer;
using Core.DTOs.Attendance;
using Core.DTOs.Auth;
using Core.DTOs.Notification;

namespace API.Mapping;

public static class MappingConfig
{
    public static void Configure(TypeAdapterConfig config, IImageUrlResolver images)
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
            .Map(d => d.CharityName, s => s.Charity.User.FullName)
            .Map(d => d.PictureUrl, s => images.Resolve(s.PictureUrl))
            .Map(d => d.VolunteerCount, s => s.ApprovedVolunteerCount);

        config.NewConfig<Charity, CharityProfileResponse>()
            .Map(d => d.FullName, s => s.User.FullName)
            .Map(d => d.UserName, s => s.User.UserName)
            .Map(d => d.Email, s => s.User.Email)
            .Map(d => d.PhoneNumber, s => s.User.PhoneNumber)
            .Map(d => d.Address, s => s.User.Address)
            .Map(d => d.Description, s => s.User.Description)
            .Map(d => d.PictureUrl, s => images.Resolve(s.User.PictureUrl));

        config.NewConfig<Volunteer, VolunteerProfileResponse>()
            .Map(d => d.FullName, s => s.User.FullName)
            .Map(d => d.UserName, s => s.User.UserName)
            .Map(d => d.Email, s => s.User.Email)
            .Map(d => d.PhoneNumber, s => s.User.PhoneNumber)
            .Map(d => d.Address, s => s.User.Address)
            .Map(d => d.Description, s => s.User.Description)
            .Map(d => d.PictureUrl, s => images.Resolve(s.User.PictureUrl));

        config.NewConfig<UpdateVolunteerProfileRequest, Volunteer>()
            .IgnoreNullValues(true);

        config.NewConfig<UpdateVolunteerProfileRequest, AppUser>()
            .IgnoreNullValues(true)
            .Ignore(d => d.PictureUrl!);

        config.NewConfig<UpdateCharityProfileRequest, Charity>()
            .IgnoreNullValues(true);

        config.NewConfig<UpdateCharityProfileRequest, AppUser>()
            .IgnoreNullValues(true)
            .Ignore(d => d.PictureUrl!);

        config.NewConfig<VolunteerInOpportunity, OpportunityApplicationResponse>()
            .Map(d => d.OpportunityTitle, s => s.Opportunity.Title)
            .Map(d => d.PictureUrl, s => images.Resolve(s.Opportunity.PictureUrl))
            .Map(d => d.Status, s => s.Status.ToString())
            .Map(d => d.Rating, s => s.Rating);

        config.NewConfig<VolunteerInOpportunity, VolunteerOpportunityResponse>()
            .Map(d => d.Status, s => s.Status.ToString())
            .Map(d => d.OpportunityName, s => s.Opportunity.Title)
            .Map(d => d.ApplicationDate, s => s.ApplicationDate)
            .Map(d => d.VolunteerName, s => s.Volunteer.User.FullName)
            .Map(d => d.TotalVolunteerCount, s => s.Opportunity.TotalVolunteerCount)
            .Map(d => d.ApprovedVolunteerCount, s => s.Opportunity.ApprovedVolunteerCount)
            .Map(d => d.VolunteerEmail, s => s.Volunteer.User.Email)
            .Map(d => d.VolunteerPhone, s => s.Volunteer.User.PhoneNumber)
            .Map(d => d.VolunteerId, s => s.VolunteerId)
            .Map(d => d.PictureUrl, s => images.Resolve(s.Opportunity.PictureUrl))
            .Map(d => d.VolunteerPictureUrl, s => images.Resolve(s.Volunteer.User.PictureUrl))
            .Map(d => d.RejectionReason, s => s.Status == VolunteerOpportunityStatus.Rejected ? s.RejectionReason : "لا يوجد")
            .Map(d => d.Rating, s => s.Rating);

        config.NewConfig<Charity, CharityResponse>()
            .Map(d => d.Id, s => s.Id)
            .Map(d => d.FullName, s => s.User.FullName)
            .Map(d => d.Description, s => s.User.Description)
            .Map(d => d.PictureUrl, s => images.Resolve(s.User.PictureUrl));

        config.NewConfig<DailyTask, DailyTaskResponse>()
            .Map(d => d.PictureUrl, s => images.Resolve(s.PictureUrl))
            .Ignore(d => d.IsCompletedByCurrentUser);

        config.NewConfig<CreateDailyTaskRequest, DailyTask>()
            .Ignore(d => d.PictureUrl!);

        config.NewConfig<UpdateDailyTaskRequest, DailyTask>()
            .IgnoreNullValues(true)
            .Ignore(d => d.PictureUrl!);

        config.NewConfig<Volunteer, VolunteerHoursResponse>()
            .Map(d => d.FullName, s => s.User.FullName)
            .Map(d => d.PictureUrl, s => images.Resolve(s.User.PictureUrl))
            .Map(d => d.Hours, s => s.TotalVolunteerHours);

        config.NewConfig<Reward, RewardResponse>()
            .Map(d => d.ImageUrl, s => images.Resolve(s.PictureUrl));

        config.NewConfig<CreateRewardRequest, Reward>()
            .Map(d => d.CreatedAt, _ => DateTime.UtcNow)
            .Ignore(d => d.VolunteerRewards);

        config.NewConfig<UpdateRewardRequest, Reward>()
            .Ignore(d => d.CreatedAt)
            .Ignore(d => d.VolunteerRewards);

        config.NewConfig<VolunteerReward, VolunteerRewardResponse>()
            .Map(d => d.RewardName, s => s.Reward.Name)
            .Map(d => d.Description, s => s.Reward.Description)
            .Map(d => d.PictureUrl, s => images.Resolve(s.Reward.PictureUrl));

        config.NewConfig<Volunteer, VolunteerResponse>()
            .Map(d => d.FullName, s => s.User.FullName)
            .Map(d => d.Email, s => s.User.Email)
            .Map(d => d.PhoneNumber, s => s.User.PhoneNumber)
            .Map(d => d.PictureUrl, s => images.Resolve(s.User.PictureUrl))
            .Map(d => d.VolunteerHours, s => s.TotalVolunteerHours);

        config.NewConfig<RegisterVolunteerRequest, AppUser>()
            .Map(d => d.FullName, s => s.DisplayName)
            .Map(d => d.UserName, s => s.Email.Split('@')[0]);

        config.NewConfig<RegisterCharityRequest, AppUser>()
            .Map(d => d.FullName, s => s.CharityName)
            .Map(d => d.UserName, s => s.Email.Split('@')[0]);

        config.NewConfig<Attendance, AttendanceDto>()
            .Map(d => d.VolunteerName, s => s.Volunteer.User.FullName)
            .Map(d => d.CharityName, s => s.Charity.User.FullName)
            .Map(d => d.Notes, s => s.Notes ?? string.Empty)
            .Map(d => d.Duration, s => s.CheckOutTime.HasValue ? s.CheckOutTime.Value - s.CheckInTime : (TimeSpan?)null)
            .Map(d => d.IsActive, s => s.CheckOutTime == null)
            .Map(d => d.Status, s => s.CheckOutTime == null ? "Active" : "Completed");

        config.NewConfig<Notification, NotificationResponse>()
            .Map(d => d.SenderPictureUrl, s => images.Resolve(s.SenderPictureUrl));
    }
}
