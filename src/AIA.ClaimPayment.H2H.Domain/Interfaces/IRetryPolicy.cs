namespace AIA.ClaimPayment.H2H.Domain.Interfaces;

public interface IRetryPolicy
{
    Task<TResult> ExecuteAsync<TResult>(Func<Task<TResult>> action, string operationName, int? maxAttempts = null, CancellationToken ct = default);
    Task ExecuteAsync(Func<Task> action, string operationName, int? maxAttempts = null, CancellationToken ct = default);
}