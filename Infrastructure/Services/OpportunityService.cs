
using Core.Contracts.Requests.Opportunity;
namespace Infrastructure.Services;

public class OpportunityService(
    IUnitOfWork unitOfWork,
    IMapper mapper,
    IImageService imageService,
    UserManager<AppUser> accountManager)
    : IOpportunityService
{
    public async Task<Result<PaginatedList<OpportunityResponse>>> GetOpportunitiesAsync(
        OpportunitySpecificationParams specificationParams, string? userEmail)
    {
        var specResult = await GetOpportunitySpecForCurrentUserAsync(specificationParams, userEmail);
        if (specResult.IsFailure)
            return Result.Failure<PaginatedList<OpportunityResponse>>(specResult.Error);

        var specification = specResult.Value!;
        var opportunities = await unitOfWork.Repository<Opportunity>().GetAllWithSpecAsync(specification);
        var count = await unitOfWork.Repository<Opportunity>().GetCountWithSpecAsync(specification);

        var data = mapper.Map<List<OpportunityResponse>>(opportunities);
        return Result.Success(new PaginatedList<OpportunityResponse>(data, specificationParams.Page, count,
            specificationParams.PageSize));
    }

    public async Task<Result<IReadOnlyList<OpportunityResponse>>> GetAllOpportunitiesAsync(string? userEmail)
    {
        var specResult = await GetOpportunitySpecForCurrentUserAsync(new OpportunitySpecificationParams(), userEmail,
            applyPagination: false);
        if (specResult.IsFailure)
            return Result.Failure<IReadOnlyList<OpportunityResponse>>(specResult.Error);

        var opportunities = await unitOfWork.Repository<Opportunity>().GetAllWithSpecAsync(specResult.Value!);
        if (!opportunities.Any())
            return Result.Success<IReadOnlyList<OpportunityResponse>>(new List<OpportunityResponse>());

        return Result.Success(mapper.Map<IReadOnlyList<OpportunityResponse>>(opportunities));
    }

    public async Task<Result<OpportunityResponse>> GetOpportunityAsync(int id)
    {
        var specification = new OpportunityWithCharitySpecification(id);
        var opportunity = await unitOfWork.Repository<Opportunity>().GetEntityByIdWithSpecAsync(specification);

        if (opportunity == null)
            return Result.Failure<OpportunityResponse>(OpportunityErrors.NotFound);

        return Result.Success(mapper.Map<OpportunityResponse>(opportunity));
    }

    public async Task<Result<PaginatedList<OpportunityResponse>>> GetOpportunitiesByCharityNameAsync(
        OpportunitySpecificationParams specificationParams, string? volunteerId)
    {
        if (string.IsNullOrEmpty(volunteerId))
            return Result.Failure<PaginatedList<OpportunityResponse>>(AuthErrors.Unauthorized);

        if (string.IsNullOrWhiteSpace(specificationParams.CharityName))
            return Result.Failure<PaginatedList<OpportunityResponse>>(OpportunityErrors.CharityNameRequired);

        var specification = new OpportunityWithCharitySpecification(specificationParams, volunteerId: volunteerId,
            charityName: specificationParams.CharityName);

        var opportunities = await unitOfWork.Repository<Opportunity>().GetAllWithSpecAsync(specification);
        if (!opportunities.Any())
            return Result.Failure<PaginatedList<OpportunityResponse>>(OpportunityErrors.NotFound);

        var count = await unitOfWork.Repository<Opportunity>().GetCountWithSpecAsync(specification);
        var data = mapper.Map<List<OpportunityResponse>>(opportunities);
        return Result.Success(new PaginatedList<OpportunityResponse>(data, specificationParams.Page, count,
            specificationParams.PageSize));
    }

    public async Task<Result<PaginatedList<OpportunityResponse>>> GetOpportunitiesByCharityIdAsync(
        string charityId, OpportunitySpecificationParams specificationParams, string? volunteerId)
    {
        if (string.IsNullOrEmpty(volunteerId))
            return Result.Failure<PaginatedList<OpportunityResponse>>(AuthErrors.Unauthorized);

        var specification = new OpportunityWithCharitySpecification(specificationParams, volunteerId: volunteerId, charityId: charityId);

        var opportunities = await unitOfWork.Repository<Opportunity>().GetAllWithSpecAsync(specification);
        if (!opportunities.Any())
            return Result.Failure<PaginatedList<OpportunityResponse>>(OpportunityErrors.NotFound);

        var count = await unitOfWork.Repository<Opportunity>().GetCountWithSpecAsync(specification);
        var data = mapper.Map<List<OpportunityResponse>>(opportunities);
        return Result.Success(new PaginatedList<OpportunityResponse>(data, specificationParams.Page, count,
            specificationParams.PageSize));
    }

    public async Task<IReadOnlyList<string>> GetCharityNamesAsync()
    {
        var charities = await unitOfWork.Repository<Charity>().GetAllAsync();
        return charities.Select(c => c.User.FullName).Distinct().ToList();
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

        if (charity.VerificationStatus != CharityVerificationStatus.Approved)
            return Result.Failure<OpportunityResponse>(CharityErrors.NotVerified);

        var opportunity = mapper.Map<Opportunity>(request);
        opportunity.CharityId = charity.Id;
        opportunity.Charity = charity;

        if (request.OpportunityPicture != null)
        {
            var saved = await imageService.SaveAsync(request.OpportunityPicture);
            if (saved.IsFailure)
                return Result.Failure<OpportunityResponse>(saved.Error);

            opportunity.PictureUrl = saved.Value;
        }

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
        {
            var replaced = await imageService.ReplaceAsync(request.OpportunityPicture,
                opportunity.PictureUrl);
            if (replaced.IsFailure)
                return Result.Failure<OpportunityResponse>(replaced.Error);

            opportunity.PictureUrl = replaced.Value;
        }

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

        await imageService.DeleteAsync(opportunity.PictureUrl);

        unitOfWork.Repository<Opportunity>().Delete(opportunity);
        await unitOfWork.CompleteAsync();
        return Result.Success();
    }

    private static readonly IReadOnlyDictionary<string, Expression<Func<Opportunity, object>>> SortWhitelist =
        new Dictionary<string, Expression<Func<Opportunity, object>>>
        {
            ["startDate"] = o => o.StartDate,
            ["endDate"] = o => o.EndDate,
            ["title"] = o => o.Title,
            ["category"] = o => o.Category,
            ["location"] = o => o.Location,
            ["maxVolunteers"] = o => o.MaxVolunteers,
            ["createdAt"] = o => o.CreatedAt
        };

    private async Task<Result<OpportunityWithCharitySpecification>> GetOpportunitySpecForCurrentUserAsync(
        OpportunitySpecificationParams specificationParams, string? userEmail, bool applyPagination = true)
    {
        if (!Sorting.TryParse<Opportunity>(specificationParams.Sort, SortWhitelist, out var orderBy, out var descending))
            return Result.Failure<OpportunityWithCharitySpecification>(OpportunityErrors.InvalidSort);

        if (string.IsNullOrWhiteSpace(userEmail))
            return Result.Failure<OpportunityWithCharitySpecification>(AuthErrors.Unauthorized);

        var user = await accountManager.FindByEmailAsync(userEmail);
        if (user == null)
            return Result.Failure<OpportunityWithCharitySpecification>(AuthErrors.UserNotFound);

        var roles = await accountManager.GetRolesAsync(user);

        if (roles.Contains(Roles.Charity))
            return Result.Success(new OpportunityWithCharitySpecification(specificationParams, charityId: user.Id,
                applyPagination: applyPagination, orderBy: orderBy, descending: descending));

        if (roles.Contains(Roles.Volunteer))
        {
            var savedBy = specificationParams.SavedByMe ? user.Id : null;

            return Result.Success(new OpportunityWithCharitySpecification(specificationParams, volunteerId: user.Id,
                applyPagination: applyPagination, savedByVolunteerId: savedBy, orderBy: orderBy,
                descending: descending));
        }

        return Result.Failure<OpportunityWithCharitySpecification>(OpportunityErrors.UnsupportedAccountType);
    }

    public async Task<Result> ReportAsync(int opportunityId, string? volunteerId, ReportOpportunityRequest request)
    {
        if (string.IsNullOrEmpty(volunteerId))
            return Result.Failure(AuthErrors.Unauthorized);

        if (string.IsNullOrWhiteSpace(request.Reason))
            return Result.Failure(OpportunityReportErrors.EmptyReason);

        var opportunity = await unitOfWork.Repository<Opportunity>().GetByIdAsync(opportunityId);
        if (opportunity is null)
            return Result.Failure(OpportunityErrors.NotFound);

        var existing = await unitOfWork.Repository<OpportunityReport>()
            .GetEntityByIdWithSpecAsync(new ReportByVolunteerAndOpportunitySpecification(volunteerId, opportunityId));

        if (existing is not null)
            return Result.Failure(OpportunityReportErrors.AlreadyReported);

        await unitOfWork.Repository<OpportunityReport>().AddAsync(new OpportunityReport
        {
            OpportunityId = opportunityId,
            VolunteerId = volunteerId,
            Reason = request.Reason.Trim(),
            Details = request.Details?.Trim()
        });

        await unitOfWork.CompleteAsync();

        return Result.Success();
    }

    public async Task<Result> SaveAsync(int opportunityId, string? volunteerId)
    {
        if (string.IsNullOrEmpty(volunteerId))
            return Result.Failure(AuthErrors.Unauthorized);

        var opportunity = await unitOfWork.Repository<Opportunity>().GetByIdAsync(opportunityId);
        if (opportunity is null)
            return Result.Failure(OpportunityErrors.NotFound);

        var existing = await unitOfWork.Repository<SavedOpportunity>()
            .GetEntityByIdWithSpecAsync(new SavedOpportunitySpecification(volunteerId, opportunityId));

        if (existing is not null)
            return Result.Success();

        await unitOfWork.Repository<SavedOpportunity>().AddAsync(new SavedOpportunity
        {
            OpportunityId = opportunityId,
            VolunteerId = volunteerId
        });

        await unitOfWork.CompleteAsync();

        return Result.Success();
    }

    public async Task<Result> UnsaveAsync(int opportunityId, string? volunteerId)
    {
        if (string.IsNullOrEmpty(volunteerId))
            return Result.Failure(AuthErrors.Unauthorized);

        var existing = await unitOfWork.Repository<SavedOpportunity>()
            .GetEntityByIdWithSpecAsync(new SavedOpportunitySpecification(volunteerId, opportunityId));

        if (existing is null)
            return Result.Success();

        unitOfWork.Repository<SavedOpportunity>().Delete(existing);
        await unitOfWork.CompleteAsync();

        return Result.Success();
    }
}
