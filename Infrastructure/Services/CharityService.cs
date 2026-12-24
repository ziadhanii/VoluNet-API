
namespace Infrastructure.Services;

public class CharityService(
    IUnitOfWork unitOfWork,
    IMapper mapper,
    INotificationDispatcher notificationDispatcher,
    IImageService imageService)
    : ICharityService
{
    public async Task<Result<ListingResult>> GetCharityListingAsync(PagedRequest specificationParams,
        string? volunteerId, bool onlyMine)
    {
        if (!onlyMine)
        {
            var all = await GetCharitiesAsync(specificationParams);

            return all.IsSuccess
                ? Result.Success(new ListingResult(all.Value!, true))
                : Result.Failure<ListingResult>(all.Error);
        }

        var memberships = await GetMyPermanentCharitiesAsync(volunteerId);

        return memberships.IsSuccess
            ? Result.Success(new ListingResult(memberships.Value!, memberships.Value!.Count > 0))
            : Result.Failure<ListingResult>(memberships.Error);
    }

    private async Task<Result<PaginatedList<CharityResponse>>> GetCharitiesAsync(PagedRequest specificationParams)
    {
        var specification = new CharitySpecification(specificationParams);

        var charities = await unitOfWork.Repository<Charity>().GetAllWithSpecAsync(specification);
        var totalCount = await unitOfWork.Repository<Charity>().GetCountWithSpecAsync(specification);

        var data = mapper.Map<List<CharityResponse>>(charities);

        return Result.Success(new PaginatedList<CharityResponse>(data, specificationParams.Page, totalCount,
            specificationParams.PageSize));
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
        if (string.IsNullOrWhiteSpace(volunteerId))
            return Result.Failure(AuthErrors.Unauthorized);

        var charity = await unitOfWork.Repository<Charity>().GetByIdAsync(charityId);
        if (charity is null)
            return Result.Failure(CharityErrors.NotFound);

        var existingMembership = await unitOfWork.Repository<VolunteerInCharity>()
            .GetEntityByIdWithSpecAsync(
                new MembershipByVolunteerAndCharitySpecification(volunteerId, charityId));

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

        await notificationDispatcher.DispatchAsync(new NotificationEvent(
            charity.Id,
            "انضمام متطوع",
            $"{volunteerFullName} has joined your charity '{charity.User.FullName}'.",
            SenderId: volunteerId));

        return Result.Success();
    }

    public async Task<Result> LeaveCharityAsync(string charityId, string? volunteerId)
    {
        if (string.IsNullOrWhiteSpace(volunteerId))
            return Result.Failure(AuthErrors.Unauthorized);

        var charity = await unitOfWork.Repository<Charity>().GetByIdAsync(charityId);
        if (charity is null)
            return Result.Failure(CharityErrors.NotFound);

        var membership = await unitOfWork.Repository<VolunteerInCharity>()
            .GetEntityByIdWithSpecAsync(
                new MembershipByVolunteerAndCharitySpecification(volunteerId, charityId));

        if (membership is null)
            return Result.Failure(CharityErrors.NotMember);

        unitOfWork.Repository<VolunteerInCharity>().Delete(membership);
        await unitOfWork.CompleteAsync();

        await notificationDispatcher.DispatchAsync(new NotificationEvent(
            charity.Id,
            "مغادرة متطوع",
            $"The volunteer {volunteerId} has left the charity: {charity.User.FullName}.",
            SenderId: volunteerId));

        return Result.Success();
    }

    private async Task<Result<List<CharityResponse>>> GetMyPermanentCharitiesAsync(string? volunteerId)
    {
        if (string.IsNullOrWhiteSpace(volunteerId))
            return Result.Failure<List<CharityResponse>>(AuthErrors.Unauthorized);

        var specification = new CharitiesByVolunteerSpecification(volunteerId);
        var charities = await unitOfWork.Repository<Charity>().GetAllWithSpecAsync(specification);

        return Result.Success(mapper.Map<List<CharityResponse>>(charities));
    }

    public async Task<Result<SystemStatisticsResponse>> GetStatisticsAsync()
    {
        var charitiesCount = await unitOfWork.Repository<Charity>().GetCountAsync();
        var volunteersCount = await unitOfWork.Repository<Volunteer>().GetCountAsync();
        var opportunitiesCount = await unitOfWork.Repository<Opportunity>().GetCountAsync();

        return Result.Success(new SystemStatisticsResponse(charitiesCount, volunteersCount, opportunitiesCount));
    }

    public async Task<Result<List<CharityVolunteerCountResponse>>> GetCharitiesWithVolunteerCountAsync()
    {
        var charities = await unitOfWork.Repository<Charity>().GetAllAsync();

        var result = new List<CharityVolunteerCountResponse>();

        foreach (var charity in charities)
        {
            var specification = new VolunteersByCharitySpecification(charity.Id);
            var volunteerCount = await unitOfWork.Repository<VolunteerInCharity>().GetCountWithSpecAsync(specification);

            result.Add(new CharityVolunteerCountResponse(charity.Id, charity.User.FullName, volunteerCount));
        }

        return Result.Success(result);
    }

    public async Task<Result<CharityVerificationResponse>> SubmitVerificationAsync(ImageUpload? document,
        string? charityId)
    {
        if (string.IsNullOrEmpty(charityId))
            return Result.Failure<CharityVerificationResponse>(AuthErrors.Unauthorized);

        var charity = await unitOfWork.Repository<Charity>().GetByIdAsync(charityId);
        if (charity is null)
            return Result.Failure<CharityVerificationResponse>(CharityErrors.NotFound);

        if (charity.VerificationStatus == CharityVerificationStatus.Pending)
            return Result.Failure<CharityVerificationResponse>(CharityErrors.VerificationPending);

        if (document is null || document.Length == 0)
            return Result.Failure<CharityVerificationResponse>(CharityErrors.VerificationDocumentRequired);

        var saved = await imageService.SaveAsync(document);
        if (saved.IsFailure)
            return Result.Failure<CharityVerificationResponse>(saved.Error);

        charity.VerificationStatus = CharityVerificationStatus.Pending;
        charity.VerificationDocumentUrl = saved.Value;
        charity.VerificationSubmittedAt = DateTime.UtcNow;
        charity.VerificationDecidedAt = null;
        charity.VerificationReason = null;

        unitOfWork.Repository<Charity>().Update(charity);
        await unitOfWork.CompleteAsync();

        return Result.Success(ToVerificationResponse(charity));
    }

    public async Task<Result<CharityVerificationResponse>> GetVerificationAsync(string? charityId)
    {
        if (string.IsNullOrEmpty(charityId))
            return Result.Failure<CharityVerificationResponse>(AuthErrors.Unauthorized);

        var charity = await unitOfWork.Repository<Charity>().GetByIdAsync(charityId);
        if (charity is null)
            return Result.Failure<CharityVerificationResponse>(CharityErrors.NotFound);

        return Result.Success(ToVerificationResponse(charity));
    }

    private static CharityVerificationResponse ToVerificationResponse(Charity charity)
        => new(charity.VerificationStatus.ToString(),
            charity.VerificationDocumentUrl,
            charity.VerificationSubmittedAt,
            charity.VerificationDecidedAt,
            charity.VerificationReason);

    public async Task<Result<VolunteerIdentityResponse>> VerifyVolunteerIdentityAsync(string volunteerId,
        string? charityId, string nationalId)
    {
        if (string.IsNullOrWhiteSpace(charityId))
            return Result.Failure<VolunteerIdentityResponse>(AuthErrors.Unauthorized);

        if (!EgyptianNationalId.TryParse(nationalId, out var parsed) || parsed is null)
            return Result.Failure<VolunteerIdentityResponse>(IdentityErrors.InvalidNationalId);

        var volunteer = await unitOfWork.Repository<Volunteer>().GetByIdAsync(volunteerId);
        if (volunteer is null)
            return Result.Failure<VolunteerIdentityResponse>(IdentityErrors.VolunteerNotFound);

        var membership = await unitOfWork.Repository<VolunteerInCharity>()
            .GetEntityByIdWithSpecAsync(new MembershipByVolunteerAndCharitySpecification(volunteerId, charityId));

        var approvedApplications = membership is null
            ? await unitOfWork.Repository<VolunteerInOpportunity>()
                .GetCountWithSpecAsync(new ApprovedApplicationForCharitySpecification(volunteerId, charityId))
            : 1;

        if (approvedApplications == 0)
            return Result.Failure<VolunteerIdentityResponse>(IdentityErrors.NotYourVolunteer);

        if (volunteer.IdentityVerifiedAt is not null)
            return Result.Failure<VolunteerIdentityResponse>(IdentityErrors.AlreadyVerified);

        volunteer.DateOfBirth = parsed.BirthDate.ToDateTime(TimeOnly.MinValue);
        volunteer.Gender = parsed.Gender;
        if (parsed.Governorate is not null)
            volunteer.Governorate = parsed.Governorate.Value;

        volunteer.IdentityVerifiedAt = DateTime.UtcNow;
        volunteer.IdentityVerifiedByCharityId = charityId;

        unitOfWork.Repository<Volunteer>().Update(volunteer);
        await unitOfWork.CompleteAsync();

        return Result.Success(new VolunteerIdentityResponse(volunteer.Id, parsed.BirthDate, parsed.Gender,
            parsed.Governorate, parsed.IsForeignResident, volunteer.IdentityVerifiedAt.Value));
    }
}
