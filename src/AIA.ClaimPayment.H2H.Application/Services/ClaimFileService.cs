using AIA.ClaimPayment.H2H.Domain.DTOs;
using AIA.ClaimPayment.H2H.Domain.Entities;
using AIA.ClaimPayment.H2H.Domain.Enums;
using AIA.ClaimPayment.H2H.Domain.Exceptions;
using AIA.ClaimPayment.H2H.Domain.Interfaces;
using AIA.ClaimPayment.H2H.Repository;
using Microsoft.EntityFrameworkCore;

namespace AIA.ClaimPayment.H2H.Application.Services;

public class ClaimFileService : IClaimFileService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IExcelReader _excelReader;

    public ClaimFileService(IUnitOfWork unitOfWork, IExcelReader excelReader)
    {
        _unitOfWork = unitOfWork;
        _excelReader = excelReader;
    }

    public async Task<ClaimUploadResultDto> ImportClaimAsync(Stream fileStream, string fileName, string claimType, CancellationToken ct = default)
    {
        var result = new ClaimUploadResultDto();

        try
        {
            var claimFile = new ClaimFile
            {
                Name = fileName,
                Path = string.Empty,
                FileType = Path.GetExtension(fileName),
                CreatedDate = DateTime.UtcNow,
                UpdatedDate = DateTime.UtcNow
            };

            await _unitOfWork.ClaimFiles.AddAsync(claimFile);
            await _unitOfWork.SaveChangesAsync();
            result.ClaimFileID = claimFile.ClaimFileID;

            int successCount = 0;
            int rejectCount = 0;

            if (claimType.Equals("IL", StringComparison.OrdinalIgnoreCase))
            {
                var rows = await _excelReader.ReadAsync<ILClaimRow>(fileStream, ct: ct);
                claimFile.TotalCount = rows.Count;

                foreach (var row in rows)
                {
                    try
                    {
                        var ilClaim = MapToILClaim(row, claimFile.ClaimFileID);
                        await _unitOfWork.ILClaims.AddAsync(ilClaim);
                        successCount++;
                    }
                    catch (Exception ex)
                    {
                        rejectCount++;
                        result.Errors.Add($"Row rejection: {ex.Message}");
                    }
                }
            }
            else if (claimType.Equals("CRM", StringComparison.OrdinalIgnoreCase))
            {
                var rows = await _excelReader.ReadAsync<CRMClaimRow>(fileStream, ct: ct);
                claimFile.TotalCount = rows.Count;

                foreach (var row in rows)
                {
                    try
                    {
                        var crmClaim = MapToCRMClaim(row, claimFile.ClaimFileID);
                        await _unitOfWork.CRMClaims.AddAsync(crmClaim);
                        successCount++;
                    }
                    catch (Exception ex)
                    {
                        rejectCount++;
                        result.Errors.Add($"Row rejection: {ex.Message}");
                    }
                }
            }
            else if (claimType.Equals("COAST", StringComparison.OrdinalIgnoreCase))
            {
                var rows = await _excelReader.ReadAsync<COASTClaimRow>(fileStream, ct: ct);
                claimFile.TotalCount = rows.Count;

                foreach (var row in rows)
                {
                    try
                    {
                        var coastClaim = MapToCOASTClaim(row, claimFile.ClaimFileID);
                        await _unitOfWork.COASTClaims.AddAsync(coastClaim);
                        successCount++;
                    }
                    catch (Exception ex)
                    {
                        rejectCount++;
                        result.Errors.Add($"Row rejection: {ex.Message}");
                    }
                }
            }
            else
            {
                throw new ValidationException($"Invalid claim type: {claimType}");
            }

            claimFile.SuccessCount = successCount;
            claimFile.RejectCount = rejectCount;
            claimFile.UpdatedDate = DateTime.UtcNow;

            await _unitOfWork.ClaimFiles.UpdateAsync(claimFile);
            await _unitOfWork.SaveChangesAsync();

            result.IsSuccess = true;
            result.SuccessCount = successCount;
            result.RejectCount = rejectCount;
        }
        catch (Exception ex)
        {
            result.IsSuccess = false;
            result.Errors.Add(ex.Message);
        }

        return result;
    }

    public async Task<ClaimFileDto?> GetClaimFileAsync(int claimFileId, CancellationToken ct = default)
    {
        var claimFile = await _unitOfWork.ClaimFiles.GetByIdAsync(claimFileId);
        if (claimFile == null) return null;

        return new ClaimFileDto
        {
            ClaimFileID = claimFile.ClaimFileID,
            Name = claimFile.Name,
            Path = claimFile.Path,
            FileType = claimFile.FileType,
            TotalCount = claimFile.TotalCount,
            SuccessCount = claimFile.SuccessCount,
            RejectCount = claimFile.RejectCount,
            CreatedDate = claimFile.CreatedDate,
            UpdatedDate = claimFile.UpdatedDate
        };
    }

    public async Task<IEnumerable<ClaimFileDto>> GetAllClaimFilesAsync(CancellationToken ct = default)
    {
        var claimFiles = await _unitOfWork.ClaimFiles.GetAllAsync();
        return claimFiles.Select(cf => new ClaimFileDto
        {
            ClaimFileID = cf.ClaimFileID,
            Name = cf.Name,
            Path = cf.Path,
            FileType = cf.FileType,
            TotalCount = cf.TotalCount,
            SuccessCount = cf.SuccessCount,
            RejectCount = cf.RejectCount,
            CreatedDate = cf.CreatedDate,
            UpdatedDate = cf.UpdatedDate
        });
    }

    private static ILClaim MapToILClaim(ILClaimRow row, int claimFileId)
    {
        return new ILClaim
        {
            ClaimFileID = claimFileId,
            RegisterDate = row.RegisterDate,
            RegisterTime = row.RegisterTime,
            RegisterAmount = row.RegisterAmount,
            TransactionDate = row.TransactionDate,
            TimeStamp = row.TimeStamp,
            TypeOfBenefit = row.TypeOfBenefit,
            PolicyNo = row.PolicyNo,
            PolicyHolderName = row.PolicyHolderName,
            NameOfBank = row.NameOfBank,
            NameOfAccountHolder = row.NameOfAccountHolder,
            AccountNumber = row.AccountNumber,
            PaymentAmount = row.PaymentAmount,
            PaymentRequestedBy = row.PaymentRequestedBy,
            PaymentApprovedDate = row.PaymentApprovedDate,
            PaymentApprovedBy = row.PaymentApprovedBy,
            PaymentAuthorisedDate = row.PaymentAuthorisedDate,
            AuthorisedBy = row.AuthorisedBy,
            PaymentDate = row.PaymentDate,
            PaymentNo = row.PaymentNo,
            CreatedDate = DateTime.UtcNow,
            UpdateDate = DateTime.UtcNow,
            Status = ClaimStatus.Valid
        };
    }

    private static CRMClaim MapToCRMClaim(CRMClaimRow row, int claimFileId)
    {
        return new CRMClaim
        {
            ClaimFileID = claimFileId,
            CaseNumber = row.CaseNumber,
            Owner = row.Owner,
            FinanceDate = row.FinanceDate,
            PolicyHolderName = row.PolicyHolderName,
            GroupMasterPolicy = row.GroupMasterPolicy,
            PolicyNo = row.PolicyNo,
            BankAccountName = row.BankAccountName,
            BankAccountNo = row.BankAccountNo,
            TypeOfBenefit = row.TypeOfBenefit,
            TypeOfPayment = row.TypeOfPayment,
            TotalClaimPayableAmount = row.TotalClaimPayableAmount,
            BankName = row.BankName,
            Bank = row.Bank,
            BancaAgent = row.BancaAgent,
            SystemYesNo = row.SystemYesNo,
            DOAApprover = row.DOAApprover,
            DOAAuthorizer = row.DOAAuthorizer,
            ClaimG5 = row.ClaimG5,
            CaseType = row.CaseType,
            Channel = row.Channel,
            CaseCategory = row.CaseCategory,
            CreatedDate = DateTime.UtcNow,
            UpdateDate = DateTime.UtcNow,
            Status = ClaimStatus.Valid
        };
    }

    private static COASTClaim MapToCOASTClaim(COASTClaimRow row, int claimFileId)
    {
        return new COASTClaim
        {
            ClaimFileID = claimFileId,
            Source = row.Source,
            BatchNo = row.BatchNo,
            VoucherNumber = row.VoucherNumber,
            TranDate = row.TranDate,
            DeptCode = row.DeptCode,
            DeskCode = row.DeskCode,
            ACCode = row.ACCode,
            Description = row.Description,
            DueDate = row.DueDate,
            SuspenseNo = row.SuspenseNo,
            PolicyNo = row.PolicyNo,
            Sub = row.Sub,
            Office = row.Office,
            ProdCode = row.ProdCode,
            TranCode = row.TranCode,
            AGYAgentCode = row.AGYAgentCode,
            TY = row.TY,
            CurrCode = row.CurrCode,
            Debit = row.Debit,
            Credit = row.Credit,
            AccountCode = row.AccountCode,
            ClaimPaymentNo = row.ClaimPaymentNo,
            BizSource = row.BizSource,
            ReferenceNo = row.ReferenceNo,
            CreatedDate = DateTime.UtcNow,
            UpdateDate = DateTime.UtcNow,
            Status = ClaimStatus.Valid
        };
    }
}

