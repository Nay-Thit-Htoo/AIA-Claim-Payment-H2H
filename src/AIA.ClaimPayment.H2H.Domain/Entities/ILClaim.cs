using AIA.ClaimPayment.H2H.Domain.Enums;

namespace AIA.ClaimPayment.H2H.Domain.Entities;

public class ILClaim
{
    public int IL_ID { get; set; }
    public int ClaimFileID { get; set; }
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
    public DateTime CreatedDate { get; set; }
    public DateTime UpdateDate { get; set; }
    public ClaimStatus Status { get; set; } = ClaimStatus.Invalid;
    public string? Reason { get; set; }

    public virtual ClaimFile ClaimFile { get; set; } = null!;
}