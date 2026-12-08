using AIA.ClaimPayment.H2H.Application.Services;
using AIA.ClaimPayment.H2H.Domain.Interfaces;
using AIA.ClaimPayment.H2H.Repository;
using Hangfire;
using Hangfire.SqlServer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Serilog;

namespace AIA.ClaimPayment.H2H.Scheduler;

public static class DependencyInjection
{
    public static IServiceCollection AddSchedulerService(this IServiceCollection services, IConfiguration config)
    {
        var connectionString = config.GetConnectionString("DefaultConnection");

        // Hangfire with SQL Server storage
        services.AddHangfire(configuration => configuration
            .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
            .UseSimpleAssemblyNameTypeSerializer()
            .UseRecommendedSerializerSettings()
            .UseSqlServerStorage(connectionString, new SqlServerStorageOptions
            {
                CommandBatchMaxTimeout = TimeSpan.FromMinutes(5),
                SlidingInvisibilityTimeout = TimeSpan.FromMinutes(5),
                QueuePollInterval = TimeSpan.Zero,
                UseRecommendedIsolationLevel = true,
                UsePageLocksOnDequeue = true,
                DisableGlobalLocks = true
            }));

        // Hangfire server
        services.AddHangfireServer();

        // Dynamic job scheduler
        services.AddScoped<DynamicJobScheduler>();

        // Job implementations (Hangfire will resolve these via DI)
        services.AddScoped<ISftpReportTransferJob, SftpReportTransferJob>();
        services.AddScoped<IFailedReportEmailJob, FailedReportEmailJob>();

        // Dashboard authorization filter
        services.AddSingleton<HangfireDashboardAuthorizationFilter>();

        Log.Information("Scheduler services registered with Hangfire SQL Server storage");

        return services;
    }

    public static async Task InitializeSchedulerJobsAsync(this IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var scheduler = scope.ServiceProvider.GetRequiredService<DynamicJobScheduler>();
        await scheduler.LoadAndConfigureJobsAsync();
    }
}

// Job implementations - delegate to Application/Infrastructure services via DI
public class SftpReportTransferJob : ISftpReportTransferJob
{
    private readonly IReportTransferService _reportTransferService;

    public SftpReportTransferJob(IReportTransferService reportTransferService)
    {
        _reportTransferService = reportTransferService;
    }

    public async Task ExecuteAsync()
    {
        Log.Information("SftpReportTransferJob executing...");
        await _reportTransferService.ProcessMatchedReportsAsync();
        Log.Information("SftpReportTransferJob completed");
    }
}

public class FailedReportEmailJob : IFailedReportEmailJob
{
    private readonly INotificationService _notificationService;

    public FailedReportEmailJob(INotificationService notificationService)
    {
        _notificationService = notificationService;
    }

    public async Task ExecuteAsync()
    {
        Log.Information("FailedReportEmailJob executing...");
        await _notificationService.ProcessFailedAlertsAsync();
        Log.Information("FailedReportEmailJob completed");
    }
}