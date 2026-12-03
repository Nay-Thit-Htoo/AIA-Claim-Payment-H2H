using AIA.ClaimPayment.H2H.Domain.DTOs;

namespace AIA.ClaimPayment.H2H.Domain.Interfaces;

public interface IAuthService
{
    Task<TokenResponseDto?> AuthenticateAsync(string username, string password);
    string GenerateToken(string username, string role, int expiryMinutes);
    bool ValidateToken(string token);
}