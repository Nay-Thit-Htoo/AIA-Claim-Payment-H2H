namespace AIA.ClaimPayment.H2H.Domain.Interfaces;

public interface IEmailService
{
    Task SendAsync(string recipientEmail, string ccEmail, string subject, string body, string operationName, CancellationToken ct = default);
}