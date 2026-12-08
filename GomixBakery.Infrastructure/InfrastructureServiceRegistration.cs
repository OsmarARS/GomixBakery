using GomixBakery.Infrastructure.DataAccess;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace GomixBakery.Infrastructure;

public static class InfrastructureServiceRegistration
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<GomixBakeryDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("GomixBakeryConnectionString")));

        return services;
    }
}