namespace AIA.ClaimPayment.H2H.Domain.DTOs;

public class FailedAlertDto
{
    public int ID { get; set; }
    public int? CRM_ID { get; set; }
    public int? COAST_ID { get; set; }
    public int? IL_ID { get; set; }
    public string RecipientEmail { get; set; } = string.Empty;
    public string CcEmail { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public int RetryCount { get; set; }
    public DateTime CreatedDate { get; set; }
}