using API.DTOs.Charity;
using API.DTOs.Reward;
using API.Helpers.PictureResolver;
using Core.DTOs;
using Infrastructure.Services;

namespace API.Helpers.Mapping;

public class MappingProfiles : Profile
{
    public MappingProfiles()
    {
        // Mapping for CreateOpportunityDto to Opportunity
        CreateMap<CreateOpportunityDto, Opportunity>()
            .ForMember(d => d.CreatedAt, o => o.MapFrom(_ => DateTime.UtcNow))
            .ForMember(d => d.PictureUrl, o => o.Ignore())
            .ForMember(d => d.CharityId, o => o.Ignore())
            .ForMember(d => d.Charity, o => o.Ignore());

        // Mapping for UpdateOpportunityDto to Opportunity
        CreateMap<UpdateOpportunityDto, Opportunity>()
            .ForMember(o => o.StartDate, opt => opt.MapFrom((src, dest) => src.StartDate ?? dest.StartDate))
            .ForMember(o => o.EndDate, opt => opt.MapFrom((src, dest) => src.EndDate ?? dest.EndDate))
            .ForMember(o => o.MaxVolunteers,
                opt => opt.MapFrom((src, dest) =>
                    src.MaxVolunteers.HasValue ? src.MaxVolunteers.Value : dest.MaxVolunteers))
            .ForMember(o => o.TotalHours,
                opt => opt.MapFrom((src, dest) => src.TotalHours.HasValue ? src.TotalHours.Value : dest.TotalHours))
            .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));        // Mapping for Opportunity to OpportunityToReturnDto
        CreateMap<Opportunity, OpportunityToReturnDto>()
            .ForMember(d => d.CharityName, opt => opt.MapFrom(src => src.Charity.FullName))
            .ForMember(d => d.PictureUrl, o => o.MapFrom<PictureUrlResolver<Opportunity, OpportunityToReturnDto>>())
            .ForMember(d => d.VolunteerCount, o => o.MapFrom(src => src.ApprovedVolunteerCount));

        // Mapping for Charity to CharityProfileToReturnDto
        CreateMap<Charity, CharityProfileToReturnDto>()
            .ForMember(dest => dest.PictureUrl,
                opt => opt.MapFrom<PictureUrlResolver<Charity, CharityProfileToReturnDto>>());

        // Mapping for Volunteer to VolunteerProfileToReturnDto
        CreateMap<Volunteer, VolunteerProfileToReturnDto>()
            .ForMember(dest => dest.PictureUrl,
                opt => opt.MapFrom<PictureUrlResolver<Volunteer, VolunteerProfileToReturnDto>>());

        // Mapping for UpdateVolunteerProfile to Volunteer
        CreateMap<UpdateVolunteerProfile, Volunteer>()
            .ForMember(dest => dest.PictureUrl, opt => opt.Ignore())
            .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

        // Mapping for UpdateCharityProfile to Charity
        CreateMap<UpdateCharityProfile, Charity>()
            .ForMember(dest => dest.PictureUrl, opt => opt.Ignore())
            .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null)); CreateMap<VolunteerInOpportunity, OpportunityApplicationDto>()
            .ForMember(dest => dest.OpportunityTitle, opt => opt.MapFrom(src => src.Opportunity.Title))
            .ForMember(dest => dest.PictureUrl, opt => opt.MapFrom<PictureUrlResolverForOpportunityApplication>())
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()))
            .ForMember(dest => dest.Rating, opt => opt.MapFrom(src => src.Rating)); CreateMap<VolunteerInOpportunity, VolunteerOpportunityToReturnDto>()
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()))
            .ForMember(dest => dest.OpportunityName, opt => opt.MapFrom(src => src.Opportunity.Title))
            .ForMember(dest => dest.ApplicationDate, opt => opt.MapFrom(src => src.ApplicationDate))
            .ForMember(dest => dest.VolunteerName, opt => opt.MapFrom(src => src.Volunteer.FullName))
            .ForMember(dest => dest.TotalVolunteerCount, opt => opt.MapFrom(src => src.Opportunity.TotalVolunteerCount))
            .ForMember(dest => dest.ApprovedVolunteerCount,
                opt => opt.MapFrom(src => src.Opportunity.ApprovedVolunteerCount))
            .ForMember(dest => dest.VolunteerEmail, opt => opt.MapFrom(src => src.Volunteer.Email))
            .ForMember(dest => dest.VolunteerPhone, opt => opt.MapFrom(src => src.Volunteer.PhoneNumber))
            .ForMember(dest => dest.VolunteerId, opt => opt.MapFrom(src => src.VolunteerId))
            .ForMember(dest => dest.PictureUrl, opt => opt.MapFrom<PictureUrlResolverForVolunteerOpportunity>())
            .ForMember(dest => dest.VolunteerPictureUrl, opt => opt.MapFrom<VolunteerPictureUrlResolver>())
            .ForMember(dest => dest.RejectionReason, opt => opt.MapFrom(
                src => src.Status == VolunteerOpportunityStatus.Rejected
                    ? src.RejectionReason
                    : "لا يوجد"))
            .ForMember(dest => dest.Rating, opt => opt.MapFrom(src => src.Rating));


        CreateMap<Charity, CharityDto>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.FullName))
            .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
            .ForMember(dest => dest.PictureUrl, opt => opt.MapFrom<PictureUrlResolver<Charity, CharityDto>>()); CreateMap<DailyTask, DailyTaskToReturnDto>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.Title, opt => opt.MapFrom(src => src.Title))
            .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
            .ForMember(dest => dest.Hours, opt => opt.MapFrom(src => src.Hours))
            .ForMember(dest => dest.Location, opt => opt.MapFrom(src => src.Location))
            .ForMember(dest => dest.PictureUrl,
                opt => opt.MapFrom<PictureUrlResolver<DailyTask, DailyTaskToReturnDto>>())
            .ForMember(dest => dest.IsCompletedByCurrentUser, opt => opt.Ignore());

        CreateMap<CreateDailyTaskDto, DailyTask>()
            .ForMember(dest => dest.Title, opt => opt.MapFrom(src => src.Title))
            .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description))
            .ForMember(dest => dest.Hours, opt => opt.MapFrom(src => src.Hours))
            .ForMember(dest => dest.Instructions, opt => opt.MapFrom(src => src.Instructions))
            .ForMember(dest => dest.Benefits, opt => opt.MapFrom(src => src.Benefits))
            .ForMember(dest => dest.Location, opt => opt.MapFrom(src => src.Location))
            .ForMember(d => d.PictureUrl, o => o.Ignore());

        CreateMap<UpdateDailyTaskDto, DailyTask>()
            .ForMember(dest => dest.PictureUrl, opt => opt.Ignore())
            .ForMember(o => o.Hours, opt => opt.MapFrom((src, dest) => src.Hours ?? dest.Hours))
            .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));


        CreateMap<Volunteer, VolunteerHoursDto>()
            .ForMember(dest => dest.PictureUrl, opt => opt.MapFrom<PictureUrlResolver<Volunteer, VolunteerHoursDto>>())
            .ForMember(dest => dest.Hours, opt => opt.MapFrom(src => src.TotalVolunteerHours));

        
        CreateMap<Reward, RewardDto>()
            .ForMember(d => d.ImageUrl, o => o.MapFrom<PictureUrlResolver<Reward, RewardDto>>());

        CreateMap<CreateRewardDto, Reward>()
            .ForMember(d => d.CreatedAt, o => o.MapFrom(_ => DateTime.UtcNow))
            .ForMember(d => d.VolunteerRewards, o => o.Ignore());

        CreateMap<UpdateRewardDto, Reward>()
            .ForMember(d => d.CreatedAt, o => o.Ignore())
            .ForMember(d => d.VolunteerRewards, o => o.Ignore());

        CreateMap<VolunteerReward, VolunteerRewardDto>()
            .ForMember(d => d.RewardName, o => o.MapFrom(s => s.Reward.Name))
            .ForMember(d => d.Description, o => o.MapFrom(s => s.Reward.Description))
            .ForMember(d => d.PictureUrl, o => o.MapFrom<PictureUrlResolver<VolunteerReward, VolunteerRewardDto>>());

    }
}