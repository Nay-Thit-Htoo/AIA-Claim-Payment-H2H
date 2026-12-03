namespace AIA.ClaimPayment.H2H.Domain.Interfaces;

public interface ITokenService
{
    string GenerateToken(string username, string role, int expiryMinutes);
    bool ValidateToken(string token);
    string? GetUsernameFromToken(string token);
}