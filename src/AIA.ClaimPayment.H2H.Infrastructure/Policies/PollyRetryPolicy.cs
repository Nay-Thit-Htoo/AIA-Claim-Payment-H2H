using AIA.ClaimPayment.H2H.Domain.Exceptions;
using AIA.ClaimPayment.H2H.Domain.Interfaces;
using Polly;
using Serilog;

namespace AIA.ClaimPayment.H2H.Infrastructure.Policies;

public class PollyRetryPolicy : IRetryPolicy
{
    private readonly int _defaultMaxAttempts;
    private readonly int _baseDelaySeconds;
    private readonly bool _enableExponentialBackoff;

    public PollyRetryPolicy(int defaultMaxAttempts = 3, int baseDelaySeconds = 5, bool enableExponentialBackoff = true)
    {
        _defaultMaxAttempts = defaultMaxAttempts;
        _baseDelaySeconds = baseDelaySeconds;
        _enableExponentialBackoff = enableExponentialBackoff;
    }

    public async Task<TResult> ExecuteAsync<TResult>(Func<Task<TResult>> action, string operationName, int? maxAttempts = null, CancellationToken ct = default)
    {
        var attempts = maxAttempts ?? _defaultMaxAttempts;

        var retryPolicy = Policy
            .Handle<Exception>()
            .WaitAndRetryAsync(
                retryCount: attempts,
                sleepDurationProvider: retryAttempt => _enableExponentialBackoff
                    ? TimeSpan.FromSeconds(Math.Pow(2, retryAttempt - 1) * _baseDelaySeconds)
                    : TimeSpan.FromSeconds(_baseDelaySeconds),
                onRetry: (exception, timeSpan, retryCount, context) =>
                {
                    Log.Warning(exception,
                        "Retry {RetryCount}/{MaxAttempts} for {Operation} after {Delay}s. Error: {Message}",
                        retryCount, attempts, operationName, timeSpan.TotalSeconds, exception.Message);
                });

        try
        {
            return await retryPolicy.ExecuteAsync(action);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "All {MaxAttempts} retries exhausted for operation: {OperationName}", attempts, operationName);
            throw new RetryExhaustedException($"Operation '{operationName}' failed after {attempts} attempts. Last error: {ex.Message}");
        }
    }

    public async Task ExecuteAsync(Func<Task> action, string operationName, int? maxAttempts = null, CancellationToken ct = default)
    {
        var attempts = maxAttempts ?? _defaultMaxAttempts;

        var retryPolicy = Policy
            .Handle<Exception>()
            .WaitAndRetryAsync(
                retryCount: attempts,
                sleepDurationProvider: retryAttempt => _enableExponentialBackoff
                    ? TimeSpan.FromSeconds(Math.Pow(2, retryAttempt - 1) * _baseDelaySeconds)
                    : TimeSpan.FromSeconds(_baseDelaySeconds),
                onRetry: (exception, timeSpan, retryCount, context) =>
                {
                    Log.Warning(exception,
                        "Retry {RetryCount}/{MaxAttempts} for {Operation} after {Delay}s. Error: {Message}",
                        retryCount, attempts, operationName, timeSpan.TotalSeconds, exception.Message);
                });

        try
        {
            await retryPolicy.ExecuteAsync(action);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "All {MaxAttempts} retries exhausted for operation: {OperationName}", attempts, operationName);
            throw new RetryExhaustedException($"Operation '{operationName}' failed after {attempts} attempts. Last error: {ex.Message}");
        }
    }
}