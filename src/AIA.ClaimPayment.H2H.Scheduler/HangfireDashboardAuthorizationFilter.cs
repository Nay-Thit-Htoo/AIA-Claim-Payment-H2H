using System.Text;
using AIA.ClaimPayment.H2H.Domain.Interfaces;
using Hangfire.Dashboard;
using Microsoft.Extensions.DependencyInjection;

namespace AIA.ClaimPayment.H2H.Scheduler;

public class HangfireDashboardAuthorizationFilter : IDashboardAuthorizationFilter
{
    private readonly IServiceProvider _serviceProvider;

    public HangfireDashboardAuthorizationFilter(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public bool Authorize(DashboardContext context)
    {
        // Create a scope to resolve scoped IConfigSettingService
        using var scope = _serviceProvider.CreateScope();
        var configSettingService = scope.ServiceProvider.GetRequiredService<IConfigSettingService>();

        var httpContext = context.GetHttpContext();

        var authHeader = httpContext.Request.Headers["Authorization"].FirstOrDefault();

        if (authHeader == null || !authHeader.StartsWith("Basic "))
        {
            return false;
        }

        try
        {
            var encodedCredentials = authHeader.Substring("Basic ".Length).Trim();
            var credentials = Encoding.UTF8.GetString(Convert.FromBase64String(encodedCredentials));
            var separatorIndex = credentials.IndexOf(':');

            if (separatorIndex <= 0)
            {
                return false;
            }

            var username = credentials.Substring(0, separatorIndex);
            var password = credentials.Substring(separatorIndex + 1);

            var adminUsername = configSettingService.GetValue("Auth:AdminUsername");
            var adminPassword = configSettingService.GetValue("Auth:AdminPassword");

            if (string.IsNullOrEmpty(adminUsername) || string.IsNullOrEmpty(adminPassword))
            {
                return false;
            }

            return username == adminUsername && password == adminPassword;
        }
        catch
        {
            return false;
        }
    }
}