// Helper DTOs for Excel row mapping
public class ILClaimRow
{
    public DateTime RegisterDate { get; set; }
    public TimeSpan RegisterTime { get; set; }
    public decimal RegisterAmount { get; set; }
    public DateTime TransactionDate { get; set; }
    public DateTime TimeStamp { get; set; }
    public string TypeOfBenefit { get; set; } = string.Empty;
    public string PolicyNo { get; set; } = string.Empty;
    public string PolicyHolderName { get; set; } = string.Empty;
    public string NameOfBank { get; set; } = string.Empty;
    public string NameOfAccountHolder { get; set; } = string.Empty;
    public string AccountNumber { get; set; } = string.Empty;
    public decimal PaymentAmount { get; set; }
    public string PaymentRequestedBy { get; set; } = string.Empty;
    public DateTime? PaymentApprovedDate { get; set; }
    public string PaymentApprovedBy { get; set; } = string.Empty;
    public DateTime? PaymentAuthorisedDate { get; set; }
    public string AuthorisedBy { get; set; } = string.Empty;
    public DateTime? PaymentDate { get; set; }
    public string PaymentNo { get; set; } = string.Empty;
}

public class CRMClaimRow
{
    public string CaseNumber { get; set; } = string.Empty;
    public string Owner { get; set; } = string.Empty;
    public DateTime FinanceDate { get; set; }
    public string PolicyHolderName { get; set; } = string.Empty;
    public string GroupMasterPolicy { get; set; } = string.Empty;
    public string PolicyNo { get; set; } = string.Empty;
    public string BankAccountName { get; set; } = string.Empty;
    public string BankAccountNo { get; set; } = string.Empty;
    public string TypeOfBenefit { get; set; } = string.Empty;
    public string TypeOfPayment { get; set; } = string.Empty;
    public decimal TotalClaimPayableAmount { get; set; }
    public string BankName { get; set; } = string.Empty;
    public string Bank { get; set; } = string.Empty;
    public string BancaAgent { get; set; } = string.Empty;
    public bool SystemYesNo { get; set; }
    public string DOAApprover { get; set; } = string.Empty;
    public string DOAAuthorizer { get; set; } = string.Empty;
    public string ClaimG5 { get; set; } = string.Empty;
    public string CaseType { get; set; } = string.Empty;
    public string Channel { get; set; } = string.Empty;
    public string CaseCategory { get; set; } = string.Empty;
    public string ClaimPaymentNo { get; set; } = string.Empty;
}

public class COASTClaimRow
{
    public string Source { get; set; } = string.Empty;
    public string BatchNo { get; set; } = string.Empty;
    public string VoucherNumber { get; set; } = string.Empty;
    public DateTime TranDate { get; set; }
    public string DeptCode { get; set; } = string.Empty;
    public string DeskCode { get; set; } = string.Empty;
    public string ACCode { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime DueDate { get; set; }
    public string SuspenseNo { get; set; } = string.Empty;
    public string PolicyNo { get; set; } = string.Empty;
    public string Sub { get; set; } = string.Empty;
    public string Office { get; set; } = string.Empty;
    public string ProdCode { get; set; } = string.Empty;
    public string TranCode { get; set; } = string.Empty;
    public string AGYAgentCode { get; set; } = string.Empty;
    public string TY { get; set; } = string.Empty;
    public string CurrCode { get; set; } = string.Empty;
    public decimal Debit { get; set; }
    public decimal Credit { get; set; }
    public string AccountCode { get; set; } = string.Empty;
    public string ClaimPaymentNo { get; set; } = string.Empty;
    public string BizSource { get; set; } = string.Empty;
    public string ReferenceNo { get; set; } = string.Empty;
}