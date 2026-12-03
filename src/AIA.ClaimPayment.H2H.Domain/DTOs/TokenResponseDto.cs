namespace AIA.ClaimPayment.H2H.Domain.DTOs;

public class TokenResponseDto
{
    public string Token { get; set; } = string.Empty;
    public string Expiration { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
}