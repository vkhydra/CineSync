namespace CineSync.API.Extensions;

using Microsoft.Extensions.DependencyInjection;
using CineSync.Application.UseCases.Users;
using CineSync.Application.UseCases.Medias;
using CineSync.Application.UseCases.Viewing;
using CineSync.Application.Validators;

/// <summary>
/// Extensão para registrar todos os UseCases no DI container
/// </summary>
public static class UseCaseServiceCollectionExtensions
{
    public static IServiceCollection AddUseCases(this IServiceCollection services)
    {
        // User UseCases
        services.AddScoped<RegisterUserUseCase>();
        services.AddScoped<AuthenticateUserUseCase>();
        services.AddScoped<GetUserProfileUseCase>();

        // Media UseCases
        services.AddScoped<AddMediaUseCase>();
        services.AddScoped<GetMediasUseCase>();
        services.AddScoped<GetMediaDetailUseCase>();
        services.AddScoped<UpdateMediaUseCase>();
        services.AddScoped<DeleteMediaUseCase>();

        // Viewing UseCases
        services.AddScoped<CreateViewingRecordUseCase>();
        services.AddScoped<UpdateViewingStatusUseCase>();
        services.AddScoped<GetUserViewingRecordsUseCase>();
        services.AddScoped<DeleteViewingRecordUseCase>();

        // Validators
        services.AddScoped<CreateUserValidator>();
        services.AddScoped<LoginRequestValidator>();
        services.AddScoped<CreateMediaValidator>();
        services.AddScoped<UpdateMediaValidator>();
        services.AddScoped<UpdateViewingStatusValidator>();

        return services;
    }
}
