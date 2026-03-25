namespace CineSync.Infrastructure.DependencyInjection;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using CineSync.Infrastructure.Persistence;
using CineSync.Infrastructure.Security;
using CineSync.Application.Interfaces;
using CineSync.Domain.Aggregates;

/// <summary>
/// Extensão para registrar os serviços da Infrastructure no DI container
/// </summary>
public static class InfrastructureServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        string connectionString,
        string jwtSecretKey)
    {
        // Registrar DbContext
        services.AddDbContext<CineSyncDbContext>(options =>
            options.UseSqlite(connectionString)
        );

        // Registrar Unit of Work
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // Registrar Repositórios
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IMediaRepository, MediaRepository>();
        services.AddScoped<IMediaViewingRepository, MediaViewingRepository>();

        // Registrar Serviços de Segurança
        services.AddScoped<IPasswordHasher, PasswordHasher>();
        services.AddScoped<ITokenGenerator>(sp =>
            new JwtTokenGenerator(jwtSecretKey, "CineSync", "CineSyncApi", expirationMinutes: 1440)
        );

        return services;
    }
}
