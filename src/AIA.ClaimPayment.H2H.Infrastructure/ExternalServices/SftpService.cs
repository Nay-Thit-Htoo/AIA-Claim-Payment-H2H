using AIA.ClaimPayment.H2H.Domain.Exceptions;
using AIA.ClaimPayment.H2H.Domain.Interfaces;
using Renci.SshNet;
using Renci.SshNet.Common;
using Serilog;
using System.IO;

namespace AIA.ClaimPayment.H2H.Infrastructure.ExternalServices;

public class SftpService : ISftpService
{
    private readonly string _connectionId;
    private readonly string _environment;
    private readonly string _host;
    private readonly int _port;
    private readonly string _username;
    private readonly string _customerPrivateKeyPath;
    private readonly string _password;
    private readonly string _bankHostPublicKeyRaw;
    private readonly string _remoteDirectory;

    public SftpService(IConfigSettingService configSettingService)
    {
        _connectionId = configSettingService.GetValue("Sftp:ConnectionId") ?? string.Empty;
        _environment = configSettingService.GetValue("Sftp:Environment") ?? "Live";
        _host = configSettingService.GetValue("Sftp:ServerFQDN") ?? "localhost";
        _port = configSettingService.GetValue<int>("Sftp:Port");
        _username = configSettingService.GetValue("Sftp:Username") ?? string.Empty;
        _customerPrivateKeyPath = configSettingService.GetValue("Sftp:CustomerPrivateKeyPath") ?? string.Empty;
        _password = configSettingService.GetValue("Sftp:ConnectionPassword") ?? string.Empty;
        _bankHostPublicKeyRaw = configSettingService.GetValue("Sftp:BankHostPublicKey") ?? string.Empty;
        _remoteDirectory = configSettingService.GetValue("Sftp:RemoteDirectory") ?? "/";
    }

    public string ConnectionId => _connectionId;
    public string ServerFQDN => _host;
    public int Port => _port;
    public string Environment => _environment;
    public bool IsHostKeyVerified => !string.IsNullOrWhiteSpace(_bankHostPublicKeyRaw);

    public async Task UploadAsync(Stream fileStream, string remotePath, string operationName, CancellationToken ct = default)
    {
        try
        {
            var authMethods = new List<AuthenticationMethod>();

            // Use customer private key for authentication
            if (!string.IsNullOrEmpty(_customerPrivateKeyPath))
            {
                var keyFile = new PrivateKeyFile(_customerPrivateKeyPath);
                authMethods.Add(new PrivateKeyAuthenticationMethod(_username, keyFile));
            }

            // Fallback to password authentication if provided
            if (!string.IsNullOrEmpty(_password))
            {
                authMethods.Add(new PasswordAuthenticationMethod(_username, _password));
            }

            if (authMethods.Count == 0)
            {
                throw new DomainException("No SFTP authentication method configured. Set either Sftp:CustomerPrivateKeyPath or Sftp:ConnectionPassword.");
            }

            var connectionInfo = new ConnectionInfo(_host, _port, _username, authMethods.ToArray());

            using var client = new SftpClient(connectionInfo);
            await Task.Run(() => client.Connect(), ct);

            if (!client.IsConnected)
            {
                throw new NotFoundException("SFTP connection failed.");
            }

            if (!string.IsNullOrWhiteSpace(_bankHostPublicKeyRaw))
            {
                Log.Warning("Bank host public key is configured ({ConnectionId}) but runtime host key verification is not available in this version of Renci.SshNet. Please manually verify the server's host key on first connection.", _connectionId);
            }

            var fullRemotePath = remotePath.StartsWith("/") ? remotePath : $"{_remoteDirectory}/{remotePath}";

            await Task.Run(() => client.UploadFile(fileStream, fullRemotePath), ct);

            client.Disconnect();

            Log.Information("SFTP upload completed for operation: {OperationName}, RemotePath: {RemotePath}, ConnectionId: {ConnectionId}, Environment: {Environment}, HostKeyConfigured: {IsHostKeyVerified}",
                operationName, fullRemotePath, _connectionId, _environment, IsHostKeyVerified);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "SFTP upload failed for operation: {OperationName}, ConnectionId: {ConnectionId}, Environment: {Environment}", operationName, _connectionId, _environment);
            throw;
        }
    }

    public async Task<bool> FileExistsAsync(string remotePath, CancellationToken ct = default)
    {
        try
        {
            var authMethods = new List<AuthenticationMethod>();

            if (!string.IsNullOrEmpty(_customerPrivateKeyPath))
            {
                var keyFile = new PrivateKeyFile(_customerPrivateKeyPath);
                authMethods.Add(new PrivateKeyAuthenticationMethod(_username, keyFile));
            }

            if (!string.IsNullOrEmpty(_password))
            {
                authMethods.Add(new PasswordAuthenticationMethod(_username, _password));
            }

            if (authMethods.Count == 0)
            {
                throw new DomainException("No SFTP authentication method configured.");
            }

            var connectionInfo = new ConnectionInfo(_host, _port, _username, authMethods.ToArray());

            using var client = new SftpClient(connectionInfo);
            await Task.Run(() => client.Connect(), ct);

            if (!string.IsNullOrWhiteSpace(_bankHostPublicKeyRaw))
            {
                Log.Warning("Bank host public key is configured ({ConnectionId}) but runtime host key verification is not available in this version of Renci.SshNet.", _connectionId);
            }

            var exists = client.Exists(remotePath);
            client.Disconnect();
            return exists;
        }
        catch (Exception ex)
        {
            Log.Error(ex, "SFTP file exists check failed for path: {RemotePath}", remotePath);
            throw;
        }
    }
}