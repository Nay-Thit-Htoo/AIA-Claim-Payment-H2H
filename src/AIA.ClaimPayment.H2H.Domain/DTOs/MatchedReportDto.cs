namespace AIA.ClaimPayment.H2H.Domain.DTOs;

public class MatchedReportDto
{
    public int ID { get; set; }
    public int? CRM_ID { get; set; }
    public int? COAST_ID { get; set; }
    public int? IL_ID { get; set; }
    public string ReportMessageID { get; set; } = string.Empty;
    public string ReportName { get; set; } = string.Empty;
    public DateTime ValueDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedDate { get; set; }
}