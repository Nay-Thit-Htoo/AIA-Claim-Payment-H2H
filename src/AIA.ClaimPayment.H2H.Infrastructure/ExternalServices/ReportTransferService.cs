using AIA.ClaimPayment.H2H.Domain.Entities;
using AIA.ClaimPayment.H2H.Domain.Enums;
using AIA.ClaimPayment.H2H.Domain.Exceptions;
using AIA.ClaimPayment.H2H.Domain.Interfaces;
using AIA.ClaimPayment.H2H.Repository;
using Serilog;
using System.IO;
using System.Text;
using System.Xml.Linq;

namespace AIA.ClaimPayment.H2H.Infrastructure.ExternalServices;

public class ReportTransferService : IReportTransferService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ISftpService _sftpService;
    private readonly IPgpService _pgpService;
    private readonly IRetryPolicy _retryPolicy;
    private readonly IConfigSettingService _configSettingService;

    public ReportTransferService(
        IUnitOfWork unitOfWork,
        ISftpService sftpService,
        IPgpService pgpService,
        IRetryPolicy retryPolicy,
        IConfigSettingService configSettingService)
    {
        _unitOfWork = unitOfWork;
        _sftpService = sftpService;
        _pgpService = pgpService;
        _retryPolicy = retryPolicy;
        _configSettingService = configSettingService;
    }

    public async Task ProcessMatchedReportsAsync(CancellationToken ct = default)
    {
        var pendingReports = await _unitOfWork.MatchedReportTransfers.GetAllAsync();
        var pendingList = pendingReports.Where(r => r.Status == ReportStatus.Pending).ToList();

        var maxAttempts = _configSettingService.GetValue<int>("Retry:MaxAttempts");

        foreach (var report in pendingList)
        {
            try
            {
                await _retryPolicy.ExecuteAsync(async () =>
                {
                    // 1. Generate XML report from matched report data
                    var xmlContent = GenerateXmlReport(report);
                    var xmlBytes = Encoding.UTF8.GetBytes(xmlContent);

                    // 2. Encrypt using PGP public key
                    var pgpPublicKeyPath = _configSettingService.GetValue("Pgp:PublicKeyPath");
                    if (string.IsNullOrEmpty(pgpPublicKeyPath))
                    {
                        throw new DomainException("PGP public key path not configured. Set Pgp:PublicKeyPath in ConfigSetting table.");
                    }

                    var encryptedBytes = await _pgpService.EncryptAsync(xmlBytes, pgpPublicKeyPath, ct);

                    // 3. Upload encrypted report to SFTP
                    var remoteFileName = $"report_{report.ReportMessageID}.xml.pgp";
                    await _sftpService.UploadAsync(
                        new MemoryStream(encryptedBytes),
                        remoteFileName,
                        $"ReportTransfer_{report.ID}",
                        ct);

                    // 4. Update status to Success
                    report.Status = ReportStatus.Success;
                    report.Response = $"Report transferred successfully to SFTP at {DateTime.UtcNow:o}";
                    await _unitOfWork.MatchedReportTransfers.UpdateAsync(report);
                    await _unitOfWork.SaveChangesAsync();

                    Log.Information("Report {ReportID} transferred successfully via SFTP", report.ID);
                }, $"ReportTransfer_{report.ID}", maxAttempts, ct);
            }
            catch (RetryExhaustedException ex)
            {
                report.Status = ReportStatus.Failed;
                report.RetryCount++;
                report.Response = $"Retry exhausted: {ex.Message}";
                await _unitOfWork.MatchedReportTransfers.UpdateAsync(report);
                await _unitOfWork.SaveChangesAsync();

                Log.Error(ex, "Report {ReportID} failed after retry exhaustion", report.ID);
            }
            catch (Exception ex)
            {
                report.Status = ReportStatus.Failed;
                report.RetryCount++;
                report.Response = ex.Message;
                await _unitOfWork.MatchedReportTransfers.UpdateAsync(report);
                await _unitOfWork.SaveChangesAsync();

                Log.Error(ex, "Report {ReportID} transfer failed", report.ID);
            }
        }
    }

    private static string GenerateXmlReport(MatchedReportTransfer report)
    {
        var xmlDoc = new XDocument(
            new XDeclaration("1.0", "utf-8", "yes"),
            new XElement("MatchedReport",
                new XElement("ID", report.ID),
                new XElement("ReportMessageID", report.ReportMessageID),
                new XElement("ReportName", report.ReportName),
                new XElement("ValueDate", report.ValueDate.ToString("o")),
                new XElement("PaymentType", report.PaymentType),
                new XElement("Currency", report.Currency),
                new XElement("Amount", report.Amount),
                new XElement("ExchangeMethod", report.ExchangeMethod),
                new XElement("PurposeOfRemittance", report.PurposeOfRemittance),
                new XElement("BeneficiaryAccountNo", report.BeneficiaryAccountNo),
                new XElement("BeneficiaryName", report.BeneficiaryName),
                new XElement("BeneficiaryAddress", report.BeneficiaryAddress),
                new XElement("BeneficiaryCity", report.BeneficiaryCity),
                new XElement("BeneficiaryCountry", report.BeneficiaryCountry),
                new XElement("BeneficiaryBankName", report.BeneficiaryBankName),
                new XElement("BranchNameAddress", report.BranchNameAddress),
                new XElement("City", report.City),
                new XElement("Country", report.Country),
                new XElement("SettlementAccountNo", report.SettlementAccountNo),
                new XElement("BankCharges", report.BankCharges),
                new XElement("ChargesAccountNo", report.ChargesAccountNo),
                new XElement("InformationToRemittanceBank", report.InformationToRemittanceBank),
                new XElement("MessageToBeneficiary", report.MessageToBeneficiary),
                new XElement("BeneficiaryEmailAddress1", report.BeneficiaryEmailAddress1),
                new XElement("BeneficiaryEmailAddress2", report.BeneficiaryEmailAddress2),
                new XElement("Contents", report.Contents),
                new XElement("CustomerReference", report.CustomerReference),
                new XElement("CreatedDate", report.CreatedDate.ToString("o")),
                report.IL_ID.HasValue ? new XElement("IL_ID", report.IL_ID.Value) : null,
                report.CRM_ID.HasValue ? new XElement("CRM_ID", report.CRM_ID.Value) : null,
                report.COAST_ID.HasValue ? new XElement("COAST_ID", report.COAST_ID.Value) : null
            )
        );

        return xmlDoc.ToString();
    }
}