using AIA.ClaimPayment.H2H.Domain.Interfaces;
using AIA.ClaimPayment.H2H.Domain.Models;
using AIA.ClaimPayment.H2H.Repository;
using Hangfire;
using Serilog;

namespace AIA.ClaimPayment.H2H.Scheduler;

public interface ISftpReportTransferJob
{
    Task ExecuteAsync();
}

public interface IFailedReportEmailJob
{
    Task ExecuteAsync();
}

public class DynamicJobScheduler
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IConfigSettingService _configSettingService;
    private readonly IServiceProvider _serviceProvider;

    public DynamicJobScheduler(
        IUnitOfWork unitOfWork,
        IConfigSettingService configSettingService,
        IServiceProvider serviceProvider)
    {
        _unitOfWork = unitOfWork;
        _configSettingService = configSettingService;
        _serviceProvider = serviceProvider;
    }

    public async Task LoadAndConfigureJobsAsync(CancellationToken ct = default)
    {
        var jobConfigs = await GetJobConfigurationsAsync(ct);

        foreach (var config in jobConfigs)
        {
            if (config.IsActive)
            {
                AddOrUpdateJob(config);
                Log.Information("Scheduler job '{JobName}' activated with cron '{CronExpression}'", config.JobName, config.CronExpression);
            }
            else
            {
                RemoveJob(config.JobName);
                Log.Information("Scheduler job '{JobName}' removed (IsActive=false)", config.JobName);
            }
        }
    }

    private async Task<List<JobConfiguration>> GetJobConfigurationsAsync(CancellationToken ct = default)
    {
        var configs = new List<JobConfiguration>();

        var settings = await _unitOfWork.ConfigSettings.GetAllAsync();
        var jobSettings = settings.Where(s => s.Key.StartsWith("Job:", StringComparison.OrdinalIgnoreCase) && s.IsActive).ToList();

        var jobNames = jobSettings
            .Select(s => s.Key.Split(':')[1])
            .Distinct()
            .ToList();

        foreach (var jobName in jobNames)
        {
            var cronKey = $"Job:{jobName}:Cron";
            var activeKey = $"Job:{jobName}:IsActive";

            var cronSetting = jobSettings.FirstOrDefault(s => s.Key.Equals(cronKey, StringComparison.OrdinalIgnoreCase));
            var activeSetting = jobSettings.FirstOrDefault(s => s.Key.Equals(activeKey, StringComparison.OrdinalIgnoreCase));

            configs.Add(new JobConfiguration
            {
                JobName = jobName,
                CronExpression = cronSetting?.Value ?? "0 */1 * * *",
                IsActive = activeSetting?.Value.Equals("true", StringComparison.OrdinalIgnoreCase) ?? false
            });
        }

        return configs;
    }

    private void AddOrUpdateJob(JobConfiguration config)
    {
        RemoveJob(config.JobName);

        switch (config.JobName)
        {
            case "SftpReportTransfer":
                RecurringJob.AddOrUpdate<ISftpReportTransferJob>(
                    config.JobName,
                    job => job.ExecuteAsync(),
                    config.CronExpression);
                break;
            case "FailedReportEmail":
                RecurringJob.AddOrUpdate<IFailedReportEmailJob>(
                    config.JobName,
                    job => job.ExecuteAsync(),
                    config.CronExpression);
                break;
            default:
                Log.Warning("Unknown job type '{JobName}', skipping registration", config.JobName);
                break;
        }
    }

    private void RemoveJob(string jobName)
    {
        try
        {
            RecurringJob.RemoveIfExists(jobName);
        }
        catch (Exception ex)
        {
            Log.Warning(ex, "Failed to remove job '{JobName}'", jobName);
        }
    }
}