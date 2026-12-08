using GomixBakery.Application.Contracts;
using GomixBakery.Application.Mapping;
using GomixBakery.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace GomixBakery.Application;

public static class ApplicationServiceRegistration
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        // Business logic services
        services.AddScoped<IBreadService, BreadService>();
        services.AddScoped<ICategoryService, CategoryService>();
        
        // Mappers
        services.AddScoped<BreadMapper>();
        services.AddScoped<CategoryMapper>();

        return services;
    }
}