using Core.ServiceContracts;
using Core.Services;
using Core.Validators;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace Core;

public static class DependencyInjection
{
    /// <summary>
    /// Extension method to add infrastructure services to the dependency injection container
    /// </summary>
    /// <param name="services"></param>
    /// <returns></returns>
    public static IServiceCollection AddCore(this IServiceCollection services)
    {
        // TO DO: Add services to the IoC container
        // Core services often include data access, caching and other low-level components
        services.AddTransient<IUserServices, UserServices>();

        services.AddValidatorsFromAssemblyContaining<LoginRequestValidator>();
        return services;
    }
}