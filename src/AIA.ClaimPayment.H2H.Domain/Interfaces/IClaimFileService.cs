using AIA.ClaimPayment.H2H.Domain.DTOs;

namespace AIA.ClaimPayment.H2H.Domain.Interfaces;

public interface IClaimFileService
{
    Task<ClaimUploadResultDto> ImportClaimAsync(Stream fileStream, string fileName, string claimType, CancellationToken ct = default);
    Task<ClaimFileDto?> GetClaimFileAsync(int claimFileId, CancellationToken ct = default);
    Task<IEnumerable<ClaimFileDto>> GetAllClaimFilesAsync(CancellationToken ct = default);
}