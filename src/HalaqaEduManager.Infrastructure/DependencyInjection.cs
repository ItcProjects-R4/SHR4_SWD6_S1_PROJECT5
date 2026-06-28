using HalaqaEduManager.Application.Interfaces;
using HalaqaEduManager.Infrastructure.Authentication;
using HalaqaEduManager.Infrastructure.Email;
using HalaqaEduManager.Infrastructure.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace HalaqaEduManager.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddScoped<IPasswordHasher, PasswordHasher>();
        services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();
        services.AddScoped<IEmailService, SmtpEmailService>();
        services.AddScoped<ICurrentUserService, CurrentUserService>();

        return services;
    }
}
