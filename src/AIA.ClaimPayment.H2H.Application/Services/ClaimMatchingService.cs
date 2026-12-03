using AIA.ClaimPayment.H2H.Domain.DTOs;
using AIA.ClaimPayment.H2H.Domain.Entities;
using AIA.ClaimPayment.H2H.Domain.Enums;
using AIA.ClaimPayment.H2H.Domain.Interfaces;
using AIA.ClaimPayment.H2H.Repository;
using Microsoft.EntityFrameworkCore;

namespace AIA.ClaimPayment.H2H.Application.Services;

public class ClaimMatchingService : IClaimMatchingService
{
    private readonly IUnitOfWork _unitOfWork;

    public ClaimMatchingService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<MatchingResultDto> RunMatchingAsync(CancellationToken ct = default)
    {
        var result = new MatchingResultDto();

        var ilResult = await MatchILToCRMAsync(ct);
        var coastResult = await MatchCOASTToCRMAsync(ct);

        result.TotalMatched = ilResult.TotalMatched + coastResult.TotalMatched;
        result.TotalFailed = ilResult.TotalFailed + coastResult.TotalFailed;
        result.Matches.AddRange(ilResult.Matches);
        result.Matches.AddRange(coastResult.Matches);
        result.Failures.AddRange(ilResult.Failures);
        result.Failures.AddRange(coastResult.Failures);

        return result;
    }

    public async Task<MatchingResultDto> MatchILToCRMAsync(CancellationToken ct = default)
    {
        var result = new MatchingResultDto();

        // Get all valid IL claims not yet matched
        var ilClaims = await _unitOfWork.ILClaims.GetAllAsync();
        var validILClaims = ilClaims.Where(c => c.Status == Domain.Enums.ClaimStatus.Valid && c.IL_ID != 0).ToList();

        // Get all valid CRM claims
        var crmClaims = await _unitOfWork.CRMClaims.GetAllAsync();
        var validCRMClaims = crmClaims.Where(c => c.Status == Domain.Enums.ClaimStatus.Valid).ToList();

        // Get already matched IL IDs to avoid duplicates
        var matchedILIds = await _unitOfWork.MatchedReportTransfers.GetAllAsync();
        var matchedILIdSet = new HashSet<int>(matchedILIds.Where(m => m.IL_ID.HasValue).Select(m => m.IL_ID!.Value));

        var matchedCRMIds = new HashSet<int>(matchedILIds.Where(m => m.CRM_ID.HasValue).Select(m => m.CRM_ID!.Value));

        foreach (var ilClaim in validILClaims)
        {
            if (matchedILIdSet.Contains(ilClaim.IL_ID)) continue;

            var match = validCRMClaims.FirstOrDefault(c =>
                c.PolicyNo == ilClaim.PolicyNo &&
                c.TotalClaimPayableAmount == ilClaim.PaymentAmount &&
                c.FinanceDate.Date == ilClaim.TransactionDate.Date &&
                !matchedCRMIds.Contains(c.CRM_ID));

            if (match != null)
            {
                // Insert into Matched_Report_Transfer
                var matchedReport = new MatchedReportTransfer
                {
                    IL_ID = ilClaim.IL_ID,
                    CRM_ID = match.CRM_ID,
                    ReportMessageID = Guid.NewGuid().ToString(),
                    ReportName = "IL-CRM Match",
                    ValueDate = ilClaim.TransactionDate,
                    PaymentType = "Claim Payment",
                    Currency = "USD",
                    Amount = ilClaim.PaymentAmount,
                    Status = Domain.Enums.ReportStatus.Pending,
                    CreatedDate = DateTime.UtcNow
                };

                await _unitOfWork.MatchedReportTransfers.AddAsync(matchedReport);
                matchedILIdSet.Add(ilClaim.IL_ID);
                matchedCRMIds.Add(match.CRM_ID);

                result.TotalMatched++;
                result.Matches.Add(new MatchDetailDto
                {
                    IL_ID = ilClaim.IL_ID,
                    CRM_ID = match.CRM_ID,
                    IsMatched = true,
                    MatchReason = "PolicyNo, Amount, and Date matched"
                });
            }
            else
            {
                // Insert into Failed_Report_Alert
                var failedAlert = new FailedReportAlert
                {
                    IL_ID = ilClaim.IL_ID,
                    CRM_ID = null,
                    RecipientEmail = string.Empty,
                    Subject = $"IL Claim {ilClaim.IL_ID} - No CRM Match",
                    Status = Domain.Enums.AlertStatus.Pending,
                    CreatedDate = DateTime.UtcNow
                };

                await _unitOfWork.FailedReportAlerts.AddAsync(failedAlert);

                result.TotalFailed++;
                result.Failures.Add(new MatchDetailDto
                {
                    IL_ID = ilClaim.IL_ID,
                    IsMatched = false,
                    MatchReason = "No matching CRM record found"
                });
            }
        }

        await _unitOfWork.SaveChangesAsync();
        return result;
    }

