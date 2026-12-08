using AIA.ClaimPayment.H2H.Domain.Interfaces;
using AIA.ClaimPayment.H2H.Infrastructure.ExternalServices;
using AIA.ClaimPayment.H2H.Infrastructure.Hangfire;
using AIA.ClaimPayment.H2H.Infrastructure.Policies;
using AIA.ClaimPayment.H2H.Repository;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AIA.ClaimPayment.H2H.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureService(this IServiceCollection services, IConfiguration config)
    {
        // Infrastructure services
        services.AddRetryPolicies();

        // Excel Reader
        services.AddScoped<IExcelReader, ExcelReader>();

        // External services - configured from ConfigSetting table via dependency injection
        services.AddScoped<ISftpService, SftpService>();

        services.AddSingleton<IPgpService>(sp => new PgpService());

        services.AddScoped<IEmailService, EmailService>();

        // Report transfer service
        services.AddScoped<IReportTransferService, ReportTransferService>();

        // Notification service
        services.AddScoped<INotificationService, NotificationService>();

        return services;
    }
}