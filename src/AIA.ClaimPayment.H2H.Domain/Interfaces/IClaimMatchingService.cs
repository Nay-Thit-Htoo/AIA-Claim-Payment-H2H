using AIA.ClaimPayment.H2H.Domain.DTOs;

namespace AIA.ClaimPayment.H2H.Domain.Interfaces;

public interface IClaimMatchingService
{
    Task<MatchingResultDto> RunMatchingAsync(CancellationToken ct = default);
    Task<MatchingResultDto> MatchILToCRMAsync(CancellationToken ct = default);
    Task<MatchingResultDto> MatchCOASTToCRMAsync(CancellationToken ct = default);
}