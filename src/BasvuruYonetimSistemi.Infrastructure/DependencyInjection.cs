using BasvuruYonetimSistemi.Application.Interfaces;
using BasvuruYonetimSistemi.Domain.Entities;
using BasvuruYonetimSistemi.Infrastructure.Persistence;
using BasvuruYonetimSistemi.Infrastructure.Repositories;
using BasvuruYonetimSistemi.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BasvuruYonetimSistemi.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        services.AddScoped<ISupportApplicationRepository, SupportApplicationRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IAuditService, AuditService>();
        services.AddScoped<ITokenService, TokenService>();

        return services;
    }
}
