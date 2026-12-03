using AIA.ClaimPayment.H2H.Domain.Enums;

namespace AIA.ClaimPayment.H2H.Domain.Entities;

public class COASTClaim
{
    public int COAST_ID { get; set; }
    public int ClaimFileID { get; set; }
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
    public DateTime CreatedDate { get; set; }
    public DateTime UpdateDate { get; set; }
    public ClaimStatus Status { get; set; } = ClaimStatus.Invalid;
    public string? Reason { get; set; }

    public virtual ClaimFile ClaimFile { get; set; } = null!;
}