using BasvuruYonetimSistemi.Application.Interfaces;
using BasvuruYonetimSistemi.Application.Mappings;
using BasvuruYonetimSistemi.Application.Services;
using BasvuruYonetimSistemi.Application.Validators;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace BasvuruYonetimSistemi.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddAutoMapper(typeof(MappingProfile));
        services.AddValidatorsFromAssemblyContaining<LoginRequestValidator>();
        services.AddScoped<IApplicationService, ApplicationService>();
        services.AddScoped<IAuthService, AuthService>();

        return services;
    }
}
