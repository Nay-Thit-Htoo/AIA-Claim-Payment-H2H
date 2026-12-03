namespace AIA.ClaimPayment.H2H.Domain.DTOs;

public class MatchDetailDto
{
    public int? IL_ID { get; set; }
    public int? CRM_ID { get; set; }
    public int? COAST_ID { get; set; }
    public bool IsMatched { get; set; }
    public string MatchReason { get; set; } = string.Empty;
}