using AIA.ClaimPayment.H2H.Domain.Enums;

namespace AIA.ClaimPayment.H2H.Domain.Entities;

public class FailedReportAlert
{
    public int ID { get; set; }
    public int? CRM_ID { get; set; }
    public int? COAST_ID { get; set; }
    public int? IL_ID { get; set; }
    public string RecipientEmail { get; set; } = string.Empty;
    public string CcEmail { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public AlertStatus Status { get; set; } = AlertStatus.Pending;
    public string? Response { get; set; }
    public int RetryCount { get; set; }
    public DateTime CreatedDate { get; set; }

    public virtual CRMClaim? CRM { get; set; }
    public virtual COASTClaim? COAST { get; set; }
    public virtual ILClaim? IL { get; set; }
}