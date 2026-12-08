using AIA.ClaimPayment.H2H.Domain.Entities;
using AIA.ClaimPayment.H2H.Domain.Enums;
using AIA.ClaimPayment.H2H.Domain.Exceptions;
using AIA.ClaimPayment.H2H.Domain.Interfaces;
using AIA.ClaimPayment.H2H.Repository;
using Serilog;
using System.Text;

namespace AIA.ClaimPayment.H2H.Infrastructure.ExternalServices;

public class NotificationService : INotificationService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IEmailService _emailService;
    private readonly IRetryPolicy _retryPolicy;
    private readonly IConfigSettingService _configSettingService;

    public NotificationService(
        IUnitOfWork unitOfWork,
        IEmailService emailService,
        IRetryPolicy retryPolicy,
        IConfigSettingService configSettingService)
    {
        _unitOfWork = unitOfWork;
        _emailService = emailService;
        _retryPolicy = retryPolicy;
        _configSettingService = configSettingService;
    }

    public async Task ProcessFailedAlertsAsync(CancellationToken ct = default)
    {
        var pendingAlerts = await _unitOfWork.FailedReportAlerts.GetAllAsync();
        var pendingList = pendingAlerts.Where(a => a.Status == AlertStatus.Pending).ToList();

        var maxAttempts = _configSettingService.GetValue<int>("Retry:MaxAttempts");

        foreach (var alert in pendingList)
        {
            try
            {
                await _retryPolicy.ExecuteAsync(async () =>
                {
                    var recipientEmail = alert.RecipientEmail;
                    if (string.IsNullOrEmpty(recipientEmail))
                    {
                        throw new DomainException($"Failed alert {alert.ID} has no recipient email configured.");
                    }

                    var subject = alert.Subject ?? "Failed Report Alert";
                    var body = GenerateEmailBody(alert);

                    await _emailService.SendAsync(
                        recipientEmail,
                        alert.CcEmail ?? string.Empty,
                        subject,
                        body,
                        $"FailedAlert_{alert.ID}",
                        ct);

                    alert.Status = AlertStatus.Success;
                    alert.Response = $"Email sent successfully at {DateTime.UtcNow:o}";
                    await _unitOfWork.FailedReportAlerts.UpdateAsync(alert);
                    await _unitOfWork.SaveChangesAsync();

                    Log.Information("Failed alert {AlertID} email sent successfully", alert.ID);
                }, $"FailedAlert_{alert.ID}", maxAttempts, ct);
            }
            catch (RetryExhaustedException ex)
            {
                alert.Status = AlertStatus.Failed;
                alert.RetryCount++;
                alert.Response = $"Retry exhausted: {ex.Message}";
                await _unitOfWork.FailedReportAlerts.UpdateAsync(alert);
                await _unitOfWork.SaveChangesAsync();

                Log.Error(ex, "Failed alert {AlertID} failed after retry exhaustion", alert.ID);
            }
            catch (Exception ex)
            {
                alert.Status = AlertStatus.Failed;
                alert.RetryCount++;
                alert.Response = ex.Message;
                await _unitOfWork.FailedReportAlerts.UpdateAsync(alert);
                await _unitOfWork.SaveChangesAsync();

                Log.Error(ex, "Failed alert {AlertID} email failed", alert.ID);
            }
        }
    }

    private static string GenerateEmailBody(FailedReportAlert alert)
    {
        var sb = new StringBuilder();
        sb.AppendLine("Failed Report Alert Notification");
        sb.AppendLine("================================");
        sb.AppendLine($"Alert ID: {alert.ID}");
        sb.AppendLine($"Subject: {alert.Subject}");
        sb.AppendLine($"Recipient: {alert.RecipientEmail}");
        sb.AppendLine($"CC: {alert.CcEmail ?? "(none)"}");
        sb.AppendLine($"Created: {alert.CreatedDate:o}");
        sb.AppendLine($"Retry Count: {alert.RetryCount}");
        sb.AppendLine();
        sb.AppendLine("This is an automated notification from the Claims Payment H2H system.");
        sb.AppendLine("Please review the failed report and take necessary action.");

        return sb.ToString();
    }
}