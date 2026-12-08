using GomixBakery.Application.Contracts;
using GomixBakery.Application.Mapping;
using GomixBakery.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace GomixBakery.Application;

public static class ApplicationServiceRegistration
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IBreadService, BreadService>();
        services.AddScoped<BreadMapper>();

        return services;
    }
}