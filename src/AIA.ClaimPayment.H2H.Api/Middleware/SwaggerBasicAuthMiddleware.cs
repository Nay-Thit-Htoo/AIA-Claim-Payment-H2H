using System.Text;
using AIA.ClaimPayment.H2H.Application.Services;
using AIA.ClaimPayment.H2H.Domain.Interfaces;

namespace AIA.ClaimPayment.H2H.Api.Middleware;

public class SwaggerBasicAuthMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IConfigSettingService _configSettingService;

    public SwaggerBasicAuthMiddleware(RequestDelegate next, IConfigSettingService configSettingService)
    {
        _next = next;
        _configSettingService = configSettingService;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Protect Swagger endpoints only
        if (context.Request.Path.StartsWithSegments("/swagger"))
        {
            if (!Authenticate(context))
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                context.Response.Headers["WWW-Authenticate"] = "Basic realm=\"Swagger UI\"";
                context.Response.ContentType = "application/json";
                await context.Response.WriteAsync("{\"message\":\"Swagger authentication required\"}");
                return;
            }
        }

        await _next(context);
    }

    private bool Authenticate(HttpContext context)
    {
        var authHeader = context.Request.Headers["Authorization"].FirstOrDefault();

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

            // Get credentials from ConfigSetting table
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