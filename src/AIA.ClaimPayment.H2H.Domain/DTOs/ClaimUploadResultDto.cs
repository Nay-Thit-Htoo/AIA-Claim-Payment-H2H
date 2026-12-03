namespace AIA.ClaimPayment.H2H.Domain.DTOs;

public class ClaimUploadResultDto
{
    public bool IsSuccess { get; set; }
    public int ClaimFileID { get; set; }
    public int SuccessCount { get; set; }
    public int RejectCount { get; set; }
    public List<string> Errors { get; set; } = new();
}