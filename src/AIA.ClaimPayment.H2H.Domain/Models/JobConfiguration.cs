namespace AIA.ClaimPayment.H2H.Domain.Models;

public class JobConfiguration
{
    public string JobName { get; set; } = string.Empty;
    public string CronExpression { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public string? Description { get; set; }
}