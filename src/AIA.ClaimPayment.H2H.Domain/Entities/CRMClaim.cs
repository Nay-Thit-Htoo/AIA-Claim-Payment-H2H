using AIA.ClaimPayment.H2H.Domain.Enums;

namespace AIA.ClaimPayment.H2H.Domain.Entities;

public class CRMClaim
{
    public int CRM_ID { get; set; }
    public int ClaimFileID { get; set; }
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
    public DateTime CreatedDate { get; set; }
    public DateTime UpdateDate { get; set; }
    public ClaimStatus Status { get; set; } = ClaimStatus.Invalid;
    public string? Reason { get; set; }

    public virtual ClaimFile ClaimFile { get; set; } = null!;
}