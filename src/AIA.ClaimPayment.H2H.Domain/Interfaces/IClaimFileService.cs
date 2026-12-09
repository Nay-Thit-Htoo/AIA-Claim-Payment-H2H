using AIA.ClaimPayment.H2H.Domain.DTOs;
using AIA.ClaimPayment.H2H.Domain.Enums;

namespace AIA.ClaimPayment.H2H.Domain.Interfaces;

public interface IClaimFileService
{
    Task<ClaimUploadResultDto> ImportClaimAsync(Stream fileStream, string fileName, ClaimType claimType, CancellationToken ct = default);
    Task<ClaimFileDto?> GetClaimFileAsync(int claimFileId, CancellationToken ct = default);
    Task<IEnumerable<ClaimFileDto>> GetAllClaimFilesAsync(CancellationToken ct = default);
}