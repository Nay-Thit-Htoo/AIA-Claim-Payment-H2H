namespace AIA.ClaimPayment.H2H.Domain.Interfaces;

public interface INotificationService
{
    Task ProcessFailedAlertsAsync(CancellationToken ct = default);
}