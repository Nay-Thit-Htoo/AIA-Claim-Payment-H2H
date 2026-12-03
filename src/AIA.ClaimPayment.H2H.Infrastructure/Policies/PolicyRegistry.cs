using AIA.ClaimPayment.H2H.Domain.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AIA.ClaimPayment.H2H.Infrastructure.Policies;

public static class PolicyRegistry
{
    public static IServiceCollection AddRetryPolicies(this IServiceCollection services)
    {
        services.AddSingleton<IRetryPolicy>(sp =>
        {
            var maxAttempts = 3;
            var baseDelaySeconds = 5;
            var enableExponentialBackoff = true;

            // Try to read from configuration if available
            var config = sp.GetService<IConfiguration>();
            if (config != null)
            {
                maxAttempts = config.GetValue("Retry:MaxAttempts", 3);
                baseDelaySeconds = config.GetValue("Retry:DelaySeconds", 5);
                enableExponentialBackoff = config.GetValue("Retry:EnableExponentialBackoff", true);
            }

            return new PollyRetryPolicy(maxAttempts, baseDelaySeconds, enableExponentialBackoff);
        });

        return services;
    }
}