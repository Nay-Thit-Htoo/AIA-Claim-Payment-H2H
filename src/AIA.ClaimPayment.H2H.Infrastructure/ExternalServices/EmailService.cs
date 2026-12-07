using AIA.ClaimPayment.H2H.Domain.Interfaces;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using Serilog;

namespace AIA.ClaimPayment.H2H.Infrastructure.ExternalServices;

public class EmailService : IEmailService
{
    private readonly string _smtpHost;
    private readonly int _smtpPort;
    private readonly string _smtpUser;
    private readonly string _smtpPass;
    private readonly bool _useSsl;

    public EmailService(IConfigSettingService configSettingService)
    {
        _smtpHost = configSettingService.GetValue("Smtp:Host") ?? "localhost";
        _smtpPort = configSettingService.GetValue<int>("Smtp:Port");
        _smtpUser = configSettingService.GetValue("Smtp:Username") ?? string.Empty;
        _smtpPass = configSettingService.GetValue("Smtp:Password") ?? string.Empty;
        _useSsl = configSettingService.GetValue<bool>("Smtp:UseSsl");
    }

    public async Task SendAsync(string recipientEmail, string ccEmail, string subject, string body, string operationName, CancellationToken ct = default)
    {
        try
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("Claims System", _smtpUser));
            message.To.Add(MailboxAddress.Parse(recipientEmail));
            
            if (!string.IsNullOrEmpty(ccEmail))
            {
                message.Cc.Add(MailboxAddress.Parse(ccEmail));
            }

            message.Subject = subject;
            message.Body = new TextPart("plain") { Text = body };

            using var client = new SmtpClient();
            await client.ConnectAsync(_smtpHost, _smtpPort, _useSsl ? SecureSocketOptions.StartTls : SecureSocketOptions.None, ct);
            
            if (!string.IsNullOrEmpty(_smtpUser) && !string.IsNullOrEmpty(_smtpPass))
            {
                await client.AuthenticateAsync(_smtpUser, _smtpPass, ct);
            }

            await client.SendAsync(message, ct);
            await client.DisconnectAsync(true, ct);

            Log.Information("Email sent for operation: {OperationName}, To: {RecipientEmail}, Subject: {Subject}", operationName, recipientEmail, subject);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Email sending failed for operation: {OperationName}", operationName);
            throw;
        }
    }
}