namespace AIA.ClaimPayment.H2H.Domain.Interfaces;

public interface ISftpService
{
    Task UploadAsync(Stream fileStream, string remotePath, string operationName, CancellationToken ct = default);
    Task<bool> FileExistsAsync(string remotePath, CancellationToken ct = default);
    string ConnectionId { get; }
    string ServerFQDN { get; }
    int Port { get; }
    string Environment { get; }
    bool IsHostKeyVerified { get; }
}