    public async Task<MatchingResultDto> MatchCOASTToCRMAsync(CancellationToken ct = default)
    {
        var result = new MatchingResultDto();

        // Get all valid COAST claims not yet matched
        var coastClaims = await _unitOfWork.COASTClaims.GetAllAsync();
        var validCOASTClaims = coastClaims.Where(c => c.Status == Domain.Enums.ClaimStatus.Valid).ToList();

        // Get all valid CRM claims
        var crmClaims = await _unitOfWork.CRMClaims.GetAllAsync();
        var validCRMClaims = crmClaims.Where(c => c.Status == Domain.Enums.ClaimStatus.Valid).ToList();

        // Get already matched COAST IDs to avoid duplicates
        var matchedCOASTIds = await _unitOfWork.MatchedReportTransfers.GetAllAsync();
        var matchedCOASTIdSet = new HashSet<int>(matchedCOASTIds.Where(m => m.COAST_ID.HasValue).Select(m => m.COAST_ID!.Value));

        var matchedCRMIds = new HashSet<int>(matchedCOASTIds.Where(m => m.CRM_ID.HasValue).Select(m => m.CRM_ID!.Value));

        foreach (var coastClaim in validCOASTClaims)
        {
            if (matchedCOASTIdSet.Contains(coastClaim.COAST_ID)) continue;

            var match = validCRMClaims.FirstOrDefault(c =>
                c.PolicyNo == coastClaim.PolicyNo &&
                c.TotalClaimPayableAmount == coastClaim.Credit &&
                c.ClaimPaymentNo == coastClaim.ProdCode &&
                c.FinanceDate.Date == coastClaim.TranDate.Date &&
                !matchedCRMIds.Contains(c.CRM_ID));

            if (match != null)
            {
                // Insert into Matched_Report_Transfer
                var matchedReport = new MatchedReportTransfer
                {
                    COAST_ID = coastClaim.COAST_ID,
                    CRM_ID = match.CRM_ID,
                    ReportMessageID = Guid.NewGuid().ToString(),
                    ReportName = "COAST-CRM Match",
                    ValueDate = coastClaim.TranDate,
                    PaymentType = "Claim Payment",
                    Currency = coastClaim.CurrCode,
                    Amount = coastClaim.Credit,
                    Status = Domain.Enums.ReportStatus.Pending,
                    CreatedDate = DateTime.UtcNow
                };

                await _unitOfWork.MatchedReportTransfers.AddAsync(matchedReport);
                matchedCOASTIdSet.Add(coastClaim.COAST_ID);
                matchedCRMIds.Add(match.CRM_ID);

                result.TotalMatched++;
                result.Matches.Add(new MatchDetailDto
                {
                    COAST_ID = coastClaim.COAST_ID,
                    CRM_ID = match.CRM_ID,
                    IsMatched = true,
                    MatchReason = "PolicyNo, Amount/Credit, Pcode/ProdCode, and Date matched"
                });
            }
            else
            {
                // Insert into Failed_Report_Alert
                var failedAlert = new FailedReportAlert
                {
                    COAST_ID = coastClaim.COAST_ID,
                    CRM_ID = null,
                    RecipientEmail = string.Empty,
                    Subject = $"COAST Claim {coastClaim.COAST_ID} - No CRM Match",
                    Status = Domain.Enums.AlertStatus.Pending,
                    CreatedDate = DateTime.UtcNow
                };

                await _unitOfWork.FailedReportAlerts.AddAsync(failedAlert);

                result.TotalFailed++;
                result.Failures.Add(new MatchDetailDto
                {
                    COAST_ID = coastClaim.COAST_ID,
                    IsMatched = false,
                    MatchReason = "No matching CRM record found"
                });
            }
        }

        await _unitOfWork.SaveChangesAsync();
        return result;
    }
}