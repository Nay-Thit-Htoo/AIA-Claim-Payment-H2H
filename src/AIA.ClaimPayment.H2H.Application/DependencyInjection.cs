using AIA.ClaimPayment.H2H.Application.Mappings;
using AIA.ClaimPayment.H2H.Application.Services;
using AIA.ClaimPayment.H2H.Application.Validators;
using AIA.ClaimPayment.H2H.Domain.Interfaces;
using AIA.ClaimPayment.H2H.Infrastructure.ExternalServices;
using AIA.ClaimPayment.H2H.Repository;
using FluentValidation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AIA.ClaimPayment.H2H.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationService(this IServiceCollection services, IConfiguration config)
    {
        // Application services
        services.AddScoped<IClaimFileService, ClaimFileService>();

        services.AddScoped<IClaimMatchingService, ClaimMatchingService>();

        services.AddScoped<IAuthService, AuthService>();

        services.AddScoped<ITokenService, TokenService>();

        services.AddScoped<IConfigSettingService,ConfigSettingService>();        
        // AutoMapper
        services.AddAutoMapper(cfg => { cfg.AddProfile<MappingProfile>(); });
        // FluentValidation
        services.AddValidatorsFromAssemblyContaining<LoginRequestValidator>();

        return services;
    }
}