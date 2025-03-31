using AutoMapper;
using Core.DTOs.IdentityVerification;
using Core.Enums;
using Core.Interfaces.Services;


namespace Infrastructure.Services;

public class IdentityVerificationService(IUnitOfWork unitOfWork, IPictureService pictureService, IMapper mapper)
    : IIdentityVerificationService
{
    public async Task<IdentityVerificationToReturnDto?> SubmitVerificationAsync(string volunteerId,
        SubmitIdentityVerificationDto dto)
    {
        var volunteer = await unitOfWork.Repository<Volunteer>().GetByIdAsync(volunteerId);
        if (volunteer == null) return null;

        if (dto.Picture == null)
            return null;

        var identityDocumentUrl = await pictureService.SavePicture(dto.Picture);
        if (string.IsNullOrWhiteSpace(identityDocumentUrl))
            return null;

        var verification = new IdentityVerification
        {
            VolunteerId = volunteerId,
            DocumentType = dto.DocumentType,
            PictureUrl = identityDocumentUrl,
            SubmissionDate = DateTime.UtcNow,
            Status = VerificationStatus.Pending
        };

        await unitOfWork.Repository<IdentityVerification>().AddAsync(verification);
        volunteer.VerificationStatus = VerificationStatus.Pending;
        unitOfWork.Repository<Volunteer>().Update(volunteer);
        await unitOfWork.CompleteAsync();

        return mapper.Map<IdentityVerificationToReturnDto>(verification);
    }

    public async Task<IdentityVerificationToReturnDto?> GetVerificationStatusAsync(string volunteerId)
    {
        var spec = new IdentityVerificationSpecifications(volunteerId);
        var verification = await unitOfWork.Repository<IdentityVerification>().GetEntityByIdWithSpecAsync(spec);
        return verification == null ? null : mapper.Map<IdentityVerificationToReturnDto>(verification);
    }

    public async Task<List<IdentityVerificationToReturnDto>> GetAllVerificationStatusAsync()
    {
        var spec = new IdentityVerificationSpecifications();
        var verification = await unitOfWork.Repository<IdentityVerification>().GetAllWithSpecAsync(spec);
        return mapper.Map<List<IdentityVerificationToReturnDto>>(verification);
    }

    public async Task<IdentityVerificationToReturnDto?> UpdateVerificationStatusAsync(int verificationId,
        VerificationStatus status, string? rejectionReason = null)
    {
        var spec = new IdentityVerificationSpecifications(verificationId);
        var verification = await unitOfWork.Repository<IdentityVerification>().GetEntityByIdWithSpecAsync(spec);
        if (verification == null) return null;

        verification.Status = status;
        verification.VerificationDate = DateTime.UtcNow;
        verification.RejectionReason = rejectionReason;

        unitOfWork.Repository<IdentityVerification>().Update(verification);

        var volunteer = await unitOfWork.Repository<Volunteer>().GetByIdAsync(verification.VolunteerId);
        if (volunteer != null)
        {
            volunteer.VerificationStatus = status;
            unitOfWork.Repository<Volunteer>().Update(volunteer);
        }

        await unitOfWork.CompleteAsync();
        return mapper.Map<IdentityVerificationToReturnDto>(verification);
    }
}