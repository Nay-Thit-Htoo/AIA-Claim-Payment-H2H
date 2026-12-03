namespace AIA.ClaimPayment.H2H.Domain.Interfaces;

public interface IReportTransferService
{
    Task ProcessMatchedReportsAsync(CancellationToken ct = default);
}