using AIA.ClaimPayment.H2H.Domain.Interfaces;
using AIA.ClaimPayment.H2H.Repository;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AIA.ClaimPayment.H2H.Repository;

public static class DependencyInjection
{
    public static IServiceCollection AddRepositoryService(this IServiceCollection services, IConfiguration config)
    {
        // Repository
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // DbContext
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(config.GetConnectionString("DefaultConnection")));

        return services;
    }
}