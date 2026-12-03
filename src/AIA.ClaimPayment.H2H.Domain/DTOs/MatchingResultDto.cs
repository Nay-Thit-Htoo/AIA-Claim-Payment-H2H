namespace AIA.ClaimPayment.H2H.Domain.DTOs;

public class MatchingResultDto
{
    public int TotalMatched { get; set; }
    public int TotalFailed { get; set; }
    public List<MatchDetailDto> Matches { get; set; } = new();
    public List<MatchDetailDto> Failures { get; set; } = new();
}