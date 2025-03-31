using Core.DTOs.IdentityVerification;
using Core.Entities;
using Core.Enums;
using Infrastructure.Services;

namespace Core.Interfaces.Services;

public interface IIdentityVerificationService
{
    Task<List<IdentityVerificationToReturnDto>> GetAllVerificationStatusAsync();
    Task<IdentityVerificationToReturnDto> SubmitVerificationAsync(string volunteerId, SubmitIdentityVerificationDto dto);
    Task<IdentityVerificationToReturnDto> GetVerificationStatusAsync(string volunteerId);
    Task<IdentityVerificationToReturnDto> UpdateVerificationStatusAsync(int verificationId, VerificationStatus status, string? rejectionReason = null);
} 