using Core.Common;
using Core.DTOs.Opportunity;
using Core.Errors;
using Core.Interfaces;
using Core.Specifications.OpportunitySpecifications;
using MapsterMapper;
using Microsoft.AspNetCore.Identity;

namespace Infrastructure.Services;

public class OpportunityService(
    IUnitOfWork unitOfWork,
    IMapper mapper,
    IPictureService pictureService,
    UserManager<Account> accountManager)
    : IOpportunityService
{
    public async Task<Result<PaginatedList<OpportunityResponse>>> GetOpportunitiesAsync(
        OpportunitySpecParams specParams, string? userEmail)
    {
        var specResult = await GetOpportunitySpecForCurrentUserAsync(specParams, userEmail);
        if (specResult.IsFailure)
            return Result.Failure<PaginatedList<OpportunityResponse>>(specResult.Error);

        var spec = specResult.Value!;
        var opportunities = await unitOfWork.Repository<Opportunity>().GetAllWithSpecAsync(spec);
        var count = await unitOfWork.Repository<Opportunity>().GetCountWithSpecAsync(spec);

        var data = mapper.Map<List<OpportunityResponse>>(opportunities);
        return Result.Success(new PaginatedList<OpportunityResponse>(data, specParams.PageIndex, count,
            specParams.PageSize));
    }

    public async Task<Result<IReadOnlyList<OpportunityResponse>>> GetAllOpportunitiesAsync(string? userEmail)
    {
        var defaultSpecParams = new OpportunitySpecParams { PageIndex = 1, PageSize = int.MaxValue };
        var specResult = await GetOpportunitySpecForCurrentUserAsync(defaultSpecParams, userEmail);
        if (specResult.IsFailure)
            return Result.Failure<IReadOnlyList<OpportunityResponse>>(specResult.Error);

        var opportunities = await unitOfWork.Repository<Opportunity>().GetAllWithSpecAsync(specResult.Value!);
        if (!opportunities.Any())
            return Result.Success<IReadOnlyList<OpportunityResponse>>(new List<OpportunityResponse>());

        return Result.Success(mapper.Map<IReadOnlyList<OpportunityResponse>>(opportunities));
    }

    public async Task<Result<OpportunityResponse>> GetOpportunityAsync(int id)
    {
        var spec = new OpportunityWithCharitySpecifications(id);
        var opportunity = await unitOfWork.Repository<Opportunity>().GetEntityByIdWithSpecAsync(spec);

        if (opportunity == null)
            return Result.Failure<OpportunityResponse>(OpportunityErrors.NotFound);

        return Result.Success(mapper.Map<OpportunityResponse>(opportunity));
    }

    public async Task<Result<PaginatedList<OpportunityResponse>>> GetOpportunitiesByCharityNameAsync(
        OpportunitiesByCharityNameRequest? request, OpportunitySpecParams specParams, string? volunteerId)
    {
        if (string.IsNullOrEmpty(volunteerId))
            return Result.Failure<PaginatedList<OpportunityResponse>>(AuthErrors.Unauthorized);

        if (string.IsNullOrWhiteSpace(request?.CharityName))
            return Result.Failure<PaginatedList<OpportunityResponse>>(OpportunityErrors.CharityNameRequired);

        var spec = new OpportunityWithCharitySpecifications(specParams, volunteerId: volunteerId,
            charityName: request.CharityName);

        var opportunities = await unitOfWork.Repository<Opportunity>().GetAllWithSpecAsync(spec);
        if (!opportunities.Any())
            return Result.Failure<PaginatedList<OpportunityResponse>>(OpportunityErrors.NotFound);

        var count = await unitOfWork.Repository<Opportunity>().GetCountWithSpecAsync(spec);
        var data = mapper.Map<List<OpportunityResponse>>(opportunities);
        return Result.Success(new PaginatedList<OpportunityResponse>(data, specParams.PageIndex, count,
            specParams.PageSize));
    }

    public async Task<Result<PaginatedList<OpportunityResponse>>> GetOpportunitiesByCharityIdAsync(
        string charityId, OpportunitySpecParams specParams, string? volunteerId)
    {
        if (string.IsNullOrEmpty(volunteerId))
            return Result.Failure<PaginatedList<OpportunityResponse>>(AuthErrors.Unauthorized);

        if (string.IsNullOrWhiteSpace(charityId))
            return Result.Failure<PaginatedList<OpportunityResponse>>(CharityErrors.InvalidId);

        var spec = new OpportunityWithCharitySpecifications(specParams, volunteerId: volunteerId, charityId: charityId);

        var opportunities = await unitOfWork.Repository<Opportunity>().GetAllWithSpecAsync(spec);
        if (!opportunities.Any())
            return Result.Failure<PaginatedList<OpportunityResponse>>(OpportunityErrors.NotFound);

        var count = await unitOfWork.Repository<Opportunity>().GetCountWithSpecAsync(spec);
        var data = mapper.Map<List<OpportunityResponse>>(opportunities);
        return Result.Success(new PaginatedList<OpportunityResponse>(data, specParams.PageIndex, count,
            specParams.PageSize));
    }

    public async Task<IReadOnlyList<string>> GetCharityNamesAsync()
    {
        var charities = await unitOfWork.Repository<Charity>().GetAllAsync();
        return charities.Select(c => c.FullName).Distinct().ToList();
    }

    public async Task<Result<OpportunityResponse>> CreateOpportunityAsync(CreateOpportunityRequest request,
        string? userId)
    {
        if (string.IsNullOrEmpty(userId))
            return Result.Failure<OpportunityResponse>(AuthErrors.Unauthorized);

        var charity = await unitOfWork.Repository<Charity>().GetByIdAsync(userId);
        if (charity == null)
            return Result.Failure<OpportunityResponse>(CharityErrors.NotFound);

        if (request.MaxVolunteers <= 0)
            return Result.Failure<OpportunityResponse>(OpportunityErrors.InvalidMaxVolunteers);

        if (request.TotalHours <= 0)
            return Result.Failure<OpportunityResponse>(OpportunityErrors.InvalidTotalHours);

        var opportunity = mapper.Map<Opportunity>(request);
        opportunity.CharityId = charity.Id;
        opportunity.Charity = charity;

        if (request.OpportunityPicture != null)
            opportunity.PictureUrl = await pictureService.SavePicture(request.OpportunityPicture);

        await unitOfWork.Repository<Opportunity>().AddAsync(opportunity);
        await unitOfWork.CompleteAsync();

        return Result.Success(mapper.Map<OpportunityResponse>(opportunity));
    }

    public async Task<Result<OpportunityResponse>> UpdateOpportunityAsync(int id, UpdateOpportunityRequest request,
        string? userId)
    {
        var opportunity = await unitOfWork.Repository<Opportunity>().GetByIdAsync(id);
        if (opportunity == null)
            return Result.Failure<OpportunityResponse>(OpportunityErrors.NotFound);

        if (string.IsNullOrEmpty(userId))
            return Result.Failure<OpportunityResponse>(AuthErrors.Unauthorized);

        var charity = await unitOfWork.Repository<Charity>().GetByIdAsync(userId);
        if (charity == null)
            return Result.Failure<OpportunityResponse>(CharityErrors.NotFound);

        if (opportunity.CharityId != userId)
            return Result.Failure<OpportunityResponse>(OpportunityErrors.UnauthorizedAction);

        if (request.MaxVolunteers <= 0)
            return Result.Failure<OpportunityResponse>(OpportunityErrors.InvalidMaxVolunteers);

        if (request.TotalHours <= 0)
            return Result.Failure<OpportunityResponse>(OpportunityErrors.InvalidTotalHours);

        mapper.Map(request, opportunity);

        if (request.OpportunityPicture != null)
            opportunity.PictureUrl =
                await pictureService.UpdatePictureAsync(request.OpportunityPicture, opportunity.PictureUrl);

        opportunity.CharityId = charity.Id;
        opportunity.Charity = charity;

        unitOfWork.Repository<Opportunity>().Update(opportunity);
        await unitOfWork.CompleteAsync();

        return Result.Success(mapper.Map<OpportunityResponse>(opportunity));
    }

    public async Task<Result> DeleteOpportunityAsync(int id, string? userId)
    {
        var opportunity = await unitOfWork.Repository<Opportunity>().GetByIdAsync(id);
        if (opportunity == null)
            return Result.Failure(OpportunityErrors.NotFound);

        if (opportunity.CharityId != userId)
            return Result.Failure(OpportunityErrors.UnauthorizedAction);

        if (!string.IsNullOrEmpty(opportunity.PictureUrl))
        {
            var isDeleted = await pictureService.DeletePictureAsync(opportunity.PictureUrl);
            if (!isDeleted)
                return Result.Failure(OpportunityErrors.DeletePictureFailed);
        }

        unitOfWork.Repository<Opportunity>().Delete(opportunity);
        await unitOfWork.CompleteAsync();
        return Result.Success();
    }

    private async Task<Result<OpportunityWithCharitySpecifications>> GetOpportunitySpecForCurrentUserAsync(
        OpportunitySpecParams specParams, string? userEmail)
    {
        if (string.IsNullOrWhiteSpace(userEmail))
            return Result.Failure<OpportunityWithCharitySpecifications>(AuthErrors.Unauthorized);

        var user = await accountManager.FindByEmailAsync(userEmail);
        if (user == null)
            return Result.Failure<OpportunityWithCharitySpecifications>(AuthErrors.UserNotFound);

        return user switch
        {
            Charity charity => Result.Success(
                new OpportunityWithCharitySpecifications(specParams, charityId: charity.Id)),
            Volunteer volunteer => Result.Success(
                new OpportunityWithCharitySpecifications(specParams, volunteerId: volunteer.Id)),
            _ => Result.Failure<OpportunityWithCharitySpecifications>(OpportunityErrors.UnsupportedAccountType)
        };
    }
}
