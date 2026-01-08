using Theta.Application.DTOs.Verification;
using Theta.Domain.Entities;

namespace Theta.Application.Common.Interfaces;

public interface IVerificationService
{
    Task<VerificationStatusDto> GetStatusAsync(string userId);
    Task<VerificationStatusDto> UploadIdAsync(string userId, UploadIdDto request);
    Task<VerificationStatusDto> UploadSelfieAsync(string userId, UploadSelfieDto request);
    Task SubmitAsync(string userId);
}
