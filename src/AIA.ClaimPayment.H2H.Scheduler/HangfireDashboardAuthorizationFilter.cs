using System.Text;
using AIA.ClaimPayment.H2H.Application.Services;
using AIA.ClaimPayment.H2H.Domain.Interfaces;
using Hangfire.Dashboard;

namespace AIA.ClaimPayment.H2H.Scheduler;

public class HangfireDashboardAuthorizationFilter : IDashboardAuthorizationFilter
{
    private readonly IConfigSettingService _configSettingService;

    public HangfireDashboardAuthorizationFilter(IConfigSettingService configSettingService)
    {
        _configSettingService = configSettingService;
    }

    public bool Authorize(DashboardContext context)
    {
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

            var adminUsername = _configSettingService.GetValue("Auth:AdminUsername");
            var adminPassword = _configSettingService.GetValue("Auth:AdminPassword");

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