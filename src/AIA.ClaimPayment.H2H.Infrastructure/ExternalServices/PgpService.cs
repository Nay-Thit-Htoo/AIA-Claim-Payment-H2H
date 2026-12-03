using AIA.ClaimPayment.H2H.Domain.Interfaces;
using Serilog;

namespace AIA.ClaimPayment.H2H.Infrastructure.ExternalServices;

public class PgpService : IPgpService
{
    public Task<byte[]> EncryptAsync(byte[] data, string recipientPublicKeyPath, CancellationToken ct = default)
    {
        Log.Information("PGP encrypt placeholder for key: {KeyPath}, DataSize: {DataSize}", recipientPublicKeyPath, data.Length);
        return Task.FromResult(data);
    }

    public Task<byte[]> DecryptAsync(byte[] encryptedData, string privateKeyPath, string passphrase, CancellationToken ct = default)
    {
        Log.Information("PGP decrypt placeholder for key: {KeyPath}, DataSize: {DataSize}", privateKeyPath, encryptedData.Length);
        return Task.FromResult(encryptedData);
    }
}