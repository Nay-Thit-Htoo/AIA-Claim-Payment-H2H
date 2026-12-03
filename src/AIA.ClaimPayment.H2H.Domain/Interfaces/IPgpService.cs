namespace AIA.ClaimPayment.H2H.Domain.Interfaces;

public interface IPgpService
{
    Task<byte[]> EncryptAsync(byte[] data, string recipientPublicKeyPath, CancellationToken ct = default);
    Task<byte[]> DecryptAsync(byte[] encryptedData, string privateKeyPath, string passphrase, CancellationToken ct = default);
}