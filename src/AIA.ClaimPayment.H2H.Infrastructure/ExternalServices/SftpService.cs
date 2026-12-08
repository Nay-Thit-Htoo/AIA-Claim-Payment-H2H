using AIA.ClaimPayment.H2H.Domain.Exceptions;
using AIA.ClaimPayment.H2H.Domain.Interfaces;
using Renci.SshNet;
using Renci.SshNet.Common;
using Serilog;

namespace AIA.ClaimPayment.H2H.Infrastructure.ExternalServices;

public class SftpService : ISftpService
{
    private readonly string _connectionId;
    private readonly string _host;
    private readonly int _port;
    private readonly string _username;
    private readonly string _password;
    private readonly string _publicKeyPath;
    private readonly string _remoteDirectory;

    public SftpService(IConfigSettingService configSettingService)
    {
        _connectionId = configSettingService.GetValue("Sftp:ConnectionId") ?? string.Empty;
        _host = configSettingService.GetValue("Sftp:ServerFQDN") ?? "localhost";
        _port = configSettingService.GetValue<int>("Sftp:Port");
        _username = configSettingService.GetValue("Sftp:Username") ?? string.Empty;
        _password = configSettingService.GetValue("Sftp:ConnectionPassword") ?? string.Empty;
        _publicKeyPath = configSettingService.GetValue("Sftp:PublicKeyPath") ?? string.Empty;
        _remoteDirectory = configSettingService.GetValue("Sftp:RemoteDirectory") ?? "/";
    }

    public string ConnectionId => _connectionId;
    public string ServerFQDN => _host;
    public int Port => _port;

    public async Task UploadAsync(Stream fileStream, string remotePath, string operationName, CancellationToken ct = default)
    {
        try
        {
            var authMethods = new List<AuthenticationMethod>
            {
                new PasswordAuthenticationMethod(_username, _password)
            };

            var connectionInfo = new ConnectionInfo(_host, _port, _username, authMethods.ToArray());

            using var client = new SftpClient(connectionInfo);
            await Task.Run(() => client.Connect(), ct);

            if (!client.IsConnected)
            {
                throw new NotFoundException("SFTP connection failed.");
            }

            var fullRemotePath = remotePath.StartsWith("/") ? remotePath : $"{_remoteDirectory}/{remotePath}";

            await Task.Run(() => client.UploadFile(fileStream, fullRemotePath), ct);

            client.Disconnect();

            Log.Information("SFTP upload completed for operation: {OperationName}, RemotePath: {RemotePath}, ConnectionId: {ConnectionId}",
                operationName, fullRemotePath, _connectionId);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "SFTP upload failed for operation: {OperationName}, ConnectionId: {ConnectionId}", operationName, _connectionId);
            throw;
        }
    }

    public async Task<bool> FileExistsAsync(string remotePath, CancellationToken ct = default)
    {
        try
        {
            var authMethods = new List<AuthenticationMethod>
            {
                new PasswordAuthenticationMethod(_username, _password)
            };

            var connectionInfo = new ConnectionInfo(_host, _port, _username, authMethods.ToArray());

            using var client = new SftpClient(connectionInfo);
            await Task.Run(() => client.Connect(), ct);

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