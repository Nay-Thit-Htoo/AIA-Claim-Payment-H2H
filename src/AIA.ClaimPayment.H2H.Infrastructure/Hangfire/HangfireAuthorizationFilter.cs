using System.Text;
using Hangfire.Dashboard;

namespace AIA.ClaimPayment.H2H.Infrastructure.Hangfire;

public class HangfireAuthorizationFilter : IDashboardAuthorizationFilter
{
    private readonly string _adminUsername;
    private readonly string _adminPassword;

    public HangfireAuthorizationFilter(string adminUsername, string adminPassword)
    {
        _adminUsername = adminUsername;
        _adminPassword = adminPassword;
    }

    public bool Authorize(DashboardContext context)
    {
        var httpContext = context.GetHttpContext();

        // Check for Basic Auth header
        var authHeader = httpContext.Request.Headers["Authorization"].FirstOrDefault();
        if (authHeader != null && authHeader.StartsWith("Basic "))
        {
            var encodedCredentials = authHeader.Substring("Basic ".Length).Trim();
            var credentials = Encoding.UTF8.GetString(Convert.FromBase64String(encodedCredentials));
            var separatorIndex = credentials.IndexOf(':');
            
            if (separatorIndex >= 0)
            {
                var username = credentials.Substring(0, separatorIndex);
                var password = credentials.Substring(separatorIndex + 1);
                
                if (username == _adminUsername && password == _adminPassword)
                {
                    return true;
                }
            }
        }

        return false;
    }
}