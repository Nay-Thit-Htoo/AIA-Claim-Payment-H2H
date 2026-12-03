using AIA.ClaimPayment.H2H.Domain.DTOs;
using AIA.ClaimPayment.H2H.Domain.Entities;
using AIA.ClaimPayment.H2H.Domain.Enums;
using AIA.ClaimPayment.H2H.Domain.Exceptions;
using AIA.ClaimPayment.H2H.Domain.Interfaces;
using AIA.ClaimPayment.H2H.Repository;
using Microsoft.EntityFrameworkCore;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace AIA.ClaimPayment.H2H.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ITokenService _tokenService;

    public AuthService(IUnitOfWork unitOfWork, ITokenService tokenService)
    {
        _unitOfWork = unitOfWork;
        _tokenService = tokenService;
    }

    public async Task<TokenResponseDto?> AuthenticateAsync(string username, string password)
    {
        // Get credentials from ConfigSetting table
        var configSettings = await _unitOfWork.ConfigSettings.GetAllAsync();
        var configList = configSettings.ToList();

        var adminUsername = configList.FirstOrDefault(c => c.Key == "Auth:AdminUsername")?.Value;
        var adminPassword = configList.FirstOrDefault(c => c.Key == "Auth:AdminPassword")?.Value;

        if (string.IsNullOrEmpty(adminUsername) || string.IsNullOrEmpty(adminPassword))
        {
            throw new DomainException("Authentication not configured. Please set Auth:AdminUsername and Auth:AdminPassword in ConfigSetting table.");
        }

        if (username != adminUsername || password != adminPassword)
        {
            throw new UnauthorizedException("Invalid username or password.");
        }

        var role = UserRole.Admin.ToString();
        var expiryMinutes = 60;
        var expiryConfig = configList.FirstOrDefault(c => c.Key == "Auth:JwtExpiryMinutes")?.Value;
        if (!string.IsNullOrEmpty(expiryConfig) && int.TryParse(expiryConfig, out var parsedExpiry))
        {
            expiryMinutes = parsedExpiry;
        }

        var token = _tokenService.GenerateToken(username, role, expiryMinutes);

        return new TokenResponseDto
        {
            Token = token,
            Expiration = DateTime.UtcNow.AddMinutes(expiryMinutes).ToString("o"),
            Role = role
        };
    }

    public string GenerateToken(string username, string role, int expiryMinutes)
    {
        return _tokenService.GenerateToken(username, role, expiryMinutes);
    }

    public bool ValidateToken(string token)
    {
        return _tokenService.ValidateToken(token);
    }
}