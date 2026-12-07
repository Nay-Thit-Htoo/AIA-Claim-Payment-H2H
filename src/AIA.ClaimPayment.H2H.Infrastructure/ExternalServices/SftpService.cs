using AIA.ClaimPayment.H2H.Domain.Exceptions;
using AIA.ClaimPayment.H2H.Domain.Interfaces;
using Renci.SshNet;
using Renci.SshNet.Common;
using Serilog;

namespace AIA.ClaimPayment.H2H.Infrastructure.ExternalServices;

public class SftpService : ISftpService
{
    private readonly string _host;
    private readonly int _port;
    private readonly string _username;
    private readonly string _privateKeyPath;
    private readonly string _remoteDirectory;

    public SftpService(IConfigSettingService configSettingService)
    {
        _host = configSettingService.GetValue("Sftp:Host") ?? "localhost";
        _port = configSettingService.GetValue<int>("Sftp:Port");
        _username = configSettingService.GetValue("Sftp:Username") ?? string.Empty;
        _privateKeyPath = configSettingService.GetValue("Sftp:PrivateKeyPath") ?? string.Empty;
        _remoteDirectory = configSettingService.GetValue("Sftp:RemoteDirectory") ?? "/";
    }

    public async Task UploadAsync(Stream fileStream, string remotePath, string operationName, CancellationToken ct = default)
    {
        try
        {
            var keyFile = new PrivateKeyFile(_privateKeyPath);
            var authMethods = new List<AuthenticationMethod> { new PrivateKeyAuthenticationMethod(_username, keyFile) };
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

            Log.Information("SFTP upload completed for operation: {OperationName}, RemotePath: {RemotePath}", operationName, fullRemotePath);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "SFTP upload failed for operation: {OperationName}", operationName);
            throw;
        }
    }

    public async Task<bool> FileExistsAsync(string remotePath, CancellationToken ct = default)
    {
        try
        {
            var keyFile = new PrivateKeyFile(_privateKeyPath);
            var authMethods = new List<AuthenticationMethod> { new PrivateKeyAuthenticationMethod(_username, keyFile) };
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