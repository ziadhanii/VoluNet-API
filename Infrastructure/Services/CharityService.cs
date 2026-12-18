using Core.Common;
using Core.DTOs.Charity;
using Core.Errors;
using Core.Interfaces;
using MapsterMapper;

namespace Infrastructure.Services;

public class CharityService(
    IUnitOfWork unitOfWork,
    IMapper mapper,
    INotificationService notificationService)
    : ICharityService
{
    public async Task<PaginatedList<CharityResponse>> GetCharitiesAsync(SpecParams specParams)
    {
        var spec = new CharitySpecification(specParams);

        var charities = await unitOfWork.Repository<Charity>().GetAllWithSpecAsync(spec);
        var totalCount = await unitOfWork.Repository<Charity>().GetCountWithSpecAsync(spec);

        var data = mapper.Map<List<CharityResponse>>(charities);

        return new PaginatedList<CharityResponse>(data, specParams.PageIndex, totalCount, specParams.PageSize);
    }

    public async Task<Result<CharityResponse>> GetCharityAsync(string id)
    {
        var charity = await unitOfWork.Repository<Charity>().GetByIdAsync(id);

        if (charity is null)
            return Result.Failure<CharityResponse>(CharityErrors.NotFound);

        return Result.Success(mapper.Map<CharityResponse>(charity));
    }

    public async Task<Result> JoinAsPermanentMemberAsync(string charityId, string? volunteerId,
        string? volunteerFullName)
    {
        if (string.IsNullOrWhiteSpace(charityId))
            return Result.Failure(CharityErrors.InvalidId);

        if (string.IsNullOrWhiteSpace(volunteerId))
            return Result.Failure(AuthErrors.Unauthorized);

        var charity = await unitOfWork.Repository<Charity>().GetByIdAsync(charityId);
        if (charity is null)
            return Result.Failure(CharityErrors.NotFound);

        var existingMembership = await unitOfWork.Repository<VolunteerInCharity>()
            .GetFirstOrDefaultAsync(vc => vc.VolunteerId == volunteerId && vc.CharityId == charityId);

        if (existingMembership != null)
            return Result.Failure(CharityErrors.AlreadyMember);

        var newMembership = new VolunteerInCharity
        {
            VolunteerId = volunteerId,
            CharityId = charityId,
            JoinedAt = DateTime.UtcNow
        };

        await unitOfWork.Repository<VolunteerInCharity>().AddAsync(newMembership);
        await unitOfWork.CompleteAsync();

        await notificationService.AddNotificationAsync(new Notification
        {
            SenderId = volunteerId,
            ReceiverId = charity.Id,
            Message = $"{volunteerFullName} has joined your charity '{charity.FullName}'.",
            IsRead = false,
            CreatedAt = DateTime.UtcNow
        });

        return Result.Success();
    }

    public async Task<Result> LeaveCharityAsync(string charityId, string? volunteerId)
    {
        if (string.IsNullOrWhiteSpace(charityId))
            return Result.Failure(CharityErrors.InvalidId);

        if (string.IsNullOrWhiteSpace(volunteerId))
            return Result.Failure(AuthErrors.Unauthorized);

        var charity = await unitOfWork.Repository<Charity>().GetByIdAsync(charityId);
        if (charity is null)
            return Result.Failure(CharityErrors.NotFound);

        var membership = await unitOfWork.Repository<VolunteerInCharity>()
            .GetFirstOrDefaultAsync(vc => vc.VolunteerId == volunteerId && vc.CharityId == charityId);

        if (membership is null)
            return Result.Failure(CharityErrors.NotMember);

        unitOfWork.Repository<VolunteerInCharity>().Delete(membership);
        await unitOfWork.CompleteAsync();

        await notificationService.AddNotificationAsync(new Notification
        {
            SenderId = volunteerId,
            ReceiverId = charity.Id,
            Message = $"The volunteer {volunteerId} has left the charity: {charity.FullName}.",
            IsRead = false,
            CreatedAt = DateTime.UtcNow
        });

        return Result.Success();
    }

    public async Task<Result<List<CharityResponse>>> GetMyPermanentCharitiesAsync(string? volunteerId)
    {
        if (string.IsNullOrWhiteSpace(volunteerId))
            return Result.Failure<List<CharityResponse>>(AuthErrors.Unauthorized);

        var spec = new CharitiesByVolunteerSpecification(volunteerId);
        var charities = await unitOfWork.Repository<Charity>().GetAllWithSpecAsync(spec);

        return Result.Success(mapper.Map<List<CharityResponse>>(charities));
    }

    public async Task<SystemStatisticsResponse> GetStatisticsAsync()
    {
        var charitiesCount = await unitOfWork.Repository<Charity>().GetCountAsync();
        var volunteersCount = await unitOfWork.Repository<Volunteer>().GetCountAsync();
        var opportunitiesCount = await unitOfWork.Repository<Opportunity>().GetCountAsync();

        return new SystemStatisticsResponse(charitiesCount, volunteersCount, opportunitiesCount);
    }

    public async Task<List<CharityVolunteerCountResponse>> GetCharitiesWithVolunteerCountAsync()
    {
        var charities = await unitOfWork.Repository<Charity>().GetAllAsync();

        var result = new List<CharityVolunteerCountResponse>();

        foreach (var charity in charities)
        {
            var spec = new VolunteersByCharitySpecification(charity.Id);
            var volunteerCount = await unitOfWork.Repository<VolunteerInCharity>().GetCountWithSpecAsync(spec);

            result.Add(new CharityVolunteerCountResponse(charity.Id, charity.FullName, volunteerCount));
        }

        return result;
    }
}
